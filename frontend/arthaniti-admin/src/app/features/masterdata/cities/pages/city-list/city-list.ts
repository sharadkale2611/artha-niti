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

import { CityService } from '../../../../../core/services/city.service';

import type {
  CityResponseDto
} from '../../../../../core/models/city.model';

import { CityDialog } from '../city-dialog/city-dialog';

@Component({
  selector: 'app-city-list',
  standalone: true,
  imports: [
    FormsModule,
    MatDialogModule
  ],
  templateUrl: './city-list.html',
  styleUrls: ['./city-list.css']
})
export class CityList implements OnInit {

  private readonly service = inject(CityService);
  private readonly dialog = inject(MatDialog);

  readonly records = signal<CityResponseDto[]>([]);

  readonly loading = signal(false);
  readonly deleting = signal(false);
  readonly error = signal('');
  readonly search = signal('');
  readonly showList = signal(false);

  // SEARCH CITIES
  readonly filtered = computed(() => {

    const q = this.search().trim().toLowerCase();

    return this.records().filter(record =>
      `${record.cityName} ${record.stateName} ${record.cityId}`
        .toLowerCase()
        .includes(q)
    );
  });

  ngOnInit(): void {
    this.load();
  }

  // GET ALL CITIES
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
            'Unable to load cities.'
          );
        }

      });
  }

  // OPEN ADD / EDIT / SELECT DIALOG
  open(
    mode: 'add' | 'select' | 'edit',
    record?: CityResponseDto
  ): void {

    this.dialog.open(CityDialog, {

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

  // DELETE CITY
  remove(record: CityResponseDto): void {

    if (
      this.deleting() ||
      !window.confirm(`Delete ${record.cityName}?`)
    ) {
      return;
    }

    this.deleting.set(true);
    this.error.set('');

    this.service.delete(record.cityId)
      .pipe(
        finalize(() => this.deleting.set(false))
      )
      .subscribe({

        next: success => {

          if (success) {
            this.load();
          } else {
            this.error.set('Unable to delete city.');
          }

        },

        error: e => {

          this.error.set(
            e.error?.message ||
            e.message ||
            'Unable to delete city.'
          );

        }

      });
  }
}