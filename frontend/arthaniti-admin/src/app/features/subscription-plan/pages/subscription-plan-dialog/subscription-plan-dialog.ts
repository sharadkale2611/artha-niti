import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges
} from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

import {
  SubscriptionPlan,
  SubscriptionPlanForm
} from '../../../../core/models/subscription-plan.model';

@Component({
  selector: 'app-subscription-plan-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './subscription-plan-dialog.html',
  styleUrl: './subscription-plan-dialog.css'
})
export class SubscriptionPlanDialogComponent implements OnChanges {
  @Input() plan: SubscriptionPlan | null = null;

  @Output() save = new EventEmitter<SubscriptionPlanForm>();
  @Output() close = new EventEmitter<void>();

  form: SubscriptionPlanForm = this.emptyForm();

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['plan']) {
      this.form = this.plan ? this.toForm(this.plan) : this.emptyForm();
    }
  }

  onNameChange(name: string): void {
    if (!this.plan) {
      this.form.code = this.generatePlanCode(name);
    }
  }

onMonthlyPriceChange(): void {
  const monthly = Number(this.form.monthlyPrice) || 0;

  this.form.annualPrice = this.form.isFree
    ? 0
    : monthly * 12;

  console.log('Monthly:', this.form.monthlyPrice);
  console.log('Annual:', this.form.annualPrice);
}

  private generatePlanCode(name: string): string {
    return name
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .trim()
      .toUpperCase()
      .replace(/[^A-Z0-9]+/g, '_')
      .replace(/^_+|_+$/g, '')
      .slice(0, 50)
      .replace(/_+$/g, '');
  }

  private emptyForm(): SubscriptionPlanForm {
    return {
      code: '',
      name: '',
      description: null,
      trialDays: 0,
      gracePeriodDays: 0,
      displayOrder: 0,
      monthlyPrice: 0,
      annualPrice: 0,
      currencyCode: 'INR',
      maxUsers: 5,
      isUsersUnlimited: false,
      maxBranches: 1,
      isBranchesUnlimited: false,
      storageGb: 5,
      isStorageUnlimited: false,
      modulesIncluded: 5,
      isFree: false,
      isPopular: false,
      isPublic: true,
      isDefault: false,
      isSystemPlan: false,
      isActive: true
    };
  }

  private toForm(plan: SubscriptionPlan): SubscriptionPlanForm {
    return {
      code: plan.code,
      name: plan.name,
      description: plan.description,
      trialDays: plan.trialDays,
      gracePeriodDays: plan.gracePeriodDays,
      displayOrder: plan.displayOrder,
      monthlyPrice: plan.monthlyPrice,
      annualPrice: plan.annualPrice,
      currencyCode: plan.currencyCode || 'INR',
      maxUsers: plan.maxUsers ?? 0,
      isUsersUnlimited: plan.isUsersUnlimited,
      maxBranches: plan.maxBranches ?? 0,
      isBranchesUnlimited: plan.isBranchesUnlimited,
      storageGb: plan.storageGb ?? 0,
      isStorageUnlimited: plan.isStorageUnlimited,
      modulesIncluded: plan.modulesIncluded,
      isFree: plan.isFree,
      isPopular: plan.isPopular,
      isPublic: plan.isPublic,
      isDefault: plan.isDefault,
      isSystemPlan: plan.isSystemPlan,
      isActive: plan.isActive
    };
  }

  // onFreeChange(isFree: boolean): void {
  //   if (isFree) {
  //     this.form.monthlyPrice = 0;
  //     this.form.annualPrice = 0;
  //   }
  // }
  onFreeChange(isFree: boolean): void {
  if (isFree) {
    this.form.monthlyPrice = 0;
    this.form.annualPrice = 0;
  } else {
    this.form.annualPrice = Number(
      (this.form.monthlyPrice * 12).toFixed(2)
    );
  }
}

  onUsersUnlimitedChange(isUnlimited: boolean): void {
    this.form.maxUsers = isUnlimited ? null : 1;
  }

  onBranchesUnlimitedChange(isUnlimited: boolean): void {
    this.form.maxBranches = isUnlimited ? null : 1;
  }

  onStorageUnlimitedChange(isUnlimited: boolean): void {
    this.form.storageGb = isUnlimited ? null : 1;
  }

  submit(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    this.save.emit({
      ...this.form,
      code: this.form.code.trim(),
      name: this.form.name.trim(),
      description: this.form.description?.trim() || null
    });
  }
}
