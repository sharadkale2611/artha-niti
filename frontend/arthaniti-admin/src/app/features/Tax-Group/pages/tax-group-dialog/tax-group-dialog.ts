
import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges,
  inject
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';

// import { TaxGroupService } from '../../../../../core/services/tax-group.service';
import { TaxGroupService } from '../../../../core/services/tax-group.service';
import type { TaxGroupCreateDto,TaxGroupResponseDto,TaxGroupUpdateDto } from '../../../../core/models/tax-group.model';

type DialogMode = 'create' | 'edit' | 'view';

@Component({
  selector: 'app-tax-group-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tax-group-dialog.html',
  styleUrl: './tax-group-dialog.css'
})
export class TaxGroupDialog implements OnChanges {

  private readonly service = inject(TaxGroupService);

  @Input() group: TaxGroupResponseDto | null = null;
  @Input() mode: DialogMode = 'create';

  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();

  loading = false;
  error = '';

  form = {
    groupName: '',
    description: '',
    effectiveFrom: '',
    effectiveTo: '',
    isActive: true
  };

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['group'] || changes['mode']) {
      this.resetForm();
    }
  }

  get isViewMode(): boolean {
    return this.mode === 'view';
  }

  get dialogTitle(): string {
    if (this.mode === 'edit') return 'Edit Tax Group';
    if (this.mode === 'view') return 'Tax Group Details';
    return 'Add Tax Group';
  }

  get dialogSubtitle(): string {
    if (this.mode === 'edit') {
      return 'Update tax group information.';
    }

    if (this.mode === 'view') {
      return 'View tax group information.';
    }

    return 'Create a new tax group for your organization.';
  }

  resetForm(): void {
    this.error = '';

    if (this.group) {
      this.form = {
        groupName: this.group.groupName,
        description: this.group.description ?? '',
        effectiveFrom: this.group.effectiveFrom?.substring(0, 10) ?? '',
        effectiveTo: this.group.effectiveTo?.substring(0, 10) ?? '',
        isActive: this.group.isActive
      };
    } else {
      this.form = {
        groupName: '',
        description: '',
        effectiveFrom: '',
        effectiveTo: '',
        isActive: true
      };
    }
  }

  close(): void {
    if (this.loading) return;
    this.closed.emit();
  }

  save(): void {
    if (this.loading || this.isViewMode) return;

    this.error = '';

    const groupName = this.form.groupName.trim();

    if (!groupName) {
      this.error = 'Tax Group Name is required.';
      return;
    }

    if (
      this.form.effectiveFrom &&
      this.form.effectiveTo &&
      this.form.effectiveTo < this.form.effectiveFrom
    ) {
      this.error = 'Effective To cannot be earlier than Effective From.';
      return;
    }

    const dto: TaxGroupCreateDto = {
      groupName,
      description: this.form.description.trim() || null,
      effectiveFrom: this.form.effectiveFrom || null,
      effectiveTo: this.form.effectiveTo || null,
      isActive: this.form.isActive
    };

    this.loading = true;

    if (this.mode === 'edit' && this.group) {
      const updateDto: TaxGroupUpdateDto = dto;

      this.service.update(this.group.taxGroupId, updateDto)
        .pipe(finalize(() => this.loading = false))
        .subscribe({
          next: () => this.saved.emit(),
          error: error => {
            this.error =
              error.error?.message ||
              error.message ||
              'Unable to update tax group.';
          }
        });

    } else {
      this.service.create(dto)
        .pipe(finalize(() => this.loading = false))
        .subscribe({
          next: () => this.saved.emit(),
          error: error => {
            this.error =
              error.error?.message ||
              error.message ||
              'Unable to create tax group.';
          }
        });
    }
  }
}
