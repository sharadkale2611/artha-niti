
import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import {
  MAT_DIALOG_DATA,
  MatDialogRef,
  MatDialogModule
} from '@angular/material/dialog';

import { finalize } from 'rxjs';

import { GSTRegistrationService } from '../../../../core/services/gst-registrations.service';
import { ClientService } from '../../../../core/services/client.service';
import { StateService } from '../../../../core/services/state.service';

import type {
  GSTRegistrationCreateDto,
  GSTRegistrationUpdateDto,
  GSTRegistrationResponseDto
} from '../../../../core/models/gst-registration.model';

import type { Client } from '../../../../core/models/client.model';
import type { StateResponseDto } from '../../../../core/models/state.model';

interface GSTRegistrationDialogData {
  mode: 'add' | 'select' | 'edit';
  record?: GSTRegistrationResponseDto;
  records?: GSTRegistrationResponseDto[];
}

@Component({
  selector: 'app-gst-registration-dialog',
  standalone: true,
  imports: [
    FormsModule,
    MatDialogModule
  ],
  templateUrl: './gst-registrations-dialog.html',
  styleUrls: ['./gst-registrations-dialog.css']
})
export class GSTRegistrationDialog implements OnInit {

  private readonly gstService = inject(GSTRegistrationService);
  private readonly clientService = inject(ClientService);
  private readonly stateService = inject(StateService);

  private readonly dialogRef =
    inject(MatDialogRef<GSTRegistrationDialog>);

  private readonly data =
    inject<GSTRegistrationDialogData>(MAT_DIALOG_DATA);

  readonly mode = signal(this.data.mode);

  readonly records = signal<GSTRegistrationResponseDto[]>(
    this.data.records ?? []
  );

  readonly clients = signal<Client[]>([]);
  readonly states = signal<StateResponseDto[]>([]);

  readonly selectedId = signal<number | null>(
    this.data.record?.gstRegistrationId ?? null
  );

  readonly clientId = signal<number | null>(
    this.data.record?.clientId ?? null
  );

  readonly gstin = signal(
    this.data.record?.gstin ?? ''
  );

  readonly legalName = signal(
    this.data.record?.legalName ?? ''
  );

  readonly tradeName = signal(
    this.data.record?.tradeName ?? ''
  );

  readonly registrationType = signal(
    this.data.record?.registrationType ?? 'Regular'
  );

  readonly registrationDate = signal(
    this.data.record?.registrationDate
      ? this.data.record.registrationDate.substring(0, 10)
      : ''
  );

  readonly stateId = signal<number | null>(
    this.data.record?.stateId ?? null
  );

  readonly isComposition = signal(
    this.data.record?.isComposition ?? false
  );

  readonly isReverseChargeApplicable = signal(
    this.data.record?.isReverseChargeApplicable ?? false
  );

  readonly filingFrequency = signal(
    this.data.record?.filingFrequency ?? 'Monthly'
  );

  readonly isPrimary = signal(
    this.data.record?.isPrimary ?? false
  );

  readonly status = signal(
    this.data.record?.status ?? 'Active'
  );

  readonly search = signal('');

  readonly saving = signal(false);
  readonly loadingClients = signal(false);
  readonly loadingStates = signal(false);

  readonly clientsError = signal('');
  readonly statesError = signal('');
  readonly error = signal('');

  readonly registrationTypes = [
    'Regular',
    'Composition',
    'Casual Taxable Person',
    'Non-Resident Taxable Person'
  ];

  readonly filingFrequencies = [
    'Monthly',
    'Quarterly'
  ];

  readonly statusOptions = [
    'Active',
    'Suspended',
    'Cancelled'
  ];

  // DIALOG TITLE
  readonly title = computed(() => {

    switch (this.mode()) {

      case 'add':
        return 'Add GST Registration';

      case 'select':
        return 'Edit GST Registrations';

      case 'edit':
        return 'Edit GST Registration';
    }
  });

