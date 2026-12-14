
import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnChanges,
  SimpleChanges
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';

import {
  UserStatus,
  TenantUser,
  DialogMode,
  UserDialogData,
  DEFAULT_TENANT_ROLES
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
  @Input() isSaving = false;
  @Input() saveErrorMessage = '';

  @Output() save = new EventEmitter<UserDialogData>();
  @Output() close = new EventEmitter<void>();

  form: UserDialogData = this.emptyForm();

  get roleOptions(): typeof DEFAULT_TENANT_ROLES {
    return DEFAULT_TENANT_ROLES;
  }

  private emptyForm(): UserDialogData {
    return {
      fullName: '',
      email: '',
      role: 'STAFF',
      status: 'active',
      isPrimary: false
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

      // TenantUser मध्ये role property नाही.
      // Role assignments स्वतंत्रपणे TenantUserRole मध्ये ठेवले आहेत.

      this.form.status = this.user.isActive
        ? 'active'
        : 'inactive';
      this.form.isPrimary = this.user.isPrimary;
    }
  }

  saveUser(userForm: NgForm): void {
    if (this.isSaving) {
      return;
    }

    if (userForm.invalid) {
      userForm.control.markAllAsTouched();
      return;
    }

    if (this.mode === 'edit') {
      this.save.emit({ ...this.form });
      return;
    }

    const fullName = this.form.fullName.trim();
    const email = this.form.email.trim();

    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!fullName || !email || !emailPattern.test(email)) {
      return;
    }

    this.save.emit({ ...this.form, fullName, email });
  }

  closeDialog(): void {
    if (this.isSaving) {
      return;
    }

    this.close.emit();
  }
}
