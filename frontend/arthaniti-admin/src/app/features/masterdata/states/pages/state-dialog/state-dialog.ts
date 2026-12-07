import {
  Component,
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

import { StateService } from '../../../../../core/services/state.service';

import type {
  StateCreateDto,
  StateUpdateDto,
  StateResponseDto
} from '../../../../../core/models/state.model';

interface StateDialogData {
  mode: 'add' | 'select' | 'edit';
  record?: StateResponseDto;
  records?: StateResponseDto[];
}

@Component({
  selector: 'app-state-dialog',
  standalone: true,
  imports: [
    FormsModule,
    MatDialogModule
  ],
  templateUrl: './state-dialog.html',
  styleUrls: ['./state-dialog.css']
})
export class StateDialog {

  private readonly service = inject(StateService);

  private readonly dialogRef =
    inject(MatDialogRef<StateDialog>);

  private readonly data =
    inject<StateDialogData>(MAT_DIALOG_DATA);

  readonly mode = signal(this.data.mode);

  readonly records = signal<StateResponseDto[]>(
    this.data.records ?? []
  );

  readonly selectedId = signal<number | null>(
    this.data.record?.stateId ?? null
  );

  readonly search = signal('');
  readonly saving = signal(false);
  readonly error = signal('');

  readonly stateName = signal(
    this.data.record?.stateName ?? ''
  );

  readonly code = signal(
    this.data.record?.code ?? ''
  );

  readonly isActive = signal(
    this.data.record?.isActive ?? true
  );

  // DIALOG TITLE
  readonly title = computed(() => {

    switch (this.mode()) {

      case 'add':
        return 'Add State';

      case 'select':
        return 'Edit States';

      case 'edit':
        return 'Edit State';
    }
  });

  // SEARCH RECORDS
  readonly filtered = computed(() => {

    const q = this.search().trim().toLowerCase();

    return this.records().filter(record =>
      `${record.stateName} ${record.code} ${record.stateId}`
        .toLowerCase()
        .includes(q)
    );
  });

  // STATE NAME VALIDATION
  readonly stateNameError = computed(() => {

    const value = this.stateName().trim();

    if (!value) {
      return 'State name is required';
    }

    if (value.length > 150) {
      return 'State name cannot exceed 150 characters';
    }

    return '';
  });

  // CODE VALIDATION
  readonly codeError = computed(() => {

    const value = this.code().trim();

    if (!value) {
      return 'Code is required';
    }

    if (value.length > 50) {
      return 'Code cannot exceed 50 characters';
    }

    return '';
  });

  // FORM VALIDATION
  readonly isValid = computed(() =>
    !this.stateNameError() &&
    !this.codeError()
  );

  // SELECT RECORD FOR EDIT
  selectRecord(record: StateResponseDto): void {

    this.selectedId.set(record.stateId);

    this.stateName.set(record.stateName);
    this.code.set(record.code);
    this.isActive.set(record.isActive);

    this.error.set('');
    this.mode.set('edit');
  }

  // RETURN TO RECORD SELECTION
  back(): void {

    if (this.saving()) {
      return;
    }

    this.error.set('');
    this.mode.set('select');
  }

  // CREATE OR UPDATE STATE
  save(): void {

    if (
      !this.isValid() ||
      this.saving() ||
      this.mode() === 'select'
    ) {
      return;
    }

    this.error.set('');

    const dto: StateCreateDto | StateUpdateDto = {

      stateName: this.stateName().trim(),

      code: this.code().trim().toUpperCase(),

      isActive: this.isActive()
    };

    if (this.mode() === 'add') {

      this.saving.set(true);

      this.service.create(dto)
        .pipe(
          finalize(() => this.saving.set(false))
        )
        .subscribe({

          next: stateId => {

            if (stateId > 0) {
              this.dialogRef.close(true);
            } else {
              this.error.set('Unable to create state.');
            }

          },

          error: e => {

            this.error.set(
              e.error?.message ||
              e.message ||
              'Unable to create state.'
            );

          }
        });

      return;
    }

    // UPDATE STATE
    const stateId = this.selectedId();

    if (stateId === null) {

      this.error.set('Invalid StateId.');
      return;

    }

    this.saving.set(true);

    this.service.update(stateId, dto)
      .pipe(
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: success => {

          if (success) {
            this.dialogRef.close(true);
          } else {
            this.error.set('Unable to update state.');
          }

        },

        error: e => {

          this.error.set(
            e.error?.message ||
            e.message ||
            'Unable to update state.'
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