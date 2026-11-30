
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
  UserDialogData
} from '../user-roles-list/user-roles-list';

@Component({
  selector: 'app-user-dialog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './user-roles-dialog.html',
  styleUrls: ['./user-roles-dialog.css']
})
export class UserDialogComponent implements OnChanges {

  // INPUT PROPERTIES

  @Input() mode: DialogMode = 'create';

  @Input() user: TenantUser | null = null;

  @Input() tenants: string[] = [];

  @Input() roles: UserRole[] = [];

  // OUTPUT EVENTS

  @Output() save = new EventEmitter<UserDialogData>();

  @Output() close = new EventEmitter<void>();

  // FORM MODEL

  form: UserDialogData = this.emptyForm();

  // DEFAULT FORM VALUES

  private emptyForm(): UserDialogData {

    return {
      fullName: '',
      email: '',
      role: 'Staff',
      status: 'active',
      tenant: '',
      membershipRole: 'Read-only User'
    };

  }

  // DETECT INPUT CHANGES

  ngOnChanges(changes: SimpleChanges): void {

    if (
      changes['mode'] ||
      changes['user']
    ) {

      this.loadForm();

    }

  }

  // LOAD FORM DATA

  private loadForm(): void {

    this.form = this.emptyForm();

    if (
      (this.mode === 'edit' ||
       this.mode === 'assign') &&
      this.user
    ) {

      if (this.mode === 'edit') {

        this.form.fullName = this.user.fullName;

        this.form.email = this.user.email;

        this.form.role = this.user.role;

        this.form.status = this.user.status;

      }

    }

  }

  // SAVE FORM

  saveUser(): void {

    if (this.mode === 'create' || this.mode === 'edit') {

      const fullName = this.form.fullName.trim();

      const email = this.form.email.trim();

      if (
        !fullName ||
        !email ||
        !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)
      ) {
        return;
      }

    }

    if (
      this.mode === 'assign' &&
      !this.form.tenant
    ) {
      return;
    }

    this.save.emit({
      ...this.form,
      fullName: this.form.fullName.trim(),
      email: this.form.email.trim()
    });

  }

  // CLOSE DIALOG

  closeDialog(): void {

    this.close.emit();

  }

}
