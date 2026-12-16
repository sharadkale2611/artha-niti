import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges
} from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

import {
  StaffCreateDto,
  StaffResponseDto,
  StaffUpdateDto
} from '../../../../core/models/staff.model';

export type StaffDialogMode = 'create' | 'edit' | 'view';
export type StaffFormData = StaffUpdateDto;
export type StaffSaveData = StaffCreateDto | StaffUpdateDto;

@Component({
  selector: 'app-staff-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './staff-dialog.html',
  styleUrl: './staff-dialog.css'
})
export class StaffDialogComponent implements OnChanges {
  @Input() mode: StaffDialogMode = 'create';
  @Input() staff: StaffResponseDto | null = null;
  @Input() employeeCodePreview = 'EMP-0001';
  @Input() isSaving = false;
  @Input() saveErrorMessage = '';

  @Output() save = new EventEmitter<StaffSaveData>();
  @Output() close = new EventEmitter<void>();

  formData: StaffFormData = this.emptyForm();
  selectedPhotoName = '';

  readonly genders = ['Male', 'Female', 'Other'];
  readonly employmentTypes = ['Full Time', 'Part Time', 'Contract', 'Intern'];

  get isReadOnly(): boolean {
    return this.mode === 'view';
  }

  get displayedEmployeeCode(): string {
    return this.mode === 'create'
      ? this.employeeCodePreview
      : this.formData.employeeCode;
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['mode'] || changes['staff']) {
      this.loadForm();
    }
  }

  private emptyForm(): StaffFormData {
    return {
      employeeCode: '',
      firstName: '',
      lastName: '',
      email: '',
      mobile: '',
      gender: null,
      dateOfBirth: null,
      dateOfJoining: '',
      employmentType: null,
      address: null,
      profilePhoto: null,
      isActive: true
    };
  }

  private loadForm(): void {
    this.formData = this.emptyForm();
    this.selectedPhotoName = '';

    if (!this.staff) {
      return;
    }

    this.formData = {
      employeeCode: this.staff.employeeCode ?? '',
      firstName: this.staff.firstName ?? '',
      lastName: this.staff.lastName ?? '',
      email: this.staff.email ?? '',
      mobile: this.staff.mobile ?? '',
      gender: this.staff.gender ?? null,
      dateOfBirth: this.toDateInput(this.staff.dateOfBirth),
      dateOfJoining: this.staff.dateOfJoining ?? '',
      employmentType: this.staff.employmentType ?? null,
      address: this.staff.address ?? null,
      profilePhoto: this.staff.profilePhoto ?? null,
      isActive: this.staff.isActive
    };
  }

  onPhotoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    this.selectedPhotoName = file.name;
    const reader = new FileReader();
    reader.onload = () => {
      this.formData.profilePhoto = typeof reader.result === 'string'
        ? reader.result
        : null;
    };
    reader.readAsDataURL(file);
  }

  saveStaff(form: NgForm): void {
    if (this.isSaving || this.isReadOnly) {
      return;
    }

    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    const data: StaffFormData = {
      ...this.formData,
      employeeCode: this.formData.employeeCode.trim(),
      firstName: this.formData.firstName.trim(),
      lastName: this.formData.lastName.trim(),
      email: this.formData.email.trim(),
      mobile: this.formData.mobile.trim(),
      address: this.formData.address?.trim() || null
    };

    if (this.mode === 'edit') {
      this.save.emit(data);
      return;
    }

    const { isActive: _isActive, employeeCode: _employeeCode, ...createData } = data;
    this.save.emit(createData);
  }

  closeDialog(): void {
    if (!this.isSaving) {
      this.close.emit();
    }
  }

  private toDateInput(value: string | null | undefined): string | null {
    return value ? value.substring(0, 10) : null;
  }
}
