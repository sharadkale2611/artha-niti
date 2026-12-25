import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';

import { GSTAttachmentService } from '../../../core/services/gst-attachment.service';
import { ClientService } from '../../../core/services/client.service';

import { GSTAttachmentResponseDto } from '../../../core/models/gst-attachment.model';
import { Client } from '../../../core/models/client.model';

import { GSTAttachmentsDialog } from '../gst-attachment-dialog/gst-attachment-dialog';

@Component({
  selector: 'app-gst-attachments-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    GSTAttachmentsDialog
  ],
  templateUrl: './gst-attachment-list.html',
  styleUrls: ['./gst-attachment-list.css']
})
export class GSTAttachmentsList implements OnInit {

  private readonly service = inject(GSTAttachmentService);
  private readonly clientService = inject(ClientService);

  readonly attachments = signal<GSTAttachmentResponseDto[]>([]);
  readonly clients = signal<Client[]>([]);

  readonly loading = signal(false);
  readonly deleting = signal(false);

  readonly error = signal('');
  readonly notice = signal('');

  readonly search = signal('');
  readonly statusFilter = signal('all');

  readonly dialogOpen = signal(false);

  readonly selectedAttachment =
    signal<GSTAttachmentResponseDto | null>(null);

  readonly totalAttachments = computed(
    () => this.attachments().length
  );

  readonly activeAttachments = computed(
    () => this.attachments().filter(x => x.isActive).length
  );

  readonly inactiveAttachments = computed(
    () => this.attachments().filter(x => !x.isActive).length
  );

  readonly filteredAttachments = computed(() => {

    const search = this.search().trim().toLowerCase();
    const status = this.statusFilter();

    return this.attachments().filter(item => {

      const matchesSearch =
        !search ||
        (item.fileName ?? '').toLowerCase().includes(search) ||
        (item.referenceType ?? '').toLowerCase().includes(search) ||
        (item.documentType ?? '').toLowerCase().includes(search) ||
        String(item.clientId ?? '').includes(search) ||
        this.getClientName(item.clientId).toLowerCase().includes(search) ||
        String(item.referenceId ?? '').includes(search);

      const matchesStatus =
        status === 'all' ||
        (status === 'active' && item.isActive) ||
        (status === 'inactive' && !item.isActive);

      return matchesSearch && matchesStatus;
    });
  });

  ngOnInit(): void {
    this.loadAttachments();
    this.loadClients();
  }

  loadClients(): void {

    this.clientService.getAll().subscribe({
      next: response => {
        this.clients.set(response?.data ?? []);
      },
      error: err => {
        console.error('Client loading error:', err);
      }
    });
  }

  getClientName(clientId: number): string {

    const client = this.clients().find(
      item => Number(item.id) === Number(clientId)
    );

    return client?.name ?? 'Unknown client';
  }

  // GET All GST Attachments
  loadAttachments(): void {

    this.loading.set(true);
    this.error.set('');

    this.service.getAll()
      .pipe(
        finalize(() => this.loading.set(false))
      )
      .subscribe({
        next: response => {

          console.log('GST Attachments API Response:', response);

          this.attachments.set(response);
        },

        error: err => {

          console.error('GST Attachments API Error:', err);

          this.error.set(
            err.error?.message ||
            err.message ||
            'Unable to load GST attachments.'
          );
        }
      });
  }

  // Open Create Dialog
  openCreate(): void {

    this.selectedAttachment.set(null);
    this.dialogOpen.set(true);
  }

  // Open Edit Dialog
  openEdit(attachment: GSTAttachmentResponseDto): void {

    this.selectedAttachment.set(attachment);
    this.dialogOpen.set(true);
  }

  // Close Dialog
  closeDialog(): void {

    this.dialogOpen.set(false);
    this.selectedAttachment.set(null);
  }

  // After Save
  onSaved(): void {

    const editing = this.selectedAttachment() !== null;

    this.closeDialog();

    this.notice.set(
      editing
        ? 'GST attachment updated successfully.'
        : 'GST attachment uploaded successfully.'
    );

    this.loadAttachments();
  }

  // Soft Delete
  deleteAttachment(attachment: GSTAttachmentResponseDto): void {

    if (this.deleting()) return;

    const confirmed = window.confirm(
      `Delete "${attachment.fileName}"?`
    );

    if (!confirmed) return;

    this.deleting.set(true);
    this.error.set('');
    this.notice.set('');

    this.service.delete(attachment.gstAttachmentId)
      .pipe(
        finalize(() => this.deleting.set(false))
      )
      .subscribe({

        next: () => {

          this.notice.set(
            'GST attachment deleted successfully.'
          );

          this.loadAttachments();
        },

        error: err => {

          this.error.set(
            err.error?.message ||
            'Unable to delete GST attachment.'
          );
        }
      });
  }

  // Download Attachment
  downloadAttachment(attachment: GSTAttachmentResponseDto): void {

    this.service.download(attachment.gstAttachmentId)
      .subscribe({

        next: blob => {

          const url = window.URL.createObjectURL(blob);

          const link = document.createElement('a');

          link.href = url;
          link.download = attachment.fileName;

          document.body.appendChild(link);
          link.click();
          link.remove();

          window.URL.revokeObjectURL(url);
        },

        error: err => {

          console.error('Download Error:', err);

          this.error.set(
            'Unable to download attachment.'
          );
        }
      });
  }

}