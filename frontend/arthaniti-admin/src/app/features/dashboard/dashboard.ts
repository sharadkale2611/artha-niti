
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  signal
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: 'dashboard.html',
  styleUrls: ['dashboard.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class Dashboard {

  readonly today = new Date();

  // SUMMARY CARDS
  readonly summaryCards = signal([
    {
      title: 'Total CA Firms',
      value: 128,
      description: 'Registered CA firms',
      icon: 'bi bi-buildings',
      color: 'blue',
      route: '/tenants'
    },
    {
      title: 'Active Firms',
      value: 112,
      description: 'Currently operational',
      icon: 'bi bi-building-check',
      color: 'green',
      route: '/tenants'
    },
    {
      title: 'Tenant Users',
      value: 846,
      description: 'Users across all firms',
      icon: 'bi bi-people',
      color: 'purple',
      route: '/tenant-users'
    },
    {
      title: 'Active Subscriptions',
      value: 105,
      description: 'Active subscription plans',
      icon: 'bi bi-credit-card',
      color: 'cyan',
      route: null
    },
    {
      title: 'Pending Onboarding',
      value: 8,
      description: 'Incomplete applications',
      icon: 'bi bi-clipboard-check',
      color: 'orange',
      route: '/tenant-onboarding'
    },
    {
      title: 'Expiring Subscriptions',
      value: 5,
      description: 'Expiring within 30 days',
      icon: 'bi bi-clock-history',
      color: 'red',
      route: null
    }
  ]);

  // TENANT GROWTH
  readonly tenantGrowth = signal([
    { month: 'Jul', count: 8 },
    { month: 'Aug', count: 12 },
    { month: 'Sep', count: 16 },
    { month: 'Oct', count: 14 },
    { month: 'Nov', count: 22 },
    { month: 'Dec', count: 28 }
  ]);

  readonly maxGrowth = computed(() =>
    Math.max(
      1,
      ...this.tenantGrowth().map(item => item.count)
    )
  );

  readonly totalNewTenants = computed(() =>
    this.tenantGrowth().reduce(
      (total, item) => total + item.count, 0
    )
  );

  // SUBSCRIPTION DISTRIBUTION
  readonly subscriptionPlans = signal([
    {
      name: 'Basic',
      count: 45,
      color: '#1685e5'
    },
    {
      name: 'Professional',
      count: 40,
      color: '#16a982'
    },
    {
      name: 'Enterprise',
      count: 20,
      color: '#f0a33a'
    }
  ]);

  readonly totalSubscriptions = computed(() =>
    this.subscriptionPlans().reduce(
      (total, plan) => total + plan.count, 0
    )
  );

  readonly subscriptionGradient = computed(() => {

    const total = this.totalSubscriptions();

    if (!total) {
      return '#e4e9f0';
    }

    let position = 0;

    const segments = this.subscriptionPlans().map(plan => {

      const start = position;

      position += (plan.count / total) * 100;

      return `${plan.color} ${start}% ${position}%`;
    });

    return `conic-gradient(${segments.join(', ')})`;
  });

  // QUICK ACTIONS
  readonly quickActions = [
    {
      title: 'Manage Tenants',
      description: 'Manage registered CA firms',
      icon: 'bi bi-buildings',
      route: '/tenants',
      color: 'blue'
    },
    {
      title: 'Tenant Users',
      description: 'Manage firm users',
      icon: 'bi bi-people',
      route: '/tenant-users',
      color: 'purple'
    },
    {
      title: 'Tenant Onboarding',
      description: 'Register a new CA firm',
      icon: 'bi bi-person-plus',
      route: '/tenant-onboarding',
      color: 'green'
    },
    {
      title: 'Module Permissions',
      description: 'Configure module access',
      icon: 'bi bi-shield-check',
      route: '/module-permission-matrix',
      color: 'orange'
    },
    {
      title: 'Users & Roles',
      description: 'Manage roles and permissions',
      icon: 'bi bi-person-gear',
      route: '/user-roles',
      color: 'cyan'
    }
  ];

  // RECENT TENANTS
  readonly recentTenants = signal([
    {
      tenantId: 128,
      tenantCode: 'TNT-128',
      tenantName: 'Patil & Associates',
      email: 'admin@patil.example',
      planName: 'Professional',
      isActive: true,
      createdAt: '2026-12-04'
    },
    {
      tenantId: 127,
      tenantCode: 'TNT-127',
      tenantName: 'Deshmukh CA Firm',
      email: 'admin@deshmukh.example',
      planName: 'Basic',
      isActive: true,
      createdAt: '2026-12-03'
    },
    {
      tenantId: 126,
      tenantCode: 'TNT-126',
      tenantName: 'Sharma & Co.',
      email: 'admin@sharma.example',
      planName: 'Enterprise',
      isActive: true,
      createdAt: '2026-12-02'
    },
    {
      tenantId: 125,
      tenantCode: 'TNT-125',
      tenantName: 'Joshi Associates',
      email: 'admin@joshi.example',
      planName: 'Basic',
      isActive: false,
      createdAt: '2026-12-01'
    }
  ]);

  // MODULE ADOPTION
  readonly moduleUsage = signal([
    {
      name: 'Client Management',
      percentage: 94,
      color: '#1685e5'
    },
    {
      name: 'GST Management',
      percentage: 85,
      color: '#16a982'
    },
    {
      name: 'Document Management',
      percentage: 78,
      color: '#7955c7'
    },
    {
      name: 'Income Tax & ITR',
      percentage: 72,
      color: '#f0a33a'
    },
    {
      name: 'Billing & Payments',
      percentage: 64,
      color: '#0891b2'
    }
  ]);

  // RECENT PLATFORM ACTIVITY
  readonly recentActivities = signal([
    {
      title: 'New CA firm registered',
      description: 'Patil & Associates',
      time: '10 minutes ago',
      icon: 'bi bi-building-add',
      color: 'green'
    },
    {
      title: 'Subscription upgraded',
      description: 'Sharma & Co. — Enterprise',
      time: '45 minutes ago',
      icon: 'bi bi-credit-card',
      color: 'blue'
    },
    {
      title: 'New tenant user added',
      description: 'Deshmukh CA Firm',
      time: '1 hour ago',
      icon: 'bi bi-person-plus',
      color: 'purple'
    },
    {
      title: 'Onboarding draft saved',
      description: 'New CA firm application',
      time: '2 hours ago',
      icon: 'bi bi-clipboard',
      color: 'orange'
    },
    {
      title: 'Module permissions updated',
      description: 'GST Management',
      time: '3 hours ago',
      icon: 'bi bi-shield-check',
      color: 'cyan'
    }
  ]);

  getInitials(name: string): string {
    return name
      .split(' ')
      .filter(word => /^[a-zA-Z0-9]/.test(word))
      .slice(0, 2)
      .map(word => word.charAt(0).toUpperCase())
      .join('');
  }

  getPercentage(count: number): number {

    const total = this.totalSubscriptions();

    return total
      ? Math.round((count / total) * 100)
      : 0;
  }
}
