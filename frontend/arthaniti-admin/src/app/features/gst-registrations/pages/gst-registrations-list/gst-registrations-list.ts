
import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { DatePipe, DecimalPipe } from '@angular/common';
import { Router } from '@angular/router';

import {
  MatDialog,
  MatDialogModule
} from '@angular/material/dialog';

import { finalize } from 'rxjs';

import { GSTRegistrationService } from '../../../../core/services/gst-registrations.service';
import { StateService } from '../../../../core/services/state.service';

import type {
  GSTRegistrationResponseDto
} from '../../../../core/models/gst-registration.model';

import { GSTRegistrationDialog } from '../gst-registrations-dialog/gst-registrations-dialog';

@Component({
  selector: 'app-gst-registrations-list',
  standalone: true,
  imports: [
    FormsModule,
    MatDialogModule,
    DatePipe,
    DecimalPipe
  ],
  templateUrl: './gst-registrations-list.html',
  styleUrls: ['./gst-registrations-list.css']
})
export class GSTRegistrationsList implements OnInit {

  private readonly service = inject(GSTRegistrationService);
  private readonly stateService = inject(StateService);
  private readonly dialog = inject(MatDialog);
  private readonly router = inject(Router);

  readonly records = signal<GSTRegistrationResponseDto[]>([]);
  readonly statesById = signal<Record<number, string>>({});

  readonly loading = signal(false);
  readonly deleting = signal(false);
  readonly error = signal('');
  readonly search = signal('');
  readonly stateFilter = signal('');
  readonly typeFilter = signal('');
  readonly statusFilter = signal('');

  readonly states = computed(() =>
    [...new Set(this.records().map(record => record.stateName).filter((state): state is string => !!state))]
      .sort()
  );

  readonly activeCount = computed(() =>
    this.records().filter(record => record.isActive && !record.isDeleted).length
  );

  readonly inactiveCount = computed(() =>
    this.records().filter(record => !record.isActive || record.isDeleted).length
  );

  readonly primaryRecord = computed(() =>
    this.records().find(record => record.isPrimary && record.isActive && !record.isDeleted)
      ?? this.records().find(record => record.isPrimary)
  );

  // SUMMARY COUNTS
  readonly primaryCount = computed(() =>
    this.records().filter(record =>
      record.isPrimary && record.isActive && !record.isDeleted
    ).length
  );

  readonly regularCount = computed(() =>
    this.records().filter(record =>
      !record.isComposition && !record.isDeleted
    ).length
  );

  readonly compositionCount = computed(() =>
    this.records().filter(record =>
      record.isComposition && !record.isDeleted
    ).length
  );

  // SEARCH GST REGISTRATIONS
  readonly filtered = computed(() => {

    const q = this.search().trim().toLowerCase();
    return this.records().filter(record => {
      const matchesSearch = `${record.clientName ?? ''} ${record.gstin} ${record.legalName}
        ${record.tradeName ?? ''} ${record.stateName ?? ''}`.toLowerCase().includes(q);
      const matchesState = !this.stateFilter() || record.stateName === this.stateFilter();
      const matchesType = !this.typeFilter() || record.registrationType === this.typeFilter();
      const isActive = record.isActive && !record.isDeleted;
      const matchesStatus = !this.statusFilter()
        || (this.statusFilter() === 'Active' ? isActive : !isActive);
      return matchesSearch && matchesState && matchesType && matchesStatus;
    });
  });

  clearFilters(): void {
    this.search.set('');
    this.stateFilter.set('');
    this.typeFilter.set('');
    this.statusFilter.set('');
  }

  view(record: GSTRegistrationResponseDto): void {
    this.router.navigate(['/gst-registration', record.gstRegistrationId]);
  }

  exportCsv(): void {
    const headers = ['GSTIN', 'Legal Name', 'Trade Name', 'Registration Type', 'State', 'Status'];
    const rows = this.filtered().map(record => [
      record.gstin, record.legalName, record.tradeName ?? '', record.registrationType,
      record.stateName ?? '', record.isActive ? 'Active' : 'Inactive'
    ]);
    const csv = [headers, ...rows]
      .map(row => row.map(value => `"${String(value).replace(/"/g, '""')}"`).join(','))
      .join('\n');
    const url = URL.createObjectURL(new Blob([csv], { type: 'text/csv;charset=utf-8' }));
    const link = document.createElement('a');
    link.href = url;
    link.download = 'gst-registrations.csv';
    link.click();
    URL.revokeObjectURL(url);
  }

  ngOnInit(): void {
    this.loadStates();
    this.load();
  }

  private loadStates(): void {
    this.stateService.getActive().subscribe({
      next: states => {
        this.statesById.set(
          Object.fromEntries(states.map(state => [state.stateId, state.stateName]))
        );
        this.applyStateNames();
      },
      error: () => {
        this.statesById.set({});
      }
    });
  }

  private applyStateNames(): void {
    const names = this.statesById();
    if (!Object.keys(names).length) return;

    this.records.update(records => records.map(record => ({
      ...record,
      stateName: record.stateName || names[record.stateId]
    })));
  }

  // GET ALL GST REGISTRATIONS
  load(): void {

    this.loading.set(true);
    this.error.set('');

    this.service.getAll()
      .pipe(
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: response => {

          if (!response.success) {
            this.error.set(
              response.message || 'Unable to load GST registrations.'
            );
            this.records.set([]);
            return;
          }

          this.records.set(response.data ?? []);
          this.applyStateNames();
        },

        error: e => {

          this.error.set(
            e.error?.message ||
            e.message ||
            'Unable to load GST registrations.'
          );

        }

      });
  }

  // OPEN ADD / EDIT / SELECT DIALOG
  open(
    mode: 'add' | 'select' | 'edit',
    record?: GSTRegistrationResponseDto
  ): void {

    if (mode === 'add') {
      this.router.navigate(['/gst-registration', 'add']);
      return;
    }

    this.dialog.open(GSTRegistrationDialog, {

      width: '720px',
      maxWidth: '95vw',
      maxHeight: '92vh',
      disableClose: true,

      data: {
        mode,
        record,
        records: this.records()
      }

    })
    .afterClosed()
    .subscribe(saved => {

      if (saved) {
        this.load();
      }

    });
  }

  // DELETE GST REGISTRATION
  remove(record: GSTRegistrationResponseDto): void {

    if (
      this.deleting() ||
      !window.confirm(`Delete GST registration ${record.gstin}?`)
    ) {
      return;
    }

    this.deleting.set(true);
    this.error.set('');

    this.service.delete(record.gstRegistrationId)
      .pipe(
        finalize(() => this.deleting.set(false))
      )
      .subscribe({

        next: response => {

          if (response.success && response.data) {
            this.load();
          } else {
            this.error.set(
              response.message || 'Unable to delete GST registration.'
            );
          }

        },

        error: e => {

          this.error.set(
            e.error?.message ||
            e.message ||
            'Unable to delete GST registration.'
          );

        }

      });
  }
}
