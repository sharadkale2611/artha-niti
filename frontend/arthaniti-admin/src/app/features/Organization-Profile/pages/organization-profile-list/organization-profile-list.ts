import { CommonModule } from '@angular/common';
import { Component, OnInit, inject,ChangeDetectorRef } from '@angular/core';

import { OrganizationProfileDialog } from '../organization-profile-dialog/organization-profile-dialog';
import { environment } from '../../../../../environments/environment';
import {
  OrganizationProfile,
  OrganizationProfileUpdate
} from '../../../../core/models/organization-profile.model';

import { OrganizationProfileService } from '../../../../core/services/organization-profile.service';

import { FormsModule } from '@angular/forms';
@Component({
  selector: 'app-organization-profile-list',
  standalone: true,
  imports: [CommonModule, OrganizationProfileDialog],
  templateUrl: './organization-profile-list.html',
  styleUrl: './organization-profile-list.css'
})
export class OrganizationProfileList implements OnInit {

  private organizationService = inject(OrganizationProfileService);
  private cdr = inject(ChangeDetectorRef);

  showDialog = false;
  isLoading = false;
  isSaving = false;

  organization: OrganizationProfile | null = null;

  ngOnInit(): void {
    this.loadOrganization();
  }

  // GET ORGANIZATION PROFILE
 
loadOrganization(): void {
  this.isLoading = true;
  this.cdr.detectChanges();

  console.log('Loading organization profile...');

  this.organizationService.getMyOrganization().subscribe({

    next: (response) => {

      console.log('API Response:', response);
      console.log('Organization API Response:', response);
  console.log('Logo URL:', response.data?.logo);

      if (response.success && response.data) {
        this.organization = response.data;

        console.log('Organization assigned:', this.organization);
      } else {
        this.organization = null;
        console.error('Organization data not found:', response.message);
      }

      this.isLoading = false;
      this.cdr.detectChanges();

      console.log('Loading completed:', this.isLoading);
    },

    error: (error) => {

      console.error('Organization API Error:', error);

      this.organization = null;
      this.isLoading = false;

      this.cdr.detectChanges();

      alert(
        error.error?.message ||
        'Failed to load organization profile.'
      );
    }

  });
}

  openDialog(): void {
    if (this.organization) {
      this.showDialog = true;
    }
  }

  closeDialog(): void {
    this.showDialog = false;
  }
  getLogoUrl(logo: string | null): string {
  if (!logo) return '';

  if (logo.startsWith('http')) {
    return logo;
  }

  const baseUrl = environment.apiUrl.replace(/\/api\/?$/, '');

  return `${baseUrl}${logo.startsWith('/') ? logo : '/' + logo}`;
}

  // UPDATE ORGANIZATION PROFILE
  updateOrganization(event: {
    data: OrganizationProfileUpdate;
    logo: File | null;
  }): void {

    if (!this.organization || this.isSaving) {
      return;
    }

    this.isSaving = true;

    this.organizationService.updateMyOrganization(event.data).subscribe({
      next: (response) => {

        if (!response.success) {
          this.isSaving = false;
          alert(response.message);
          return;
        }

        // Upload logo only when a new file is selected
        if (event.logo) {
          this.organizationService.uploadLogo(
            this.organization!.tenantId,
            event.logo
          ).subscribe({
            next: (logoResponse) => {
              if (!logoResponse.success) {
                alert(logoResponse.message);
              }

              this.finishUpdate();
            },
            error: (error) => {
              console.error('Logo upload failed:', error);
              alert(error.error?.message || 'Logo upload failed.');
              this.finishUpdate();
            }
          });
        } else {
          this.organization = response.data;
          this.finishUpdate();
        }
      },
      error: (error) => {
        console.error('Organization update failed:', error);
        alert(error.error?.message || 'Organization update failed.');
        this.isSaving = false;
      }
    });
  }

  private finishUpdate(): void {
    this.showDialog = false;
    this.isSaving = false;
    this.loadOrganization();
  }
}