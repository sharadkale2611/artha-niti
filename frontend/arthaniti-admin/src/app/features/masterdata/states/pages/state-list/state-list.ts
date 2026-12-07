import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import {
  MatDialog,
  MatDialogModule
} from '@angular/material/dialog';

import { finalize } from 'rxjs';

import { StateService } from '../../../../../core/services/state.service';

import type {
  StateResponseDto
} from '../../../../../core/models/state.model';

import { StateDialog } from '../state-dialog/state-dialog';

@Component({
  selector: 'app-state-list',
  standalone: true,
  imports: [
    FormsModule,
    MatDialogModule
  ],
  templateUrl: './state-list.html',
  styleUrls: ['./state-list.css']
})
export class StateList implements OnInit {

  private readonly service = inject(StateService);
  private readonly dialog = inject(MatDialog);

  readonly records = signal<StateResponseDto[]>([]);

  readonly loading = signal(false);
  readonly deleting = signal(false);
  readonly error = signal('');
  readonly search = signal('');
  readonly showList = signal(false);

  // SEARCH STATES
  readonly filtered = computed(() => {

    const q = this.search().trim().toLowerCase();

    return this.records().filter(r =>
      `${r.stateName} ${r.stateId} ${r.code}`
        .toLowerCase()
        .includes(q)
    );
  });

  ngOnInit(): void {
    this.load();
  }

  // GET ALL STATES
  load(): void {

    this.loading.set(true);
    this.error.set('');

    this.service.getAll()
      .pipe(
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: rows => {
          this.records.set(rows);
        },

        error: e => {
          this.error.set(
            e.error?.message ||
            e.message ||
            'Unable to load records.'
          );
        }
      });
  }

  // OPEN ADD / EDIT / SELECT DIALOG
  open(
    mode: 'add' | 'select' | 'edit',
    record?: StateResponseDto
  ): void {

    this.dialog.open(StateDialog, {

      width: '675px',
      maxWidth: '95vw',
      maxHeight: '90vh',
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

  // DELETE STATE
  remove(record: StateResponseDto): void {

    if (
      this.deleting() ||
      !window.confirm(`Delete ${record.stateName}?`)
    ) {
      return;
    }

    this.deleting.set(true);
    this.error.set('');

    this.service.delete(record.stateId)
      .pipe(
        finalize(() => this.deleting.set(false))
      )
      .subscribe({

        next: ok => {

          if (ok) {
            this.load();
          } else {
            this.error.set('Delete failed.');
          }

        },

        error: e => {

          this.error.set(
            e.error?.message ||
            e.message ||
            'Delete failed.'
          );

        }

      });
  }
}