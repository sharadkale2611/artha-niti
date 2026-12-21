
import {
  Component,
  EventEmitter,
  Input,
  OnInit,
  Output
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  forkJoin,
  of,
  timeout,
  catchError,
  map,
  finalize
} from 'rxjs';

import { ClientGSTLocationService } from '../../../../core/services/clientgst-location.service';
import { ClientGSTRegistrationService } from '../../../../core/services/client-gst-registration.service';
import { ClientService } from '../../../../core/services/client.service';
import { StateService } from '../../../../core/services/state.service';
import { CityService } from '../../../../core/services/city.service';

import { ClientGSTRegistration } from '../../../../core/models/client-gst-registration.model';

import {
  ClientGSTLocation,
  ClientGSTLocationCreate,
  ClientGSTLocationUpdate
} from '../../../../core/models/clientgst-location.model';

import { Client } from '../../../../core/models/client.model';
import { StateResponseDto } from '../../../../core/models/state.model';
import { CityResponseDto } from '../../../../core/models/city.model';

@Component({
  selector: 'app-client-gst-location-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './clientgst-location-dialog.html',
  styleUrls: ['./clientgst-location-dialog.css']
})
export class ClientGSTLocationDialogComponent implements OnInit {

  @Input() location: ClientGSTLocation | null = null;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  // DROPDOWN DATA
  clients: Client[] = [];
  states: StateResponseDto[] = [];
  cities: CityResponseDto[] = [];
  filteredCities: CityResponseDto[] = [];

  // GST REGISTRATION DATA
  gstRegistrations: ClientGSTRegistration[] = [];

  // LOADING PROPERTIES
  isEditMode = false;
  isSaving = false;
  isLoading = true;
  isLoadingCities = false;
  isLoadingGSTRegistrations = false;

  errorMessage = '';

  // FORM
  form: ClientGSTLocationCreate = this.getEmptyForm();

  constructor(
    private gstLocationService: ClientGSTLocationService,
    private gstRegistrationService: ClientGSTRegistrationService,
    private clientService: ClientService,
    private stateService: StateService,
    private cityService: CityService
  ) {}

  ngOnInit(): void {

    this.isEditMode = !!this.location;

    if (this.location) {

      this.form = {
        clientId: this.location.clientId,
        gstRegistrationId: this.location.gstRegistrationId ?? null,

        locationName: this.location.locationName,
        locationCode: this.location.locationCode ?? '',

        addressLine1: this.location.addressLine1,
        addressLine2: this.location.addressLine2 ?? '',

        cityId: this.location.cityId,
        stateId: this.location.stateId,

        pincode: this.location.pincode,

        isPrimary: this.location.isPrimary,
        isActive: this.location.isActive
      };
    }

    this.loadDropdownData();
  }

  // EMPTY FORM
  private getEmptyForm(): ClientGSTLocationCreate {

    return {
      clientId: 0,
      gstRegistrationId: null,

      locationName: '',
      locationCode: '',

      addressLine1: '',
      addressLine2: '',

      cityId: 0,
      stateId: 0,

      pincode: '',

      isPrimary: false,
      isActive: true
    };
  }

  // EXTRACT ARRAY FROM API RESPONSE
  private extractArray<T>(response: any): T[] {

    if (Array.isArray(response)) {
      return response;
    }

    if (!response || typeof response !== 'object') {
      return [];
    }

    const possibleKeys = [
      'data',
      'Data',
      'result',
      'Result',
      'items',
      'Items',
      'value',
      'Value',
      '$values',
      'clients',
      'states',
      'cities',
      'registrations',
      'gstRegistrations'
    ];

    for (const key of possibleKeys) {

      if (response[key] !== undefined && response[key] !== null) {

        const result = this.extractArray<T>(response[key]);

        if (result.length > 0 || Array.isArray(response[key])) {
          return result;
        }
      }
    }

    return [];
  }

