import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize } from 'rxjs';

import {
  newApplication,
  type SubscriptionPlanOption,
  type TenantOnboardingDetails,
  type TenantOnboardingUpdateRequest,
} from '../../../core/models/tenant-onboarding';

import { TenantOnboardingService } from '../../../core/services/tenant-onboarding.service';

import { StateService } from '../../../core/services/state.service';
import { CityService } from '../../../core/services/city.service';

import type { StateResponseDto } from '../../../core/models/state.model';
import type { CityResponseDto } from '../../../core/models/city.model';

import { Subscription } from 'rxjs';

@Component({
  selector: 'app-tenant-onboarding',
  standalone: true,
  imports: [FormsModule, CurrencyPipe],
  templateUrl: './tenant-onboarding.html',
  styleUrl: './tenant-onboarding.css',
})
export class TenantOnboarding {

  private readonly api = inject(TenantOnboardingService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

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
    'Review the setup before submitting.',
  ];

  readonly businessTypes = [
    'CA Firm',
    'Accounting Firm',
    'Tax Consultant',
    'Financial Services',
  ];

  // Subscription plans
  readonly availablePlans = signal<SubscriptionPlanOption[]>([]);
  readonly plansLoading = signal(false);
  readonly plansError = signal('');

  // Modules
  readonly moduleOptions = signal<string[]>([]);
  readonly modulesLoading = signal(false);
  readonly modulesError = signal('');

  // General state
  readonly busy = signal(false);
  readonly notice = signal('');
  readonly createdTenantId = signal<number | null>(null);
  // Contact Dropdown
  private readonly stateService = inject(StateService);
  private readonly cityService = inject(CityService);

  readonly states = signal<StateResponseDto[]>([]);
  readonly cities = signal<CityResponseDto[]>([]);

  readonly selectedStateId = signal<number | null>(null);

  readonly statesLoading = signal(false);
  readonly citiesLoading = signal(false);

  readonly statesError = signal('');
  readonly citiesError = signal('');

  private cityRequest?: Subscription;
  // Edit mode
  readonly editMode = signal(false);
  readonly tenantId = signal<number | null>(null);
  readonly tenantContactId = signal<number | null>(null);
  readonly subscriptionPlanId = signal<number | null>(null);
  readonly hasAdministrator = signal(false);

  readonly detailsLoading = signal(false);
  readonly detailsError = signal('');

  form = newApplication();
  step = 0;

  constructor() {
    const raw = this.route.snapshot.paramMap.get('tenantId');

    if (raw !== null) {
      this.editMode.set(true);

      const id = Number(raw);

      if (!Number.isSafeInteger(id) || id <= 0) {
        this.detailsError.set('Invalid tenant ID.');
        return;
      }

      this.tenantId.set(id);
      this.loadTenantDetails(id);

    } else {
      this.restoreDraft();
      this.loadStates();
      this.loadPlans();
      this.loadModules();
    }
  }
  // ==========================================
  // STATE AND CITY DROPDOWN
  // ==========================================

  loadStates(): void {

    if (this.statesLoading()) return;

    this.statesLoading.set(true);
    this.statesError.set('');

    this.stateService.getActive()
      .pipe(
        finalize(() => this.statesLoading.set(false))
      )
      .subscribe({
        next: response => {

          const activeStates = response
            .filter(x => x.isActive && !x.isDeleted)
            .sort((a, b) =>
              a.stateName.localeCompare(b.stateName)
            );

          this.states.set(activeStates);

          if (activeStates.length === 0) {
            this.statesError.set('No active states available.');
            return;
          }

          this.bindContactLocation();
        },

        error: error => {
          this.states.set([]);

          this.statesError.set(
            error.error?.message ||
            'Could not load states.'
          );
        }
      });
  }


  // ==========================================
  // STATE CHANGE
  // ==========================================

  onStateChange(stateId: number | null): void {

    this.cityRequest?.unsubscribe();

    this.selectedStateId.set(null);

    this.form.contact.state = '';
    this.form.contact.city = '';

    this.cities.set([]);
    this.citiesError.set('');
    this.citiesLoading.set(false);

    const state = this.states().find(
      x => x.stateId === stateId
    );

    if (!state) return;

    this.selectedStateId.set(state.stateId);
    this.form.contact.state = state.stateName;

    this.loadCities(state.stateId);
  }


