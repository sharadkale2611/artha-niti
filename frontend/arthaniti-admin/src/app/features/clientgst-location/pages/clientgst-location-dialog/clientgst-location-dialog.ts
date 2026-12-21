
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
import { ClientService } from '../../../../core/services/client.service';
import { StateService } from '../../../../core/services/state.service';
import { CityService } from '../../../../core/services/city.service';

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

  // Dropdown data
  clients: Client[] = [];
  states: StateResponseDto[] = [];
  cities: CityResponseDto[] = [];
  filteredCities: CityResponseDto[] = [];

  // Loading properties
  isEditMode = false;
  isSaving = false;
  isLoading = true;
  isLoadingCities = false;

  errorMessage = '';

  // Form
  form: ClientGSTLocationCreate = this.getEmptyForm();

  constructor(
    private gstLocationService: ClientGSTLocationService,
    private clientService: ClientService,
    private stateService: StateService,
    private cityService: CityService
  ) {}

  ngOnInit(): void {

    this.isEditMode = !!this.location;

    if (this.location) {

      this.form = {
        clientId: this.location.clientId,
        gstRegistrationId:
          this.location.gstRegistrationId ?? null,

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

  // EXTRACT API ARRAY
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
      '$values',
      'clients',
      'states',
      'cities'
    ];

    for (const key of possibleKeys) {

      if (response[key] !== undefined) {

        const result = this.extractArray<T>(
          response[key]
        );

        if (
          result.length > 0 ||
          Array.isArray(response[key])
        ) {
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

      // CLIENT API
      // clients: this.clientService.getAll().pipe(

      //   timeout(15000),

      //   map((response: any) => {
      //     console.log('Client API response:', response);

      //     return this.extractArray<Client>(response);
      //   }),

      //   catchError(error => {

      //     console.error('Client API error:', error);

      //     this.errorMessage +=
      //       'Unable to load clients. ';

      //     return of([] as Client[]);
      //   })
      // ),
      clients: this.clientService.getAll().pipe(
  timeout(15000),
  map((response: any) => {
    console.log('RAW CLIENT RESPONSE:', response);

    let clientList: Client[] = [];

    if (Array.isArray(response)) {
      clientList = response;
    } else if (Array.isArray(response?.data)) {
      clientList = response.data;
    } else if (Array.isArray(response?.Data)) {
      clientList = response.Data;
    } else if (Array.isArray(response?.data?.items)) {
      clientList = response.data.items;
    } else if (Array.isArray(response?.data?.$values)) {
      clientList = response.data.$values;
    }

    console.log('FINAL CLIENT LIST:', clientList);

    return clientList;
  }),
  catchError(error => {
    console.error('CLIENT FETCH ERROR:', error);
    this.errorMessage += 'Unable to load clients. ';
    return of([] as Client[]);
  })
),

      // STATE API
      states: this.stateService.getActive().pipe(

        timeout(15000),

        map((response: any) => {
          console.log('State API response:', response);

          return this.extractArray<StateResponseDto>(response);
        }),

        catchError(error => {

          console.error('State API error:', error);

          this.errorMessage +=
            'Unable to load states. ';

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
    // .subscribe({

    //   next: (result) => {

    //     this.clients = result.clients;
    //     this.states = result.states;

    //     console.log('Clients loaded:', this.clients);
    //     console.log('States loaded:', this.states);

    //     // EDIT MODE: LOAD EXISTING STATE CITIES
    //     if (this.isEditMode && this.form.stateId) {

    //       this.loadCities(this.form.stateId);
    //     }
    //   },

    //   error: (error) => {

    //     console.error('Dropdown loading error:', error);

    //     this.errorMessage =
    //       'Unable to load dropdown data. Please try again.';
    //   }

    // });
    .subscribe({

  next: (result) => {

    console.log('FULL DROPDOWN RESULT:', result);

    this.clients = result.clients || [];
    this.states = result.states || [];

    console.log('Clients loaded:', this.clients);
    console.log('Total Clients:', this.clients.length);

    console.log('States loaded:', this.states);

    if (this.clients.length === 0) {
      console.warn('No clients received from Client API.');
    }

    // EDIT MODE: LOAD EXISTING STATE CITIES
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

          console.log('City API response:', response);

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

          console.log(
            'Cities loaded:',
            this.filteredCities
          );
        },

        error: (error) => {

          console.error('Cities API error:', error);

          this.cities = [];
          this.filteredCities = [];

          this.errorMessage =
            error?.name === 'TimeoutError'
              ? 'City API timeout. Please try again.'
              : 'Unable to load cities.';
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

    // CLIENT VALIDATION
    if (!this.form.clientId) {

      this.errorMessage = 'Please select a client.';

      return;
    }

    // LOCATION NAME VALIDATION
    if (!this.form.locationName?.trim()) {

      this.errorMessage = 'Please enter location name.';

      return;
    }

    // ADDRESS VALIDATION
    if (!this.form.addressLine1?.trim()) {

      this.errorMessage = 'Please enter address line 1.';

      return;
    }

    // STATE VALIDATION
    if (!this.form.stateId) {

      this.errorMessage = 'Please select a state.';

      return;
    }

    // CITY VALIDATION
    if (!this.form.cityId) {

      this.errorMessage = 'Please select a city.';

      return;
    }

    // PINCODE VALIDATION
    if (!/^[0-9]{6}$/.test(this.form.pincode)) {

      this.errorMessage =
        'Please enter a valid 6-digit pincode.';

      return;
    }

    // REQUEST PAYLOAD
    const payload: ClientGSTLocationCreate = {

      ...this.form,

      locationName: this.form.locationName.trim(),

      locationCode:
        this.form.locationCode?.trim() || null,

      addressLine1:
        this.form.addressLine1.trim(),

      addressLine2:
        this.form.addressLine2?.trim() || null,

      gstRegistrationId:
        this.isEditMode
          ? this.location?.gstRegistrationId ?? null
          : null
    };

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
              response.message ||
              'Unable to save GST location.';

            return;
          }

          this.saved.emit();
          this.closed.emit();
        },

        error: (error) => {

          console.error(
            'Save GST location error:',
            error
          );

          this.errorMessage =
            error?.error?.message ||
            'Unable to save GST location. Please try again.';
        }

      });
  }
}