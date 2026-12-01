import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { modules,newApplication,plans } from '../../../core/models/tenant-onboarding';
import { TenantOnboardingService } from '../../../core/services/tenant-onboarding.service';

@Component({
  selector: 'app-tenant-onboarding', standalone: true, imports: [FormsModule],
  templateUrl: './tenant-onboarding.html', styleUrls: ['./tenant-onboarding.css']
})
export class TenantOnboarding {
  private readonly api = inject(TenantOnboardingService);
  private readonly key = 'arthaniti.onboarding.v1';
  readonly steps = ['Organization', 'Contact', 'Administrator', 'Plan', 'Modules', 'Review'];
  readonly hints = ['Tell us about the organization.', 'Add primary contact and registered address.',
    'Set up the first tenant administrator.', 'Choose a subscription for this organization.',
    'Configure the initial application modules.', 'Review the setup before creating the tenant.'];
  readonly plans = plans;
  readonly modules = modules;
  form = newApplication();
  step = 0;
  readonly busy = signal(false);
  readonly notice = signal('');
  readonly created = signal<number | null>(null);

  constructor() {
    try {
      const raw = sessionStorage.getItem(this.key);
      if (raw) {
        const draft = JSON.parse(raw);
        const blank = newApplication();
        for (const group of ['organization', 'contact', 'administrator'] as const) {
          for (const key of Object.keys(blank[group])) {
            const value = draft.form?.[group]?.[key];
            if (typeof value === 'string') Object.assign(blank[group], { [key]: value });
          }
        }
        const plan = plans.find(p => p.id === draft.form?.planId);
        if (plan && Array.isArray(draft.form.moduleNames)) {
          blank.planId = plan.id;
          blank.moduleNames = modules.slice(0, plan.count).filter(m => draft.form.moduleNames.includes(m));
          this.form = blank;
          this.step = Number.isInteger(draft.step) ? Math.max(0, Math.min(5, draft.step)) : 0;
          this.notice.set('Draft restored.');
        }
      }
    } catch { this.notice.set('Draft could not be restored.'); }
  }

  get plan() { return plans.find(p => p.id === this.form.planId)!; }

  selectPlan(id: number) {
    this.form.planId = id;
    this.form.moduleNames = modules.slice(0, this.plan.count);
  }

  toggle(name: string, checked: boolean) {
    this.form.moduleNames = modules.slice(0, this.plan.count).filter(m =>
      m === name ? checked : this.form.moduleNames.includes(m));
  }

  saveDraft() {
    try {
      sessionStorage.setItem(this.key, JSON.stringify({ step: this.step, form: this.form }));
      this.notice.set('Draft saved in this browser tab.');
    } catch { this.notice.set('Draft could not be saved.'); }
  }

  previous() { this.step--; this.notice.set(''); }

  advance(element: HTMLFormElement) {
    if (this.busy() || this.created() || !element.reportValidity()) return;
    this.notice.set('');
    if (this.step < 5) { this.step++; return; }
    this.busy.set(true);
    this.api.create(this.form).subscribe({
      next: response => {
        this.busy.set(false);
        const id = typeof response?.data === 'number' ? response.data : response?.data?.tenantId;
        if (!response?.success || !id) {
          this.notice.set(response?.message || 'Could not confirm creation. Check the tenant list.');
          return;
        }
        this.created.set(id);
        try { sessionStorage.removeItem(this.key); } catch { /* Storage unavailable. */ }
      },
      error: err => {
        this.busy.set(false);
        this.notice.set(err.error?.message || err.error?.title || 'Creation failed. Check API availability and your sign-in.');
      }
    });
  }
}