  // SEARCH GST REGISTRATIONS
  readonly filtered = computed(() => {

    const q = this.search().trim().toLowerCase();

    return this.records().filter(record =>
      `${record.gstin}
       ${record.legalName}
       ${record.tradeName ?? ''}
       ${record.clientName ?? ''}
       ${record.stateName ?? ''}
       ${record.registrationType}
       ${record.status}`
        .toLowerCase()
        .includes(q)
    );
  });

  // CLIENT VALIDATION
  readonly clientError = computed(() => {

    const id = this.clientId();

    if (id === null || id <= 0) {
      return 'Client is required';
    }

    if (this.loadingClients() || this.clientsError()) {
      return '';
    }

    if (!this.clients().some(client => client.id === id)) {
      return 'Please select a valid client';
    }

    return '';
  });

  // GSTIN VALIDATION
  readonly gstinError = computed(() => {

    const value = this.gstin().trim().toUpperCase();

    if (!value) {
      return 'GSTIN is required';
    }

    if (!/^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][0-9A-Z]Z[0-9A-Z]$/.test(value)) {
      return 'Please enter a valid 15-character GSTIN';
    }

    return '';
  });

  // LEGAL NAME VALIDATION
  readonly legalNameError = computed(() => {

    const value = this.legalName().trim();

    if (!value) {
      return 'Legal name is required';
    }

    if (value.length > 200) {
      return 'Legal name cannot exceed 200 characters';
    }

    return '';
  });

  // TRADE NAME VALIDATION
  readonly tradeNameError = computed(() => {

    const value = this.tradeName().trim();

    if (value.length > 200) {
      return 'Trade name cannot exceed 200 characters';
    }

    return '';
  });

  // REGISTRATION TYPE VALIDATION
  readonly registrationTypeError = computed(() => {

    if (!this.registrationType().trim()) {
      return 'Registration type is required';
    }

    return '';
  });

  // STATE VALIDATION
  readonly stateError = computed(() => {

    const id = this.stateId();

    if (id === null || id <= 0) {
      return 'State is required';
    }

    if (this.loadingStates() || this.statesError()) {
      return '';
    }

    if (!this.states().some(state => state.stateId === id)) {
      return 'Please select an active state';
    }

    return '';
  });

  // FILING FREQUENCY VALIDATION
  readonly filingFrequencyError = computed(() => {

    if (
      this.filingFrequency() &&
      !this.filingFrequencies.includes(this.filingFrequency())
    ) {
      return 'Please select a valid filing frequency';
    }

    return '';
  });

  // STATUS VALIDATION
  readonly statusError = computed(() => {

    if (!this.status().trim()) {
      return 'Status is required';
    }

    if (!this.statusOptions.includes(this.status())) {
      return 'Please select a valid status';
    }

    return '';
  });

  // FORM VALIDATION
  readonly isValid = computed(() =>
    !this.clientError() &&
    !this.gstinError() &&
    !this.legalNameError() &&
    !this.tradeNameError() &&
    !this.registrationTypeError() &&
    !this.stateError() &&
    !this.filingFrequencyError() &&
    !this.statusError() &&
    !this.loadingClients() &&
    !this.loadingStates() &&
    !this.clientsError() &&
    !this.statesError()
  );

  ngOnInit(): void {

    if (this.mode() !== 'select') {
      this.loadClients();
      this.loadStates();
    }

  }

  // GET CLIENTS
  loadClients(): void {

    this.loadingClients.set(true);
    this.clientsError.set('');

    this.clientService.getAll()
      .pipe(
        finalize(() => this.loadingClients.set(false))
      )
      .subscribe({

        next: response => {

          if (!response.success) {

            this.clientsError.set(
              response.message || 'Unable to load clients.'
            );

            this.clients.set([]);
            return;

          }

          this.clients.set(response.data ?? []);

        },

        error: e => {

          this.clientsError.set(
            e.error?.message ||
            e.message ||
            'Unable to load clients.'
          );

        }

      });
  }

  // GET ACTIVE STATES
  loadStates(): void {

    this.loadingStates.set(true);
    this.statesError.set('');

    this.stateService.getActive()
      .pipe(
        finalize(() => this.loadingStates.set(false))
      )
      .subscribe({

        next: rows => {

          this.states.set(
            rows.filter(state =>
              state.isActive && !state.isDeleted
            )
          );

        },

        error: e => {

          this.statesError.set(
            e.error?.message ||
            e.message ||
            'Unable to load states.'
          );

        }

      });
  }

  // SELECT GST REGISTRATION FOR EDIT
  selectRecord(record: GSTRegistrationResponseDto): void {

    this.selectedId.set(record.gstRegistrationId);

    this.clientId.set(record.clientId);
    this.gstin.set(record.gstin);
    this.legalName.set(record.legalName);
    this.tradeName.set(record.tradeName ?? '');
    this.registrationType.set(record.registrationType);

    this.registrationDate.set(
      record.registrationDate
        ? record.registrationDate.substring(0, 10)
        : ''
    );

    this.stateId.set(record.stateId);
    this.isComposition.set(record.isComposition);
    this.isReverseChargeApplicable.set(
      record.isReverseChargeApplicable
    );

    this.filingFrequency.set(
      record.filingFrequency ?? 'Monthly'
    );

    this.isPrimary.set(record.isPrimary);
    this.status.set(record.status);

    this.error.set('');
    this.mode.set('edit');

    this.loadClients();
    this.loadStates();
  }

  // RETURN TO RECORD SELECTION
  back(): void {

    if (this.saving()) {
      return;
    }

    this.error.set('');
    this.mode.set('select');
  }

  // CREATE OR UPDATE GST REGISTRATION
  save(): void {

    if (
      !this.isValid() ||
      this.saving() ||
      this.mode() === 'select'
    ) {
      return;
    }

    const clientId = this.clientId();
    const stateId = this.stateId();

    if (clientId === null || clientId <= 0) {

      this.error.set('Please select a client.');
      return;

    }

    if (stateId === null || stateId <= 0) {

      this.error.set('Please select a state.');
      return;

    }

    this.error.set('');

    const dto: GSTRegistrationCreateDto | GSTRegistrationUpdateDto = {

      clientId,

      gstin: this.gstin().trim().toUpperCase(),

      legalName: this.legalName().trim(),

      tradeName: this.tradeName().trim() || undefined,

      registrationType: this.registrationType(),

      registrationDate: this.registrationDate() || null,

      stateId,

      isComposition: this.isComposition(),

      isReverseChargeApplicable:
        this.isReverseChargeApplicable(),

      filingFrequency: this.filingFrequency() || undefined,

      isPrimary: this.isPrimary(),

      isActive: this.status() === 'Active',

      status: this.status()

    };

    // CREATE GST REGISTRATION
    if (this.mode() === 'add') {

      this.saving.set(true);

      this.gstService.create(dto)
        .pipe(
          finalize(() => this.saving.set(false))
        )
        .subscribe({

          next: response => {

            if (response.success && response.data?.gstRegistrationId) {
              this.dialogRef.close(true);
            } else {
              this.error.set(
                response.message || 'Unable to create GST registration.'
              );
            }

          },

          error: e => {

            this.error.set(
              e.error?.message ||
              e.message ||
              'Unable to create GST registration.'
            );

          }

        });

      return;
    }

    // UPDATE GST REGISTRATION
    const gstRegistrationId = this.selectedId();

    if (gstRegistrationId === null) {

      this.error.set('Invalid GST Registration ID.');
      return;

    }

    this.saving.set(true);

    this.gstService.update(gstRegistrationId, dto)
      .pipe(
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: response => {

          if (response.success && response.data) {
            this.dialogRef.close(true);
          } else {
            this.error.set(
              response.message || 'Unable to update GST registration.'
            );
          }

        },

        error: e => {

          this.error.set(
            e.error?.message ||
            e.message ||
            'Unable to update GST registration.'
          );

        }

      });
  }

  // CLOSE DIALOG
  cancel(): void {

    if (!this.saving()) {
      this.dialogRef.close(false);
    }

  }
}
