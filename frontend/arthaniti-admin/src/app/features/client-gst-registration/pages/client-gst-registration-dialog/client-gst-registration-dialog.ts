
import {
  Component,
  EventEmitter,
  Input,
  Output,
  OnInit
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';

import {
  CreateClientGSTRegistration
} from '../../../../core/models/client-gst-registration.model';

import { ClientService } from '../../../../core/services/client.service';
import { StateService } from '../../../../core/services/state.service';

import { Client } from '../../../../core/models/client.model';
import { StateResponseDto } from '../../../../core/models/state.model';

export interface GstRegistrationModel
  extends CreateClientGSTRegistration {

  gstRegistrationId?: number;
  tenantId?: number;

  isActive?: boolean;
  isDeleted?: boolean;

  createdAt?: string;
  createdBy?: string;
  updatedAt?: string;
  updatedBy?: string;

  clientName?: string;
  stateName?: string;
}

const emptyModel = (): GstRegistrationModel => ({
  clientId: 0,
  gstin: '',
  legalName: '',
  tradeName: '',
  registrationType: 'Regular',
  registrationDate: '',
  stateId: 0,
  isComposition: false,
  isReverseChargeApplicable: false,
  filingFrequency: 'Monthly',
  isPrimary: false,
  status: 'Active'
});

@Component({
  selector: 'app-gst-registration-dialog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './client-gst-registration-dialog.html',
  styleUrls: ['./client-gst-registration-dialog.css']
})
export class GstRegistrationDialogComponent implements OnInit {

  @Input() isOpen = false;
  @Input() isEdit = false;
  @Input() saving = false;
  @Input() errorMessage = '';

  @Input()
  set registration(value: GstRegistrationModel | null) {
    this.model = value
      ? { ...emptyModel(), ...value }
      : emptyModel();
  }

  @Output() dismissed = new EventEmitter<void>();

  @Output()
  saved = new EventEmitter<GstRegistrationModel>();

  model: GstRegistrationModel = emptyModel();

  // Dropdown data
  clients: Client[] = [];
  states: StateResponseDto[] = [];

  // Loading states
  loadingClients = false;
  loadingStates = false;

  // Error messages
  clientError = '';
  stateError = '';

  constructor(
    private clientService: ClientService,
    private stateService: StateService
  ) {}

  ngOnInit(): void {
    this.loadClients();
    this.loadStates();
  }

  // LOAD CLIENTS
  loadClients(): void {
    this.loadingClients = true;
    this.clientError = '';

    this.clientService.getAll().subscribe({
      next: response => {
        this.clients = response.data || [];
        this.loadingClients = false;

        if (this.clients.length === 0) {
          this.clientError = 'No clients found.';
        }
      },
      error: error => {
        console.error('Client loading error:', error);

        this.clientError =
          error?.error?.message || 'Unable to load clients.';

        this.loadingClients = false;
      }
    });
  }

  // LOAD ACTIVE STATES
  loadStates(): void {
    this.loadingStates = true;
    this.stateError = '';

    this.stateService.getActive().subscribe({
      next: response => {
        this.states = response || [];
        this.loadingStates = false;

        if (this.states.length === 0) {
          this.stateError = 'No active states found.';
        }
      },
      error: error => {
        console.error('State loading error:', error);

        this.stateError =
          error?.error?.message || 'Unable to load states.';

        this.loadingStates = false;
      }
    });
  }

  // CLOSE DIALOG
  close(): void {
    if (!this.saving) {
      this.dismissed.emit();
    }
  }

  // BACKDROP CLICK
  onBackdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.close();
    }
  }

  // NORMALIZE GSTIN
  normalizeGstin(): void {
    this.model.gstin =
      (this.model.gstin || '').toUpperCase();
  }

  // SUBMIT FORM
  submit(form: NgForm): void {

    if (form.invalid || this.saving) {
      form.control.markAllAsTouched();
      return;
    }

    if (!this.model.clientId || !this.model.stateId) {
      return;
    }

    const payload: GstRegistrationModel = {

      clientId: Number(this.model.clientId),

      gstin: this.model.gstin.trim().toUpperCase(),

      legalName: this.model.legalName.trim(),

      tradeName: this.model.tradeName?.trim() || '',

      registrationType:
        this.model.registrationType.trim(),

      registrationDate:
        this.model.registrationDate || undefined,

      stateId: Number(this.model.stateId),

      isComposition: this.model.isComposition,

      isReverseChargeApplicable:
        this.model.isReverseChargeApplicable,

      filingFrequency:
        this.model.filingFrequency || '',

      isPrimary: this.model.isPrimary,

      status: this.model.status || 'Active'
    };

    this.saved.emit(payload);
  }
}
