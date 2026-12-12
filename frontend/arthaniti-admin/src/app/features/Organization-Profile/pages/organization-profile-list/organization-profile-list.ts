
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { OrganizationProfileDialog } from '../organization-profile-dialog/organization-profile-dialog';

export interface OrganizationProfile {
  organizationName: string;
  tenantCode: string;
  email: string;
  phone: string;
  address: string;
  website: string;
  status: boolean;
  logo: string | null;
  subscriptionPlan: string;
  createdOn: string;
  planValidTill: string;
  totalBranches: number;
  totalUsers: number;
  activeModules: number;
  lastUpdated: string;
}

@Component({
  selector: 'app-organization-profile-list',
  standalone: true,
  imports: [CommonModule, OrganizationProfileDialog],
  templateUrl: './organization-profile-list.html',
  styleUrl: './organization-profile-list.css'
})
export class OrganizationProfileList {

  showDialog = false;

  organization: OrganizationProfile = {
    organizationName: 'ABC Technologies',
    tenantCode: 'TEN001',
    email: 'admin@abctech.com',
    phone: '+91 98765 43210',
    address: '123 Business Park, Pune, Maharashtra - 411001',
    website: 'https://www.abctech.com',
    status: true,
    logo: null,
    subscriptionPlan: 'Professional Plan',
    createdOn: '01 Dec 2025',
    planValidTill: '01 Dec 2026',
    totalBranches: 3,
    totalUsers: 24,
    activeModules: 8,
    lastUpdated: '01 Dec 2025, 10:30 AM'
  };

  openDialog(): void {
    this.showDialog = true;
  }

  closeDialog(): void {
    this.showDialog = false;
  }

  updateOrganization(updatedData: OrganizationProfile): void {
    this.organization = { ...updatedData };
    this.showDialog = false;
  }
}
