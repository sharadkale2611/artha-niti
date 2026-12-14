
import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

export interface TenantUser {
  tenantUserId: number;
  tenantId: number;
  userId: string;
  isPrimary: boolean;
  status: number;
  joinedAt: string;
  isActive: boolean;
}

export interface TenantOption {
  tenantId: number;
  name: string;
}

@Component({
  selector: 'app-tenant-user-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tenant-user-dialog.html',
  styleUrl: './tenant-user-dialog.css'
})
export class TenantUserDialogComponent implements OnInit {

  @Input() visible = false;
  @Input() editMode = false;
  @Input() tenantUser: TenantUser | null = null;
  @Input() tenants: TenantOption[] = [];

  @Output() save = new EventEmitter<TenantUser>();
  @Output() close = new EventEmitter<void>();

  formData: TenantUser = this.getEmptyForm();

  ngOnInit(): void {
    this.loadForm();
  }

  ngOnChanges(): void {
    this.loadForm();
  }

  getEmptyForm(): TenantUser {
    return {
      tenantUserId: 0,
      tenantId: 0,
      userId: '',
      isPrimary: false,
      status: 1,
      joinedAt: new Date().toISOString().substring(0, 10),
      isActive: true
    };
  }

  loadForm(): void {
    this.formData = this.tenantUser
      ? { ...this.tenantUser }
      : this.getEmptyForm();
  }

  onSubmit(): void {
    if (!this.formData.tenantId || !this.formData.userId.trim()) {
      return;
    }

    this.save.emit({ ...this.formData });
  }

  onClose(): void {
    this.close.emit();
  }
}