  // LOAD CLIENTS AND STATES
  private loadDropdownData(): void {

    this.isLoading = true;
    this.errorMessage = '';

    forkJoin({

      clients: this.clientService.getAll().pipe(
        timeout(15000),

        map((response: any) => {
          console.log('CLIENT API RESPONSE:', response);
          return this.extractArray<Client>(response);
        }),

        catchError(error => {
          console.error('CLIENT API ERROR:', error);
          this.errorMessage += 'Unable to load clients. ';
          return of([] as Client[]);
        })
      ),

      states: this.stateService.getActive().pipe(
        timeout(15000),

        map((response: any) => {
          console.log('STATE API RESPONSE:', response);
          return this.extractArray<StateResponseDto>(response);
        }),

        catchError(error => {
          console.error('STATE API ERROR:', error);
          this.errorMessage += 'Unable to load states. ';
          return of([] as StateResponseDto[]);
        })
      )

    })
    .pipe(
      finalize(() => {
        this.isLoading = false;
        console.log('Dropdown loading completed.');
      })
    )
    .subscribe({

      next: (result) => {

        this.clients = result.clients || [];
        this.states = result.states || [];

        console.log('CLIENTS LOADED:', this.clients);
        console.log('STATES LOADED:', this.states);

        // EDIT MODE: LOAD EXISTING CLIENT REGISTRATIONS
        if (this.isEditMode && this.form.clientId) {
          this.loadGSTRegistrations(
            this.form.clientId,
            true
          );
        }

        // EDIT MODE: LOAD EXISTING CITIES
        if (this.isEditMode && this.form.stateId) {
          this.loadCities(this.form.stateId);
        }
      },

      error: (error) => {
        console.error('Dropdown loading error:', error);
        this.errorMessage =
          'Unable to load dropdown data. Please try again.';
      }
    });
  }

  // CLIENT CHANGE
  onClientChange(clientId: number): void {

    const selectedClientId = Number(clientId);

    this.form.clientId = selectedClientId;

    // RESET PREVIOUS REGISTRATION
    this.form.gstRegistrationId = null;
    this.gstRegistrations = [];

    this.errorMessage = '';

    if (!selectedClientId) {
      return;
    }

    console.log('SELECTED CLIENT ID:', selectedClientId);

    this.loadGSTRegistrations(selectedClientId);
  }

  // LOAD GST REGISTRATIONS BY CLIENT ID
  private loadGSTRegistrations(
    clientId: number,
    preserveSelection: boolean = false
  ): void {

    if (!clientId) {
      this.gstRegistrations = [];
      this.form.gstRegistrationId = null;
      return;
    }

    const selectedRegistrationId =
      preserveSelection ? this.form.gstRegistrationId : null;

    this.isLoadingGSTRegistrations = true;
    this.gstRegistrations = [];

    console.log('CALLING GST REGISTRATION API FOR CLIENT:', clientId);

    this.gstRegistrationService
      .getByClientId(clientId)
      .pipe(
        timeout(15000),

        map((response: any) => {

          console.log('RAW GST REGISTRATION RESPONSE:', response);

          return this.extractArray<ClientGSTRegistration>(response);
        }),

        catchError(error => {

          console.error('GST REGISTRATION API ERROR:', error);
          console.error('GST REGISTRATION ERROR BODY:', error?.error);
          console.error('GST REGISTRATION STATUS:', error?.status);

          this.errorMessage =
            'Unable to load GST registrations. Please check the API.';

          return of([] as ClientGSTRegistration[]);
        }),

        finalize(() => {
          this.isLoadingGSTRegistrations = false;
        })
      )
      .subscribe(data => {

        console.log('ALL REGISTRATIONS FROM API:', data);

        // The API is already filtered by clientId.
        // Do not filter by clientId again, because the response
        // may not contain that property in some DTO projections.
        this.gstRegistrations = data.filter(registration =>
          registration.isDeleted !== true &&
          registration.isActive !== false
        );

        console.log(
          'FINAL GST REGISTRATION DROPDOWN DATA:',
          this.gstRegistrations
        );

        // RESTORE EXISTING SELECTION IN EDIT MODE
        if (preserveSelection && selectedRegistrationId != null) {

          const exists = this.gstRegistrations.some(
            registration =>
              Number(registration.gstRegistrationId) ===
              Number(selectedRegistrationId)
          );

          this.form.gstRegistrationId =
            exists ? selectedRegistrationId : null;
        }

        if (this.gstRegistrations.length === 0) {
          console.warn(
            'No GST registrations returned for client:',
            clientId
          );
        }
      });
  }

