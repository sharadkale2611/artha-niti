import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  Output,
  OnChanges,
  SimpleChanges
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { environment } from '../../../../../environments/environment';

import {
  OrganizationProfile,
  OrganizationProfileUpdate
} from '../../../../core/models/organization-profile.model';


@Component({
  selector: 'app-organization-profile-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './organization-profile-dialog.html',
  styleUrl: './organization-profile-dialog.css'
})
export class OrganizationProfileDialog implements OnChanges {

  @Input({ required: true })
  organization!: OrganizationProfile;

  @Input()
  saving = false;

  @Output()
  closed = new EventEmitter<void>();

  @Output()
  saved = new EventEmitter<{
    data: OrganizationProfileUpdate;
    logo: File | null;
  }>();

  formData!: OrganizationProfileUpdate;

  selectedLogo: File | null = null;
  logoPreview: string | null = null;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['organization'] && this.organization) {
      this.formData = {
        tenantName: this.organization.tenantName ?? '',
        displayName: this.organization.displayName,
        businessType: this.organization.businessType,
        email: this.organization.email,
        phoneNumber: this.organization.phoneNumber,

        contactPersonName: this.organization.contactPersonName ?? '',
        contactEmail: this.organization.contactEmail ?? '',
        contactPhoneNumber: this.organization.contactPhoneNumber ?? '',
        address: this.organization.address,
        city: this.organization.city ?? '',
        state: this.organization.state,
        pinCode: this.organization.pinCode,
        gstin: this.organization.gstin,
        pan: this.organization.pan
      };

     this.logoPreview = this.organization.logo
  ? this.getLogoUrl(this.organization.logo)
  : null;
      this.selectedLogo = null;
    }
  }

  // LOGO SELECTION
  onLogoChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    const allowedTypes = [
      'image/jpeg',
      'image/png',
      'image/webp'
    ];

    if (!allowedTypes.includes(file.type)) {
      alert('Only JPG, JPEG, PNG and WEBP files are allowed.');
      input.value = '';
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      alert('Logo size cannot exceed 5 MB.');
      input.value = '';
      return;
    }

    this.selectedLogo = file;

    const reader = new FileReader();

    reader.onload = () => {
      this.logoPreview = reader.result as string;
    };

    reader.readAsDataURL(file);
  }

  // REMOVE SELECTED LOGO
  removeLogo(): void {
  this.selectedLogo = null;

  this.logoPreview = this.organization.logo
    ? this.getLogoUrl(this.organization.logo)
    : null;
}
 getLogoUrl(logo: string | null): string {
  if (!logo) {
    return '';
  }

  if (logo.startsWith('http')) {
    return logo;
  }

  const baseUrl = environment.apiUrl.replace(/\/api\/?$/, '');

  return `${baseUrl}${logo.startsWith('/') ? logo : '/' + logo}`;
}
onLogoError(event: Event): void {
  const image = event.target as HTMLImageElement;

  console.error('Logo image failed to load:', image.src);
}
  closeDialog(): void {
    if (this.saving) {
      return;
    }

    this.closed.emit();
  }

  // UPDATE PROFILE
  saveChanges(): void {

    if (this.saving) {
      return;
    }

    if (!this.formData.tenantName.trim()) {
      alert('Organization name is required.');
      return;
    }

    if (!this.formData.contactPersonName.trim()) {
      alert('Contact person name is required.');
      return;
    }

    if (!this.formData.contactEmail.trim()) {
      alert('Contact email is required.');
      return;
    }

    if (!this.formData.contactPhoneNumber.trim()) {
      alert('Contact phone number is required.');
      return;
    }

    if (!this.formData.city.trim()) {
      alert('City is required.');
      return;
    }

    this.saved.emit({
      data: { ...this.formData },
      logo: this.selectedLogo
    });
  }
}