  // ==========================================
  // LOAD CITIES BY STATE ID
  // ==========================================

  loadCities(
    stateId: number,
    existingCity: string = ''
  ): void {

    this.cityRequest?.unsubscribe();

    this.citiesLoading.set(true);
    this.citiesError.set('');
    this.cities.set([]);

    this.cityRequest = this.cityService
      .getByStateId(stateId)
      .pipe(
        finalize(() => this.citiesLoading.set(false))
      )
      .subscribe({

        next: response => {

          const activeCities = response
            .filter(x =>
              x.isActive &&
              !x.isDeleted &&
              x.stateId === stateId
            )
            .sort((a, b) =>
              a.cityName.localeCompare(b.cityName)
            );

          this.cities.set(activeCities);

          const city = activeCities.find(x =>
            x.cityName.trim().toLowerCase() ===
            existingCity.trim().toLowerCase()
          );

          this.form.contact.city = city?.cityName ?? '';

          if (activeCities.length === 0) {
            this.citiesError.set(
              'No active cities available for this state.'
            );
          }
        },

        error: error => {

          this.cities.set([]);

          this.citiesError.set(
            error.error?.message ||
            'Could not load cities.'
          );
        }
      });
  }


  // ==========================================
  // BIND EXISTING STATE AND CITY
  // ==========================================

  private bindContactLocation(): void {

    const stateName = this.form.contact.state ?? '';
    const cityName = this.form.contact.city ?? '';

    const state = this.states().find(x =>
      x.stateName.trim().toLowerCase() ===
      stateName.trim().toLowerCase()
    );

    if (!state) {

      this.cityRequest?.unsubscribe();

      this.selectedStateId.set(null);
      this.cities.set([]);
      this.citiesError.set('');
      this.citiesLoading.set(false);

      this.form.contact.state = '';
      this.form.contact.city = '';

      return;
    }

    this.selectedStateId.set(state.stateId);

    this.form.contact.state = state.stateName;

    this.loadCities(
      state.stateId,
      cityName
    );
  }


  // ==========================================
  // RETRY CITIES API
  // ==========================================

  retryCities(): void {

    const stateId = this.selectedStateId();

    if (stateId === null) return;

    this.loadCities(
      stateId,
      this.form.contact.city
    );
  }
  // ==========================================
  // SELECTED PLAN
  // ==========================================

  get selectedPlan(): SubscriptionPlanOption | undefined {

    return this.availablePlans().find(
      plan => plan.subscriptionPlanId === this.form.planId
    );
  }

  // ==========================================
  // CONTINUE BUTTON VALIDATION
  // ==========================================

  get continueDisabled(): boolean {

    if (
      this.busy() ||
      this.detailsLoading() ||
      !!this.detailsError()
    ) {
      return true;
    }

    if (
      this.editMode() &&
      this.tenantContactId() === null
    ) {
      return true;
    }

    // Contact State and City validation

    if (
      this.step >= 1 &&
      (
        this.statesLoading() ||
        this.citiesLoading() ||
        !!this.statesError() ||
        !!this.citiesError() ||
        this.selectedStateId() === null ||
        !this.cities().some(
          x => x.cityName === this.form.contact.city
        )
      )
    ) {
      return true;
    }

    // Subscription Plan validation

    if (this.step >= 3) {

      const keepingExisting =
        this.editMode() &&
        this.subscriptionPlanId() !== null &&
        this.form.planId === this.subscriptionPlanId();

      if (
        !keepingExisting &&
        (
          this.plansLoading() ||
          !!this.plansError() ||
          !this.selectedPlan
        )
      ) {
        return true;
      }
    }

    // Modules validation

    return this.step >= 4 &&
      (
        this.modulesLoading() ||
        !!this.modulesError()
      );
  }
  // ==========================================
  // GET TENANT DETAILS
  // ==========================================

  loadTenantDetails(id: number): void {

    this.detailsLoading.set(true);
    this.detailsError.set('');

    this.api.getById(id)
      .pipe(
        finalize(() => this.detailsLoading.set(false))
      )
      .subscribe({

        next: response => {

          if (
            !response.success ||
            !response.data ||
            response.data.tenantId !== id
          ) {

            this.detailsError.set(
              response.message ||
              'Tenant details not found.'
            );

            return;
          }

          this.bindTenantDetails(response.data);

          if (this.tenantContactId() === null) {

            this.detailsError.set(
              'No contact record exists. This tenant cannot be updated through onboarding.'
            );

            return;
          }

          this.loadStates();
          this.loadPlans();
          this.loadModules();
        },

        error: error => {

          this.detailsError.set(
            error.error?.message ||
            'Could not load tenant details.'
          );
        },
      });
  }