  // STATE CHANGE
  onStateChange(stateId: number): void {

    this.form.stateId = Number(stateId);
    this.form.cityId = 0;

    this.cities = [];
    this.filteredCities = [];

    if (!this.form.stateId) {
      return;
    }

    this.loadCities(this.form.stateId);
  }

  // LOAD CITIES
  private loadCities(stateId: number): void {

    if (!stateId) {
      this.filteredCities = [];
      return;
    }

    this.isLoadingCities = true;

    this.cityService.getByStateId(stateId)
      .pipe(
        timeout(15000),

        map((response: any) => {
          console.log('CITY API RESPONSE:', response);
          return this.extractArray<CityResponseDto>(response);
        }),

        finalize(() => {
          this.isLoadingCities = false;
        })
      )
      .subscribe({

        next: (data) => {

          this.cities = data;

          this.filteredCities = this.cities.filter(
            city =>
              Number(city.stateId) === Number(stateId)
          );

          console.log('CITIES LOADED:', this.filteredCities);
        },

        error: (error) => {

          console.error('CITY API ERROR:', error);

          this.cities = [];
          this.filteredCities = [];

          this.errorMessage = 'Unable to load cities.';
        }
      });
  }

  // CLOSE DIALOG
  closeDialog(): void {

    if (!this.isSaving) {
      this.closed.emit();
    }
  }

  // SAVE LOCATION
  saveLocation(): void {

    this.errorMessage = '';

    if (!this.form.clientId) {
      this.errorMessage = 'Please select a client.';
      return;
    }

    if (!this.form.locationName?.trim()) {
      this.errorMessage = 'Please enter location name.';
      return;
    }

    if (!this.form.addressLine1?.trim()) {
      this.errorMessage = 'Please enter address line 1.';
      return;
    }

    if (!this.form.stateId) {
      this.errorMessage = 'Please select a state.';
      return;
    }

    if (!this.form.cityId) {
      this.errorMessage = 'Please select a city.';
      return;
    }

    if (!/^[0-9]{6}$/.test(this.form.pincode)) {
      this.errorMessage = 'Please enter a valid 6-digit pincode.';
      return;
    }

    if (this.isLoadingGSTRegistrations) {
      this.errorMessage =
        'Please wait until GST registrations are loaded.';
      return;
    }

    const payload: ClientGSTLocationCreate = {

      ...this.form,

      clientId: Number(this.form.clientId),

      gstRegistrationId:
        this.form.gstRegistrationId != null
          ? Number(this.form.gstRegistrationId)
          : null,

      locationName: this.form.locationName.trim(),

      locationCode:
        this.form.locationCode?.trim() || null,

      addressLine1:
        this.form.addressLine1.trim(),

      addressLine2:
        this.form.addressLine2?.trim() || null
    };

    console.log('GST LOCATION SAVE PAYLOAD:', payload);

    this.isSaving = true;

    const request =
      this.isEditMode && this.location
        ? this.gstLocationService.update(
            this.location.gstLocationId,
            payload as ClientGSTLocationUpdate
          )
        : this.gstLocationService.create(payload);

    request
      .pipe(
        finalize(() => {
          this.isSaving = false;
        })
      )
      .subscribe({

        next: (response: any) => {

          if (response?.success === false) {
            this.errorMessage =
              response.message || 'Unable to save GST location.';
            return;
          }

          this.saved.emit();
          this.closed.emit();
        },

        error: (error) => {

          console.error('SAVE GST LOCATION ERROR:', error);

          this.errorMessage =
            error?.error?.message ||
            'Unable to save GST location. Please try again.';
        }
      });
  }
}
