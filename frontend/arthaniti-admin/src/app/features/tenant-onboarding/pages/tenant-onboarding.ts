import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  newApplication,
  type SubscriptionPlanOption,
} from '../../../core/models/tenant-onboarding';
import { TenantOnboardingService } from '../../../core/services/tenant-onboarding.service';
import { CurrencyPipe } from '@angular/common';

@Component({
  selector: 'app-tenant-onboarding',
  standalone: true,
  imports: [FormsModule,CurrencyPipe],
  templateUrl: './tenant-onboarding.html',
  styleUrl: './tenant-onboarding.css',
})
export class TenantOnboarding {
  private readonly api = inject(TenantOnboardingService);
  private readonly draftKey = 'arthaniti.onboarding.v1';

  readonly steps = [
    'Organization',
    'Contact',
    'Administrator',
    'Plan',
    'Modules',
    'Review',
  ];

  readonly hints = [
    'Tell us about the organization.',
    'Add primary contact and registered address.',
    'Set up the first tenant administrator.',
    'Choose a subscription for this organization.',
    'Configure the initial application modules.',
    'Review the setup before creating the tenant.',
  ];

  readonly businessTypes = [
    'CA Firm',
    'Accounting Firm',
    'Tax Consultant',
    'Financial Services',
  ];

  readonly availablePlans = signal<SubscriptionPlanOption[]>([]);
  readonly plansLoading = signal(false);
  readonly plansError = signal('');

  readonly moduleOptions = signal<string[]>([]);
  readonly modulesLoading = signal(false);
  readonly modulesError = signal('');

  readonly busy = signal(false);
  readonly notice = signal('');
  readonly createdTenantId = signal<number | null>(null);

  form = newApplication();
  step = 0;

  constructor() {
    this.restoreDraft();
    this.loadPlans();
    this.loadModules();
  }

  get selectedPlan(): SubscriptionPlanOption | undefined {
    return this.availablePlans().find(
      plan => plan.subscriptionPlanId === this.form.planId
    );
  }

  get continueDisabled(): boolean {
    if (this.busy()) return true;

    if (this.step >= 3 && (this.plansLoading() || !this.selectedPlan)) {
      return true;
    }

    return this.step >= 4 && (this.modulesLoading() || !!this.modulesError());
  }

  loadPlans(): void {

    if (this.plansLoading()) return;

    this.plansLoading.set(true);
    this.plansError.set('');

    this.api.getSubscriptionPlans().subscribe({

      next: plans => {

        const activePlans = plans.filter(
          plan => plan.isActive
        );

        this.availablePlans.set(activePlans);
        this.plansLoading.set(false);

        if (activePlans.length === 0) {
          this.plansError.set(
            'No active subscription plans are available.'
          );
        }

        if (!this.selectedPlan) {
          this.form.planId = 0;
          this.form.moduleNames = [];
          this.step = Math.min(this.step, 3);
        }
      },

      error: error => {

        console.error(
          'Subscription plans loading failed:',
          error
        );

        this.availablePlans.set([]);
        this.plansLoading.set(false);

        this.plansError.set(
          error.error?.message ||
          'Could not load subscription plans.'
        );

        this.step = Math.min(this.step, 3);
      },
    });
  }
  loadModules(): void {
    if (this.modulesLoading()) return;

    this.modulesLoading.set(true);
    this.modulesError.set('');

    this.api.getModuleOptions().subscribe({
      next: names => {
        this.moduleOptions.set(names);

        // A saved draft may contain a module that is no longer active.
        const selected = new Set(this.form.moduleNames);
        this.form.moduleNames = names.filter(name => selected.has(name));

        this.modulesLoading.set(false);
      },
      error: () => {
        this.modulesLoading.set(false);
        this.modulesError.set('Could not load tenant modules. Please retry.');

        // A draft reopened on Review needs access to the Retry button.
        this.step = Math.min(this.step, 4);
      },
    });
  }

  selectPlan(planId: number): void {
    if (this.form.planId === planId) return;

    this.form.planId = planId;
    this.form.moduleNames = [];
    this.notice.set('');
  }

  toggleModule(name: string, checked: boolean): void {
    const selected = new Set(this.form.moduleNames);

    if (checked) {
      selected.add(name);
    } else {
      selected.delete(name);
    }

    this.form.moduleNames = this.moduleOptions().filter(option =>
      selected.has(option)
    );
  }

  previous(): void {
    if (this.busy() || this.step === 0) return;

    this.step--;
    this.notice.set('');
  }

  saveDraft(): void {
    try {
      sessionStorage.setItem(
        this.draftKey,
        JSON.stringify({
          step: this.step,
          form: this.form,
          planSource: 'api',
        })
      );

      this.notice.set('Draft saved in this browser tab.');
    } catch {
      this.notice.set('Could not save the draft in this browser.');
    }
  }

  private restoreDraft(): void {
    try {
      const raw = sessionStorage.getItem(this.draftKey);
      if (!raw) return;

      const draft = JSON.parse(raw);
      const restored = newApplication();

      for (const group of ['organization', 'contact', 'administrator'] as const) {
        for (const key of Object.keys(restored[group])) {
          const value = draft?.form?.[group]?.[key];

          if (typeof value === 'string') {
            Object.assign(restored[group], { [key]: value });
          }
        }
      }

      const savedPlanId = draft?.form?.planId;

      if (
        draft?.planSource === 'api' &&
        Number.isInteger(savedPlanId) &&
        savedPlanId > 0
      ) {
        restored.planId = savedPlanId;

        const savedNames: unknown = draft.form.moduleNames;
        if (Array.isArray(savedNames)) {
          restored.moduleNames = savedNames.filter(
            (name): name is string => typeof name === 'string'
          );
        }
      }

      this.form = restored;

      const lastStep = restored.planId > 0 ? 5 : 3;
      this.step = Number.isInteger(draft?.step)
        ? Math.max(0, Math.min(lastStep, draft.step))
        : 0;

      this.notice.set('Draft restored.');
    } catch {
      this.notice.set('Could not restore the saved draft.');
    }
  }

  advance(element: HTMLFormElement): void {
    if (this.continueDisabled || this.createdTenantId() !== null) return;
    if (!element.reportValidity()) return;

    this.notice.set('');

    if (this.step < this.steps.length - 1) {
      this.step++;
      return;
    }

    this.busy.set(true);

    this.api.create(this.form).subscribe({
      next: response => {
        this.busy.set(false);

        const tenantId =
          typeof response?.data === 'number'
            ? response.data
            : response?.data?.tenantId;

        if (!response?.success || !tenantId) {
          this.notice.set(
            response?.message ||
              'Could not confirm creation. Check the tenant list.'
          );
          return;
        }

        this.createdTenantId.set(tenantId);

        try {
          sessionStorage.removeItem(this.draftKey);
        } catch {
          // The tenant has already been created.
        }
      },
      error: error => {
        this.busy.set(false);
        this.notice.set(
          error.error?.message ||
            error.error?.title ||
            'Tenant creation failed. Check the API connection and try again.'
        );
      },
    });
  }
}