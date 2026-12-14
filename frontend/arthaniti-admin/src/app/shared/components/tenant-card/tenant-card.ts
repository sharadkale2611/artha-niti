
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

export interface TenantCardData {
  tenantId: number;
  code: string;
  name: string;
  city: string;
  logo?: string;
  tenantStatus: string;
  subscriptionStatus: string;
  subscriptionPlan: string;
  renewalDate: string;
  userCount: number;
  branchCount: number;
}

@Component({
  selector: 'app-tenant-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './tenant-card.html',
  styleUrl: './tenant-card.css'
})
export class TenantCardComponent {
  @Input({ required: true }) tenant!: TenantCardData;

  @Output() view = new EventEmitter<TenantCardData>();
  @Output() edit = new EventEmitter<TenantCardData>();

  get initials(): string {
    return this.tenant.name
      .split(' ')
      .filter(Boolean)
      .slice(0, 2)
      .map(word => word[0])
      .join('')
      .toUpperCase();
  }

  get tenantStatusClass(): string {
    return this.tenant.tenantStatus.toLowerCase().replace(/\s+/g, '-');
  }

  get subscriptionStatusClass(): string {
    return this.tenant.subscriptionStatus.toLowerCase().replace(/\s+/g, '-');
  }
}
