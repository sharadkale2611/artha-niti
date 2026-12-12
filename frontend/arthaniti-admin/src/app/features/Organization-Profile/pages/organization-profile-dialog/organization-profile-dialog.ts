
import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { OrganizationProfile } from '../organization-profile-list/organization-profile-list';

@Component({
  selector: 'app-organization-profile-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './organization-profile-dialog.html',
  styleUrl: './organization-profile-dialog.css'
})
export class OrganizationProfileDialog implements OnChanges {

  @Input({ required: true }) organization!: OrganizationProfile;

  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<OrganizationProfile>();

  formData!: OrganizationProfile;

  selectedLogo: File | null = null;
  logoPreview: string | null = null;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['organization'] && this.organization) {
      this.formData = { ...this.organization };
      this.logoPreview = this.organization.logo;
      this.selectedLogo = null;
    }
  }

  onLogoChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    if (!file.type.startsWith('image/')) {
      alert('Please select a valid image.');
      input.value = '';
      return;
    }

    this.selectedLogo = file;

    const reader = new FileReader();

    reader.onload = () => {
      this.logoPreview = reader.result as string;
      this.formData.logo = this.logoPreview;
    };

    reader.readAsDataURL(file);
  }

  removeLogo(): void {
    this.selectedLogo = null;
    this.logoPreview = null;
    this.formData.logo = null;
  }

  closeDialog(): void {
    this.closed.emit();
  }

  saveChanges(): void {
    if (
      !this.formData.organizationName.trim() ||
      !this.formData.email.trim() ||
      !this.formData.phone.trim()
    ) {
      alert('Please fill all required fields.');
      return;
    }

    this.formData.lastUpdated = new Date().toLocaleString('en-IN');

    this.saved.emit({ ...this.formData });
  }
}