  // ==========================================
  // BIND EXISTING TENANT DATA
  // ==========================================

  private bindTenantDetails(
    data: TenantOnboardingDetails
  ): void {

    this.tenantContactId.set(data.tenantContactId);
    this.subscriptionPlanId.set(data.planId);
    this.hasAdministrator.set(data.administrator !== null);

    this.form = {

      organization: {
        tenantName: data.organization.tenantName,
        displayName: data.organization.displayName ?? '',
        businessType: data.organization.businessType ?? '',
        tenantCode: data.organization.tenantCode,
        subdomain: data.organization.subdomain,
      },

      contact: {
        contactPersonName:
          data.contact?.contactPersonName ?? '',

        email:
          data.contact?.email ?? '',

        phoneNumber:
          data.contact?.phoneNumber ?? '',

        gstin:
          data.contact?.gstin ?? '',

        pan:
          data.contact?.pan ?? '',

        city:
          data.contact?.city ?? '',

        state:
          data.contact?.state ?? '',

        pinCode:
          data.contact?.pinCode ?? '',

        address:
          data.contact?.address ?? '',
      },

      administrator: {
        fullName: data.administrator?.fullName ?? '',
        email: data.administrator?.email ?? '',
        roleCode: data.administrator?.roleCode ?? 'TenantAdmin',
      },

      planId: data.planId ?? 0,

      moduleNames: [
        ...new Map(
          (data.moduleNames ?? []).map(
            name => [name.toLowerCase(), name]
          )
        ).values()
      ],
    };

    this.step = 0;
  }

  // ==========================================
  // GET SUBSCRIPTION PLANS
  // ==========================================

