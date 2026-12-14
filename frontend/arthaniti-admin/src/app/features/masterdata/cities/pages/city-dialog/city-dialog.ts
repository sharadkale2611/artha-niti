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

import { CityService } from '../../../../../core/services/city.service';
import { StateService } from '../../../../../core/services/state.service';

import type {
  CityCreateDto,
  CityUpdateDto,
  CityResponseDto
} from '../../../../../core/models/city.model';

import type {
  StateResponseDto
} from '../../../../../core/models/state.model';

interface CityDialogData {
  mode: 'add' | 'select' | 'edit';
  record?: CityResponseDto;
  records?: CityResponseDto[];
}

@Component({
  selector: 'app-city-dialog',
  standalone: true,
  imports: [
    FormsModule,
    MatDialogModule
  ],
  templateUrl: './city-dialog.html',
  styleUrls: ['./city-dialog.css']
})
export class CityDialog implements OnInit {

  private readonly cityService = inject(CityService);
  private readonly stateService = inject(StateService);

  private readonly dialogRef =
    inject(MatDialogRef<CityDialog>);

  private readonly data =
    inject<CityDialogData>(MAT_DIALOG_DATA);

  readonly mode = signal(this.data.mode);

  readonly records = signal<CityResponseDto[]>(
    this.data.records ?? []
  );

  readonly states = signal<StateResponseDto[]>([]);

  readonly selectedId = signal<number | null>(
    this.data.record?.cityId ?? null
  );

  readonly cityName = signal(
    this.data.record?.cityName ?? ''
  );

  readonly stateId = signal<number | null>(
    this.data.record?.stateId ?? null
  );

  readonly isActive = signal(
    this.data.record?.isActive ?? true
  );

  readonly search = signal('');
  readonly saving = signal(false);
  readonly loadingStates = signal(false);
  readonly statesError = signal('');
  readonly error = signal('');

  // DIALOG TITLE
  readonly title = computed(() => {

    switch (this.mode()) {

      case 'add':
        return 'Add City';

      case 'select':
        return 'Edit Cities';

      case 'edit':
        return 'Edit City';
    }
  });

  // SEARCH CITIES
  readonly filtered = computed(() => {

    const q = this.search().trim().toLowerCase();

    return this.records().filter(record =>
      `${record.cityName} ${record.stateName} ${record.cityId}`
        .toLowerCase()
        .includes(q)
    );
  });

  // CITY NAME VALIDATION
  readonly cityNameError = computed(() => {

    const value = this.cityName().trim();

    if (!value) {
      return 'City name is required';
    }

    if (value.length > 150) {
      return 'City name cannot exceed 150 characters';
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

  // FORM VALIDATION
  readonly isValid = computed(() =>
    !this.cityNameError() &&
    !this.stateError() &&
    !this.loadingStates() &&
    !this.statesError()
  );

  ngOnInit(): void {

    if (this.mode() !== 'select') {
      this.loadStates();
    }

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

  // SELECT CITY FOR EDIT
  selectRecord(record: CityResponseDto): void {

    this.selectedId.set(record.cityId);

    this.cityName.set(record.cityName);
    this.stateId.set(record.stateId);
    this.isActive.set(record.isActive);

    this.error.set('');
    this.mode.set('edit');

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

  // CREATE OR UPDATE CITY
  save(): void {

    if (
      !this.isValid() ||
      this.saving() ||
      this.mode() === 'select'
    ) {
      return;
    }

    const stateId = this.stateId();

    if (stateId === null || stateId <= 0) {

      this.error.set('Please select a state.');
      return;

    }

    this.error.set('');

    const dto: CityCreateDto | CityUpdateDto = {

      cityName: this.cityName().trim(),

      stateId: stateId,

      isActive: this.isActive()

    };

    // CREATE CITY
    if (this.mode() === 'add') {

      this.saving.set(true);

      this.cityService.create(dto)
        .pipe(
          finalize(() => this.saving.set(false))
        )
        .subscribe({

          next: cityId => {

            if (cityId > 0) {
              this.dialogRef.close(true);
            } else {
              this.error.set('Unable to create city.');
            }

          },

          error: e => {

            this.error.set(
              e.error?.message ||
              e.message ||
              'Unable to create city.'
            );

          }

        });

      return;
    }

    // UPDATE CITY
    const cityId = this.selectedId();

    if (cityId === null) {

      this.error.set('Invalid CityId.');
      return;

    }

    this.saving.set(true);

    this.cityService.update(cityId, dto)
      .pipe(
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: success => {

          if (success) {
            this.dialogRef.close(true);
          } else {
            this.error.set('Unable to update city.');
          }

        },

        error: e => {

          this.error.set(
            e.error?.message ||
            e.message ||
            'Unable to update city.'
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