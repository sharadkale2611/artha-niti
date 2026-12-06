
import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  Output,
  OnChanges,
  SimpleChanges
} from '@angular/core';
import { FormsModule } from '@angular/forms';

export interface DialogPlan {
  subscriptionPlanId: number;
  planName: string;
  isIncluded: boolean;
}

@Component({
  selector: 'app-plan-module-mapping-dialog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './plan-module-mapping-dialog.html',
  styleUrls: ['./plan-module-mapping-dialog.css']
})
export class PlanModuleMappingDialogComponent implements OnChanges {

  @Input() visible = false;
  @Input() moduleName = '';
  @Input() plans: DialogPlan[] = [];
  @Input() isSaving = false;

  @Output() save = new EventEmitter<DialogPlan[]>();
  @Output() cancel = new EventEmitter<void>();

  draftPlans: DialogPlan[] = [];

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['visible'] || changes['plans']) {
      if (this.visible) {
        this.draftPlans = this.plans.map(plan => ({
          ...plan
        }));
      }
    }
  }

  onCheckboxChange(
    planId: number,
    checked: boolean
  ): void {
    const plan = this.draftPlans.find(
      item => item.subscriptionPlanId === planId
    );

    if (plan) {
      plan.isIncluded = checked;
    }
  }

  saveChanges(): void {
    if (!this.isSaving) {
      this.save.emit(
        this.draftPlans.map(plan => ({ ...plan }))
      );
    }
  }

  cancelChanges(): void {
    if (!this.isSaving) {
      this.cancel.emit();
    }
  }

  onBackdropClick(event: MouseEvent): void {
    if (
      event.target === event.currentTarget &&
      !this.isSaving
    ) {
      this.cancelChanges();
    }
  }
}
