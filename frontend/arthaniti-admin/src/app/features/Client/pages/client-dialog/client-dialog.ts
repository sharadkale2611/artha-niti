
import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges
} from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Client, CreateClient } from '../../../../core/models/client.model';
import { CityResponseDto } from '../../../../core/models/city.model';
import { StateResponseDto } from '../../../../core/models/state.model';
import { CityService } from '../../../../core/services/city.service';
import { StateService } from '../../../../core/services/state.service';
import { ClientService } from '../../../../core/services/client.service';

@Component({
  selector: 'app-client-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './client-dialog.html',
  styleUrl: './client-dialog.css'
})
export class ClientDialogComponent implements OnInit, OnChanges {

  @Input() client: Client | null = null;
  @Input() saving = false;
  @Input() readOnly = false;
  @Input() errorMessage = '';

  @Output() save = new EventEmitter<CreateClient>();
  @Output() close = new EventEmitter<void>();

  form: CreateClient = this.emptyForm();

  cities: CityResponseDto[] = [];
  states: StateResponseDto[] = [];

  groups: Array<{ id: number; name: string }> = [];

  assignedUsers: Array<{
    tenantUserId: number;
    fullName: string;
    email: string;
  }> = [];

  lookupErrors: string[] = [];
  loadingCities = false;
  loadingLookups = false;

  readonly serviceOptions = [
    'GST',
    'ITR',
    'Audit',
    'TDS',
    'Tax Advisory',
    'Payroll',
    'Accounting',
    'Company Compliance'
  ];

  constructor(
    private cityService: CityService,
    private stateService: StateService,
    private clientService: ClientService
  ) {}

  ngOnInit(): void {
    this.loadLookups();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['client']) {
      this.form = this.client
        ? this.mapClientToForm(this.client)
        : this.emptyForm();

      this.cities = [];

      if (this.form.stateId) {
        this.loadCities(this.form.stateId, this.form.cityId);
      }
    }
  }

  private loadLookups(): void {
    this.loadingLookups = true;
    this.lookupErrors = [];

    let completed = 0;

    const finish = () => {
      completed++;
      if (completed === 3) {
        this.loadingLookups = false;
      }
    };

    this.clientService.getGroups().subscribe({
      next: response => {
        this.groups = response.success ? response.data ?? [] : [];
        if (!response.success) {
          this.addLookupError(response.message || 'Unable to load groups.');
        }
        finish();
      },
      error: () => {
        this.addLookupError('Unable to load client groups.');
        finish();
      }
    });

    this.clientService.getAssignedUsers().subscribe({
      next: response => {
        this.assignedUsers = response.success ? response.data ?? [] : [];
        if (!response.success) {
          this.addLookupError(response.message || 'Unable to load assigned users.');
        }
        finish();
      },
      error: () => {
        this.addLookupError('Unable to load assigned users.');
        finish();
      }
    });

    this.stateService.getActive().subscribe({
      next: states => {
        this.states = states.filter(
          state => state.isActive && !state.isDeleted
        );

        if (this.form.stateId) {
          this.loadCities(this.form.stateId, this.form.cityId);
        }

        finish();
      },
      error: () => {
        this.states = [];
        this.addLookupError('Unable to load states.');
        finish();
      }
    });
  }

  loadCities(stateId: number, selectedCityId?: number): void {
    this.loadingCities = true;

    this.cityService.getByStateId(stateId).subscribe({
      next: cities => {
        this.cities = cities.filter(
          city => city.isActive && !city.isDeleted
        );

        if (
          selectedCityId &&
          !this.cities.some(city => city.cityId === selectedCityId)
        ) {
          this.form.cityId = undefined;
        }

        this.loadingCities = false;
      },
      error: () => {
        this.cities = [];
        this.form.cityId = undefined;
        this.loadingCities = false;
        this.addLookupError('Unable to load cities.');
      }
    });
  }

  onStateChange(stateId: number | undefined): void {
    this.form.stateId = stateId;
    this.form.cityId = undefined;
    this.cities = [];

    if (stateId) {
      this.loadCities(stateId);
    }
  }

  onCityChange(cityId: number | undefined): void {
    this.form.cityId = cityId;

    const city = this.cities.find(item => item.cityId === cityId);

    if (city) {
      this.form.stateId = city.stateId;
    }
  }

  private mapClientToForm(client: Client): CreateClient {
    return {
      fileNo: client.fileNo ?? '',
      name: client.name ?? '',
      clientType: client.clientType ?? 'Company',
      pan: client.pan ?? '',
      gstin: client.gstin ?? '',
      tan: client.tan ?? '',
      cin: client.cin ?? '',
      email: client.email ?? '',
      phone: client.phone ?? '',
      address: client.address ?? '',
      stateId: client.stateId,
      cityId: client.cityId,
      groupId: client.groupId,
      assignedTo: client.assignedTo,
      serviceName: client.serviceName ?? '',
      returnFrequency: client.returnFrequency ?? 'Monthly',
      status: client.status ?? 'Active'
    };
  }

  private emptyForm(): CreateClient {
    return {
      fileNo: '',
      name: '',
      clientType: 'Company',
      pan: '',
      gstin: '',
      tan: '',
      cin: '',
      email: '',
      phone: '',
      address: '',
      stateId: undefined,
      cityId: undefined,
      groupId: undefined,
      assignedTo: undefined,
      serviceName: '',
      returnFrequency: 'Monthly',
      status: 'Active'
    };
  }

  submit(): void {
    if (this.readOnly || this.saving) {
      return;
    }

    if (
      !this.form.fileNo.trim() ||
      !this.form.name.trim() ||
      !this.form.stateId ||
      !this.form.cityId ||
      !this.form.assignedTo
    ) {
      return;
    }

    this.save.emit({ ...this.form });
  }

  closeDialog(): void {
    if (!this.saving) {
      this.close.emit();
    }
  }

  private addLookupError(message: string): void {
    if (!this.lookupErrors.includes(message)) {
      this.lookupErrors = [...this.lookupErrors, message];
    }
  }
}