  loadPlans(): void {

    if (this.plansLoading()) return;

    this.plansLoading.set(true);
    this.plansError.set('');

    this.api.getSubscriptionPlans()
      .pipe(
        finalize(() => this.plansLoading.set(false))
      )
      .subscribe({

        next: plans => {

          const activePlans = plans.filter(
            plan => plan.isActive
          );

          this.availablePlans.set(activePlans);

          if (activePlans.length === 0) {

            this.plansError.set(
              'No active subscription plans are available.'
            );
          }

          if (!this.editMode() && !this.selectedPlan) {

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

          this.plansError.set(
            error.error?.message ||
            'Could not load subscription plans.'
          );

          if (!this.editMode()) {
            this.step = Math.min(this.step, 3);
          }
        },
      });
  }

  // ==========================================
  // GET MODULE OPTIONS
  // ==========================================

  loadModules(): void {

    if (this.modulesLoading()) return;

    this.modulesLoading.set(true);
    this.modulesError.set('');

    this.api.getModuleOptions()
      .pipe(
        finalize(() => this.modulesLoading.set(false))
      )
      .subscribe({

        next: names => {

          const options = new Map<string, string>();

          for (const name of names) {
            options.set(name.toLowerCase(), name);
          }

          if (this.editMode()) {

            // Preserve existing tenant modules
            for (const name of this.form.moduleNames) {
              options.set(name.toLowerCase(), name);
            }

          } else {

            const selected = new Set(
              this.form.moduleNames.map(
                name => name.toLowerCase()
              )
            );

            this.form.moduleNames = [
              ...options.values()
            ].filter(
              name => selected.has(name.toLowerCase())
            );
          }

          this.moduleOptions.set([
            ...options.values()
          ]);
        },

        error: () => {

          this.modulesError.set(
            'Could not load tenant modules. Please retry.'
          );

          this.step = Math.min(this.step, 4);
        },
      });
  }

  // ==========================================
  // SELECT SUBSCRIPTION PLAN
  // ==========================================

  keepExistingPlan(): void {
    const id = this.subscriptionPlanId();
    if (id !== null) this.form.planId = id;
  }

  selectPlan(planId: number): void {

    if (!this.availablePlans().some(p => p.subscriptionPlanId === planId)) return;
    if (this.form.planId === planId) return;

    this.form.planId = planId;
    if (!this.editMode()) this.form.moduleNames = [];

    this.notice.set('');
  }

  // ==========================================
  // SELECT / REMOVE MODULE
  // ==========================================

  toggleModule(
    name: string,
    checked: boolean
  ): void {

    const selected = new Set(this.form.moduleNames);

    if (checked) {
      selected.add(name);
    } else {
      selected.delete(name);
    }

    this.form.moduleNames = [...selected];
  }

  // ==========================================
  // PREVIOUS STEP
  // ==========================================

  previous(): void {

    if (this.busy() || this.step === 0) return;

    this.step--;
    this.notice.set('');
  }

  // ==========================================
  // SAVE DRAFT
  // ==========================================

  saveDraft(): void {

    if (this.editMode()) return;

    try {

      sessionStorage.setItem(
        this.draftKey,
        JSON.stringify({
          step: this.step,
          form: this.form,
          planSource: 'api',
        })
      );

      this.notice.set(
        'Draft saved in this browser tab.'
      );

    } catch {

      this.notice.set(
        'Could not save the draft.'
      );
    }
  }

  // ==========================================
  // RESTORE DRAFT
  // ==========================================

  private restoreDraft(): void {

    try {

      const raw = sessionStorage.getItem(this.draftKey);

      if (!raw) return;

      const draft = JSON.parse(raw);
      const restored = newApplication();

      for (
        const group of [
          'organization',
          'contact',
          'administrator'
        ] as const
      ) {

        for (const key of Object.keys(restored[group])) {

          const value = draft?.form?.[group]?.[key];

          if (typeof value === 'string') {

            Object.assign(
              restored[group],
              { [key]: value }
            );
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

        const savedNames: unknown =
          draft.form.moduleNames;

        if (Array.isArray(savedNames)) {

          restored.moduleNames = savedNames.filter(
            (name): name is string =>
              typeof name === 'string'
          );
        }
      }

      restored.administrator.roleCode = 'TenantAdmin';
      this.form = restored;

      // Revalidate all steps after restoring a draft.
      this.step = 0;

      this.notice.set('Draft restored.');

    } catch {

      this.notice.set(
        'Could not restore the saved draft.'
      );
    }
  }

  // ==========================================
  // CONTINUE / CREATE / UPDATE
  // ==========================================

  advance(element: HTMLFormElement): void {

    if (
      this.continueDisabled ||
      this.createdTenantId() !== null ||
      !element.reportValidity()
    ) {
      return;
    }

    this.notice.set('');

    if (this.step < this.steps.length - 1) {

      this.step++;
      return;
    }

    const id = this.tenantId();
    const contactId = this.tenantContactId();

    if (this.editMode() && (!id || !contactId)) {

      this.notice.set(
        'Tenant ID or contact ID is missing.'
      );

      return;
    }

    const request: TenantOnboardingUpdateRequest = {

      organization: {
        ...this.form.organization
      },

      tenantContactId: contactId ?? 0,

      administrator: { ...this.form.administrator },

      planId: this.form.planId === this.subscriptionPlanId()
        ? null : this.form.planId,

      contact: {
        ...this.form.contact
      },

      moduleNames: [
        ...this.form.moduleNames
      ],
    };

    this.busy.set(true);

    // Edit mode = PUT
    // Create mode = POST

    const operation = this.editMode()
      ? this.api.update(id!, request)
      : this.api.create(this.form);

    operation
      .pipe(
        finalize(() => this.busy.set(false))
      )
      .subscribe({

        next: response => {

          const savedId =
            typeof response.data === 'number'
              ? response.data
              : response.data?.tenantId;

          if (!response.success || !savedId) {

            this.notice.set(
              response.message ||
              'Could not confirm save.'
            );

            return;
          }

          this.createdTenantId.set(savedId);

          if (!this.editMode()) {

            try {

              sessionStorage.removeItem(this.draftKey);

            } catch {
              // Tenant has already been created.
            }
          }
        },

        error: error => {

          this.notice.set(
            error.error?.message ||
            error.error?.title ||
            'Tenant save failed. Please retry.'
          );
        },
      });
  }

  // ==========================================
  // BACK TO TENANTS LIST
  // ==========================================

  goBack(): void {

    void this.router.navigate(['/tenants']);
  }
}