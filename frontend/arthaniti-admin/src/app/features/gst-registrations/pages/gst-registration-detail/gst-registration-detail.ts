import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { GSTRegistrationService } from '../../../../core/services/gst-registrations.service';
import { StateService } from '../../../../core/services/state.service';
import type { GSTRegistrationResponseDto } from '../../../../core/models/gst-registration.model';
import { GSTRegistrationDialog } from '../gst-registrations-dialog/gst-registrations-dialog';

@Component({
  selector: 'app-gst-registration-detail',
  standalone: true,
  imports: [CommonModule, MatDialogModule],
  templateUrl: './gst-registration-detail.html',
  styleUrls: ['./gst-registration-detail.css']
})
export class GSTRegistrationDetail implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly service = inject(GSTRegistrationService);
  private readonly stateService = inject(StateService);
  private readonly dialog = inject(MatDialog);

  readonly record = signal<GSTRegistrationResponseDto | null>(null);
  readonly loading = signal(true);
  readonly error = signal('');
  readonly statesById = signal<Record<number, string>>({});

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('registrationId'));
    if (!id) {
      this.error.set('Invalid GST registration.');
      this.loading.set(false);
      return;
    }
    this.loadStates(id);
  }

  private loadStates(registrationId: number): void {
    this.stateService.getActive().subscribe({
      next: states => {
        this.statesById.set(
          Object.fromEntries(states.map(state => [state.stateId, state.stateName]))
        );
        this.load(registrationId);
      },
      error: () => this.load(registrationId)
    });
  }

  private load(id: number): void {
    this.loading.set(true);
    this.service.getById(id).subscribe({
      next: response => {
        if (response.success) {
          const record = response.data;
          if (record) {
            this.record.set({
              ...record,
              stateName: record.stateName || this.statesById()[record.stateId]
            });
          } else {
            this.record.set(null);
          }
        }
        else this.error.set(response.message || 'Unable to load GST registration.');
        this.loading.set(false);
      },
      error: error => {
        this.error.set(error.error?.message || error.message || 'Unable to load GST registration.');
        this.loading.set(false);
      }
    });
  }

  edit(): void {
    const record = this.record();
    if (!record) return;

    this.dialog.open(GSTRegistrationDialog, {
      width: '720px',
      maxWidth: '95vw',
      maxHeight: '92vh',
      disableClose: true,
      data: {
        mode: 'edit',
        record,
        records: [record]
      }
    }).afterClosed().subscribe(saved => {
      if (saved) {
        this.load(record.gstRegistrationId);
      }
    });
  }

  back(): void {
    this.router.navigate(['/gst-registration']);
  }

  downloadCertificate(): void {
    const item = this.record();
    if (!item) return;

    const escapeHtml = (value: unknown): string =>
      String(value ?? '—')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#039;');

    const html = `<!doctype html>
<html><head><meta charset="utf-8"><title>GST Registration Certificate</title>
<style>body{font-family:Arial,sans-serif;color:#20293a;margin:40px}.certificate{max-width:800px;margin:auto;border:2px solid #3478e5;padding:36px}.title{text-align:center;color:#3478e5}.grid{display:grid;grid-template-columns:1fr 1fr;gap:18px;margin-top:30px}.grid div{border-bottom:1px solid #dfe3e8;padding-bottom:8px}label{display:block;color:#69778b;font-size:12px}strong{display:block;margin-top:5px}</style></head>
<body><main class="certificate"><h1 class="title">GST Registration Certificate</h1><div class="grid">
<div><label>GSTIN</label><strong>${escapeHtml(item.gstin)}</strong></div>
<div><label>Legal Name</label><strong>${escapeHtml(item.legalName)}</strong></div>
<div><label>Trade Name</label><strong>${escapeHtml(item.tradeName)}</strong></div>
<div><label>Registration Type</label><strong>${escapeHtml(item.registrationType)}</strong></div>
<div><label>State / Union Territory</label><strong>${escapeHtml(item.stateName || `State ID: ${item.stateId}`)}</strong></div>
<div><label>Registration Date</label><strong>${escapeHtml(item.registrationDate ? new Date(item.registrationDate).toLocaleDateString() : '—')}</strong></div>
</div></main></body></html>`;

    const url = URL.createObjectURL(new Blob([html], { type: 'text/html;charset=utf-8' }));
    const link = document.createElement('a');
    link.href = url;
    link.download = `GST-Certificate-${item.gstin}.html`;
    link.click();
    URL.revokeObjectURL(url);
  }
}
