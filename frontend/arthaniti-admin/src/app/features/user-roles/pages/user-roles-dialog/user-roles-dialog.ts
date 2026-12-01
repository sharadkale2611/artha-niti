
import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnChanges,
  SimpleChanges
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  UserRole,
  UserStatus,
  TenantUser,
  DialogMode,
  UserDialogData,
  TenantOption
} from '../../../../core/models/user-role.model';

@Component({
  selector: 'app-user-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-roles-dialog.html',
  styleUrls: ['./user-roles-dialog.css']
})
export class UserDialogComponent implements OnChanges {

  @Input() mode: DialogMode = 'create';
  @Input() user: TenantUser | null = null;
  @Input() tenants: TenantOption[] = [];
  @Input() roles: UserRole[] = [];

  // Used to disable the Save button while the API request is running
  @Input() isSaving = false;

  @Output() save = new EventEmitter<UserDialogData>();
  @Output() close = new EventEmitter<void>();

  form: UserDialogData = this.emptyForm();

  private emptyForm(): UserDialogData {
    return {
      fullName: '',
      email: '',
      role: 'Staff',
      status: 'active',
      tenantId: null,
      membershipRole: 'Read-only User'
    };
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['mode'] || changes['user']) {
      this.loadForm();
    }
  }

  private loadForm(): void {
    this.form = this.emptyForm();

    if (!this.user) {
      return;
    }

    if (this.mode === 'edit') {
      this.form.fullName = this.user.fullName;
      this.form.email = this.user.email;
      this.form.role = this.user.role;
      this.form.status = this.user.status;
    }
  }

  saveUser(): void {
    if (this.isSaving) {
      return;
    }

    // Assign tenant
    if (this.mode === 'assign') {
      if (this.form.tenantId === null) {
        return;
      }

      this.save.emit({
        ...this.form
      });

      return;
    }

    // Create or edit user
    const fullName = this.form.fullName.trim();
    const email = this.form.email.trim();

    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!fullName || !email || !emailPattern.test(email)) {
      return;
    }

    this.save.emit({
      ...this.form,
      fullName,
      email
    });
  }

  closeDialog(): void {
    if (this.isSaving) {
      return;
    }

    this.close.emit();
  }
}
