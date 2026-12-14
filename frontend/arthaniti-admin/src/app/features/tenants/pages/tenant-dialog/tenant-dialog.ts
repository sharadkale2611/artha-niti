
import { Component, EventEmitter, Input, Output, OnChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

export interface Tenant {
  tenantId: number;
  code: string;
  name: string;
  slug: string;
  email: string;
  phoneNumber: string;
  logo: string;
  status: number;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: Date;
}

@Component({
  selector: 'app-tenant-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tenant-dialog.html',
  styleUrl: './tenant-dialog.css'
})
export class TenantDialogComponent implements OnChanges {

  @Input() isOpen = false;
  @Input() tenant: Tenant | null = null;

  @Output() close = new EventEmitter<void>();
  @Output() save = new EventEmitter<Tenant>();

  formData: Tenant = this.getEmptyTenant();

  ngOnChanges(): void {
    if (this.isOpen) {
      this.formData = this.tenant
        ? { ...this.tenant }
        : this.getEmptyTenant();
    }
  }

  getEmptyTenant(): Tenant {
    return {
      tenantId: 0,
      code: '',
      name: '',
      slug: '',
      email: '',
      phoneNumber: '',
      logo: '',
      status: 1,
      isActive: true,
      isDeleted: false,
      createdAt: new Date()
    };
  }

  onNameChange(): void {
    if (!this.tenant) {
      this.formData.slug = this.formData.name
        .toLowerCase()
        .trim()
        .replace(/[^a-z0-9]+/g, '-')
        .replace(/^-|-$/g, '');
    }
  }

  onSubmit(): void {
    if (!this.formData.name.trim() ||
        !this.formData.code.trim() ||
        !this.formData.slug.trim()) {
      return;
    }

    this.save.emit({ ...this.formData });
  }

  closeDialog(): void {
    this.close.emit();
  }
}
