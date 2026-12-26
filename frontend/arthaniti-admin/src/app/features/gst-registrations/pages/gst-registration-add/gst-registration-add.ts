import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';

import { GSTRegistrationService } from '../../../../core/services/gst-registrations.service';
import { ClientService } from '../../../../core/services/client.service';
import { StateService } from '../../../../core/services/state.service';
import type { GSTRegistrationCreateDto } from '../../../../core/models/gst-registration.model';
import type { Client } from '../../../../core/models/client.model';
import type { StateResponseDto } from '../../../../core/models/state.model';

@Component({
  selector: 'app-gst-registration-add',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './gst-registration-add.html',
  styleUrls: ['./gst-registration-add.css']
})
export class GSTRegistrationAdd implements OnInit {
  private readonly router = inject(Router);
  private readonly gstService = inject(GSTRegistrationService);
  private readonly clientService = inject(ClientService);
  private readonly stateService = inject(StateService);

  readonly clients = signal<Client[]>([]);
  readonly states = signal<StateResponseDto[]>([]);
  readonly clientId = signal<number | null>(null);
  readonly gstin = signal('');
  readonly legalName = signal('');
  readonly tradeName = signal('');
  readonly registrationType = signal('Regular');
  readonly registrationDate = signal('');
  readonly stateId = signal<number | null>(null);
  readonly isComposition = signal(false);
  readonly filingFrequency = signal('Monthly (CSTR-1 & GSTR-3B)');
  readonly isPrimary = signal(true);
  readonly isActive = signal(true);
  readonly authorizedSignatoryName = signal('');
  readonly authorizedSignatoryPAN = signal('');
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly error = signal('');

  private clientsLoaded = false;
  private statesLoaded = false;

  ngOnInit(): void {
    this.loadClients();
    this.loadStates();
  }

  private loadClients(): void {
    this.clientService.getAll().subscribe({
      next: response => {
        const rows = response.success ? response.data ?? [] : [];
        this.clients.set(rows);
        if (!this.clientId() && rows.length) {
          this.clientId.set(rows[0].id);
        }
        this.clientsLoaded = true;
        this.finishLoading();
      },
      error: () => {
        this.error.set('Unable to load clients.');
        this.clientsLoaded = true;
        this.finishLoading();
      }
    });
  }

  private loadStates(): void {
    this.stateService.getActive().subscribe({
      next: rows => {
        this.states.set(rows.filter(state => state.isActive && !state.isDeleted));
        if (!this.stateId() && rows.length) {
          this.stateId.set(rows[0].stateId);
        }
        this.statesLoaded = true;
        this.finishLoading();
      },
      error: () => {
        this.error.set('Unable to load states.');
        this.statesLoaded = true;
        this.finishLoading();
      }
    });
  }

  private finishLoading(): void {
    if (this.clientsLoaded && this.statesLoaded) {
      this.loading.set(false);
    }
  }

  normalizeGstin(): void {
    this.gstin.set(this.gstin().toUpperCase());
  }

  normalizePan(): void {
    this.authorizedSignatoryPAN.set(this.authorizedSignatoryPAN().toUpperCase());
  }

  back(): void {
    void this.router.navigate(['/gst-registration']);
  }

  cancel(): void {
    this.back();
  }

  save(): void {
    const clientId = this.clientId();
    const stateId = this.stateId();
    const gstin = this.gstin().trim().toUpperCase();
    const pan = this.authorizedSignatoryPAN().trim().toUpperCase();

    if (!clientId || !stateId) {
      this.error.set('Please select a valid client and state.');
      return;
    }

    if (!/^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][0-9A-Z]Z[0-9A-Z]$/.test(gstin)) {
      this.error.set('Enter a valid 15-character GSTIN.');
      return;
    }

    if (!this.legalName().trim()) {
      this.error.set('Legal name is required.');
      return;
    }

    if (!this.tradeName().trim()) {
      this.error.set('Trade name is required.');
      return;
    }

    if (pan && !/^[A-Z]{5}[0-9]{4}[A-Z]$/.test(pan)) {
      this.error.set('Enter a valid 10-character PAN.');
      return;
    }

    this.error.set('');
    this.saving.set(true);

    const dto: GSTRegistrationCreateDto & {
      authorizedSignatoryName?: string;
      authorizedSignatoryPAN?: string;
    } = {
      clientId,
      gstin,
      legalName: this.legalName().trim(),
      tradeName: this.tradeName().trim(),
      registrationType: this.registrationType(),
      registrationDate: this.registrationDate() || null,
      stateId,
      isComposition: this.isComposition(),
      isReverseChargeApplicable: false,
      filingFrequency: this.filingFrequency(),
      isPrimary: this.isPrimary(),
      isActive: this.isActive(),
      status: this.isActive() ? 'Active' : 'Inactive',
      authorizedSignatoryName: this.authorizedSignatoryName().trim() || undefined,
      authorizedSignatoryPAN: pan || undefined
    };

    this.gstService.create(dto)
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: response => {
          if (response.success) {
            this.back();
          } else {
            this.error.set(response.message || 'Unable to create GST registration.');
          }
        },
        error: error => {
          this.error.set(error.error?.message || error.message || 'Unable to create GST registration.');
        }
      });
  }
}
