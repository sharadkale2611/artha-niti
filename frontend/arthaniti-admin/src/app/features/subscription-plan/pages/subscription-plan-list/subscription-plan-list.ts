import { CommonModule, CurrencyPipe } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  OnInit,
  inject
} from '@angular/core';

import { SubscriptionPlanDialogComponent } from '../subscription-plan-dialog/subscription-plan-dialog';
import {
  SubscriptionPlan,
  SubscriptionPlanCreate,
  SubscriptionPlanForm
} from '../../../../core/models/subscription-plan.model';
import { SubscriptionPlanService } from '../../../../core/services/subscription-plan.service';

@Component({
  selector: 'app-subscription-plan-list',
  standalone: true,
  imports: [
    CommonModule,
    CurrencyPipe,
    SubscriptionPlanDialogComponent
  ],
  templateUrl: './subscription-plan-list.html',
  styleUrl: './subscription-plan-list.css'
})
export class SubscriptionPlanListComponent implements OnInit {
  private readonly planService = inject(SubscriptionPlanService);
  private readonly cdr = inject(ChangeDetectorRef);

  plans: SubscriptionPlan[] = [];
  loading = false;
  saving = false;
  errorMessage = '';
  dialogOpen = false;
  selectedPlan: SubscriptionPlan | null = null;

  ngOnInit(): void {
    this.loadPlans();
  }

  // loadPlans(): void {
  //   this.loading = true;
  //   this.errorMessage = '';

  //   this.planService.getAll().subscribe({
  //     next: plans => {
  //       this.plans = plans;
  //       this.loading = false;
  //       this.cdr.detectChanges();
  //     },
  //     error: error => {
  //       this.errorMessage =
  //         error.error?.message ||
  //         'Unable to load subscription plans. Please check your API connection.';
  //       this.loading = false;
  //       this.cdr.detectChanges();
  //     }
  //   });
  // }
 loadPlans(): void {
  this.loading = true;
  this.errorMessage = '';

  this.planService.getAll().subscribe({
    next: plans => {

      // Get temporary duplicate plans from localStorage
      const savedDuplicates = JSON.parse(
        localStorage.getItem('subscriptionPlanDuplicates') || '[]'
      ) as SubscriptionPlan[];

      // Combine database plans and temporary duplicate plans
      this.plans = [...plans, ...savedDuplicates];

      this.loading = false;
      this.cdr.detectChanges();
    },

    error: error => {
      this.errorMessage =
        error.error?.message ||
        'Unable to load subscription plans. Please check your API connection.';

      this.loading = false;
      this.cdr.detectChanges();
    }
  });
}
  openCreate(): void {
    this.selectedPlan = null;
    this.dialogOpen = true;
    this.cdr.detectChanges();
  }

  openEdit(plan: SubscriptionPlan): void {
    if (plan.isSystemPlan) {
      return;
    }

    this.selectedPlan = plan;
    this.dialogOpen = true;
    this.cdr.detectChanges();
  }

  closeDialog(): void {
    if (!this.saving) {
      this.dialogOpen = false;
      this.cdr.detectChanges();
    }
  }

  savePlan(form: SubscriptionPlanForm): void {
    this.saving = true;
    const request = this.selectedPlan
      ? this.planService.update(
          this.selectedPlan.subscriptionPlanId,
          form
        )
      : this.planService.create(this.toCreateRequest(form));

    request.subscribe({
      next: () => {
        this.saving = false;
        this.dialogOpen = false;
        this.cdr.detectChanges();
        this.loadPlans();
      },
      error: error => {
        this.saving = false;
        this.errorMessage =
          error.error?.message || 'Unable to save the subscription plan.';
        this.cdr.detectChanges();
      }
    });
  }

  toggleActive(plan: SubscriptionPlan): void {
    if (plan.isSystemPlan) {
      return;
    }

    this.planService.toggleActive(plan).subscribe({
      next: updated => {
        this.plans = this.plans.map(item =>
          item.subscriptionPlanId === updated.subscriptionPlanId
            ? updated
            : item
        );
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to update the plan status.';
        this.cdr.detectChanges();
      }
    });
  }

  // duplicatePlan(plan: SubscriptionPlan): void {
  //   this.planService.duplicate(plan).subscribe({
  //     next: () => this.loadPlans(),
  //     error: error => {
  //       this.errorMessage =
  //         error.error?.message || 'Unable to duplicate the subscription plan.';
  //       this.cdr.detectChanges();
  //     }
  //   });
  // }
  duplicatePlan(plan: SubscriptionPlan): void {

  const duplicate: SubscriptionPlan = {
    ...plan,
    subscriptionPlanId: -Date.now(),
    code: `${plan.code}-COPY-${Date.now()}`,
    name: `${plan.name} (Copy)`,
    isDefault: false,
    isSystemPlan: false
  };
  const savedDuplicates = JSON.parse(
    localStorage.getItem('subscriptionPlanDuplicates') || '[]'
  ) as SubscriptionPlan[];

  savedDuplicates.push(duplicate);

  localStorage.setItem(
    'subscriptionPlanDuplicates',
    JSON.stringify(savedDuplicates)
  );
  this.plans = [...this.plans, duplicate];

  this.cdr.detectChanges();
}

  trackById(index: number, plan: SubscriptionPlan): number {
    return plan.subscriptionPlanId;
  }

  private toCreateRequest(form: SubscriptionPlanForm): SubscriptionPlanCreate {
    return {
      code: form.code,
      name: form.name,
      description: form.description,
      trialDays: form.trialDays,
      gracePeriodDays: form.gracePeriodDays,
      displayOrder: form.displayOrder,
      monthlyPrice: form.monthlyPrice,
      annualPrice: form.annualPrice,
      currencyCode: form.currencyCode,
      maxUsers: form.maxUsers,
      isUsersUnlimited: form.isUsersUnlimited,
      maxBranches: form.maxBranches,
      isBranchesUnlimited: form.isBranchesUnlimited,
      storageGb: form.storageGb,
      isStorageUnlimited: form.isStorageUnlimited,
      modulesIncluded: form.modulesIncluded,
      isFree: form.isFree,
      isPopular: form.isPopular,
      isPublic: form.isPublic,
      isDefault: form.isDefault,
      isSystemPlan: form.isSystemPlan
    };
  }
}
