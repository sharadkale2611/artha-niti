
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges,
   ChangeDetectorRef,
  inject
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize, forkJoin, timeout } from 'rxjs';

import { TaxGroupService } from '../../../../core/services/tax-group.service';
import { TaxRateService } from '../../../../core/services/tax-rate.service';
import { TaxGroupDetailService } from '../../../../core/services/tax-group-detail.service';
import type {
  TaxGroupDetailResponseDto,
  TaxGroupDetailUpdateDto
} from '../../../../core/models/tax-group-detail.model';
import type {
  TaxGroupCreateDto,
  TaxGroupResponseDto,
  TaxGroupUpdateDto
} from '../../../../core/models/tax-group.model';
import type { TaxRateResponseDto } from '../../../../core/models/tax-rate.model';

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
  private readonly taxRateService = inject(TaxRateService);
  private readonly detailService = inject(TaxGroupDetailService);
  private readonly cdr = inject(ChangeDetectorRef);

  @Input() group: TaxGroupResponseDto | null = null;
  @Input() mode: DialogMode = 'create';

  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();

  loading = false;
  error = '';
  mappingNotice = '';
  mappingLoading = false;
  mappingSaving = false;
  savingMappingId: number | null = null;
  deletingMappingId: number | null = null;
  taxRates: TaxRateResponseDto[] = [];
  taxGroupDetails: TaxGroupDetailResponseDto[] = [];
  selectedTaxRateId: number | null = null;
  selectedSequence = 1;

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
      this.loadMappingData();
    }
  }

  get isViewMode(): boolean {
    return this.mode === 'view';
  }

  get isBusy(): boolean {
    return this.loading ||
      this.mappingLoading ||
      this.mappingSaving ||
      this.savingMappingId !== null ||
      this.deletingMappingId !== null;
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
    this.mappingNotice = '';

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

  get availableTaxRates(): TaxRateResponseDto[] {
    return this.taxRates.filter(rate =>
      rate.isActive &&
      !rate.isDeleted &&
      !this.taxGroupDetails.some(
        detail => detail.taxRateId === rate.taxRateId
      )
    );
  }

  get totalTaxRate(): number {
    const activeRateIds = new Set(
      this.taxRates
        .filter(rate => rate.isActive && !rate.isDeleted)
        .map(rate => rate.taxRateId)
    );

    return this.taxGroupDetails
      .filter(detail => detail.isActive && activeRateIds.has(detail.taxRateId))
      .reduce((total, detail) => total + detail.rate, 0);
  }

  availableRatesFor(detail: TaxGroupDetailResponseDto): TaxRateResponseDto[] {
    return this.taxRates.filter(rate =>
      !rate.isDeleted &&
      (rate.isActive || rate.taxRateId === detail.taxRateId) &&
      (
        rate.taxRateId === detail.taxRateId ||
        !this.taxGroupDetails.some(
          other =>
            other.taxGroupDetailId !== detail.taxGroupDetailId &&
            other.taxRateId === rate.taxRateId
        )
      )
    );
  }

  addMapping(): void {
    if (
      !this.group ||
      this.selectedTaxRateId === null ||
      this.isBusy
    ) {
      return;
    }

    if (!Number.isInteger(this.selectedSequence) || this.selectedSequence < 1) {
      this.error = 'Sequence must be a positive whole number.';
      return;
    }

    if (this.taxGroupDetails.some(
      detail => detail.taxRateId === this.selectedTaxRateId
    )) {
      this.error = 'This Tax Rate is already mapped to the group.';
      return;
    }

    this.error = '';
    this.mappingNotice = '';
    this.mappingSaving = true;

    this.detailService.create({
      taxGroupId: this.group.taxGroupId,
      taxRateId: this.selectedTaxRateId,
      sequence: this.selectedSequence,
      isActive: true
    })
      .pipe(finalize(() => this.mappingSaving = false))
      .subscribe({
        next: () => {
          this.selectedTaxRateId = null;
          this.mappingNotice = 'Tax Rate mapped successfully.';
          this.loadMappings();
        },
        error: error => {
          this.error = this.describeError(
            error,
            'Unable to map Tax Rate.'
          );
        }
      });
  }

  updateMapping(detail: TaxGroupDetailResponseDto): void {
    if (!this.group || this.isBusy) return;

    if (!Number.isInteger(detail.sequence) || detail.sequence < 1) {
      this.error = 'Sequence must be a positive whole number.';
      this.loadMappings();
      return;
    }

    if (this.taxGroupDetails.some(
      other =>
        other.taxGroupDetailId !== detail.taxGroupDetailId &&
        other.taxRateId === detail.taxRateId
    )) {
      this.error = 'This Tax Rate is already mapped to the group.';
      this.loadMappings();
      return;
    }

    this.error = '';
    this.mappingNotice = '';
    this.savingMappingId = detail.taxGroupDetailId;

    const dto: TaxGroupDetailUpdateDto = {
      taxGroupId: this.group.taxGroupId,
      taxRateId: detail.taxRateId,
      sequence: detail.sequence,
      isActive: detail.isActive
    };

    this.detailService.update(detail.taxGroupDetailId, dto)
      .pipe(finalize(() => this.savingMappingId = null))
      .subscribe({
        next: () => {
          this.mappingNotice = 'Tax Rate mapping updated.';
          this.loadMappings();
        },
        error: error => {
          this.error = this.describeError(
            error,
            'Unable to update Tax Rate mapping.'
          );
          this.loadMappings();
        }
      });
  }

  removeMapping(detail: TaxGroupDetailResponseDto): void {
    if (this.isBusy) return;
    if (!window.confirm(`Remove ${detail.taxName ?? 'this Tax Rate'} from the group?`)) {
      return;
    }

    this.error = '';
    this.mappingNotice = '';
    this.deletingMappingId = detail.taxGroupDetailId;

    this.detailService.delete(detail.taxGroupDetailId)
      .pipe(finalize(() => this.deletingMappingId = null))
      .subscribe({
        next: () => {
          this.mappingNotice = 'Tax Rate removed from the group.';
          this.loadMappings();
        },
        error: error => {
          this.error = this.describeError(
            error,
            'Unable to remove Tax Rate mapping.'
          );
        }
      });
  }
  private loadMappingData(): void {

    this.taxRates = [];
    this.taxGroupDetails = [];
    this.selectedTaxRateId = null;
    this.selectedSequence = 1;

    if (!this.group) {
      this.mappingLoading = false;
      return;
    }

    this.mappingLoading = true;
    this.error = '';

    forkJoin({
      rates: this.taxRateService.getAll(),
      details: this.detailService.getAll(
        this.group.taxGroupId
      )
    })
      .pipe(
        timeout(15000),
        finalize(() => {
          this.mappingLoading = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: result => {

          if (
            !Array.isArray(result.rates) ||
            !Array.isArray(result.details)
          ) {
            this.error = 'Invalid Tax Rate API response.';
            return;
          }

          this.taxRates = result.rates;
          this.setMappings(result.details);
        },
        error: error => {
          this.error = this.describeError(
            error,
            'Unable to load Tax Rate mappings.'
          );
        }
      });
  }

  private loadMappings(): void {

    if (!this.group) return;

    this.mappingLoading = true;

    this.detailService
      .getAll(this.group.taxGroupId)
      .pipe(
        timeout(15000),
        finalize(() => {
          this.mappingLoading = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: details => {

          if (!Array.isArray(details)) {
            this.error = 'Invalid mapping API response.';
            return;
          }

          this.setMappings(details);
        },
        error: error => {
          this.error = this.describeError(
            error,
            'Unable to load Tax Rate mappings.'
          );
        }
      });
  }

  private setMappings(details: TaxGroupDetailResponseDto[]): void {
    this.taxGroupDetails = [...details].sort(
      (left, right) => left.sequence - right.sequence
    );
    this.selectedSequence = this.taxGroupDetails.reduce(
      (next, detail) => Math.max(next, detail.sequence + 1),
      1
    );
  }

  private describeError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      return error.error?.message || error.message || fallback;
    }

    return error instanceof Error ? error.message : fallback;
  }

  close(): void {
    if (this.isBusy) return;
    this.closed.emit();
  }

  save(): void {
    if (this.isBusy || this.isViewMode) return;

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
