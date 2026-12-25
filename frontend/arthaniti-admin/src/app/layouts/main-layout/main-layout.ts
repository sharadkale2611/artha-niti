import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { DashboardLayoutComponent, type MenuNode, type TopbarUser } from '@adminlte/angular';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter, map } from 'rxjs';

import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [DashboardLayoutComponent, RouterOutlet],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css',
})
export class MainLayout {
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly storedUser = this.authService.getStoredUser();

 // readonly menu: MenuNode[] = [
 private readonly superAdminMenu: MenuNode[] = [
    { type: 'item', text: 'Dashboard', route: '/dashboard', icon: 'bi-speedometer' },
    // {
    //   type: 'group',
    //   text: 'Customers',
    //   icon: 'bi-people',
    //   children: [
    //     {
    //       type: 'item',
    //       text: 'Customer Records',
    //       route: '/customers',
    //       icon: 'bi-person-lines-fill',
    //     },
    //   ],
    // },
    // MASTER DATA
    {
      type: 'group',
      text: 'Master Data',
      icon: 'bi-database',

      children: [
        {
          type: 'item',
          text: 'Locations',
          route: '/masterdata/locations',
          icon: 'bi-geo-alt',
        },
      ],
    },

    {
    type: 'item',
    text: 'Tenants',
    route: '/tenants',
    icon: 'bi-building',
  },
  {
  type: 'item',
  text: 'Tenant Users',
  route: '/tenant-users',
  icon: 'bi-people',
},
{
  type: 'item',
  text: 'Tenant Onboarding',
  route: '/tenants/new',
  icon: 'bi-people',
},
{
      type: 'item',
      text: 'Modules & Features',
      route: '/modules-features',
      icon: 'bi-grid',
    },




{
      type: 'item',
      text: 'Module Permission Matrix',
      route: '/admin/module-permission-matrix',
      icon: 'bi-shield-lock',
    },
     {
      type: 'item',
      text: 'Users & Roles',
      route: '/user-roles',
      icon: 'bi-people'
    },
    {
  type: 'item',
  text: 'Billing & Payments',
  route: '/billing',
  icon: 'wallet',
},

    
    {
      type: 'item',
      text: 'Subscription Plans',
      route: '/subscription-plans',
      icon: 'bi-card-list'
    },
    
    {
      type: 'item',
      text: 'Plan ModuleMapping',
      route: '/plan-module-mapping',
      icon: 'bi bi-diagram-3',
    },
    {
  type: 'item',
  text: 'Tenant Module',
  route: '/tenant-module-list',
  icon: 'bi bi-grid-3x3-gap',
},
  ];

  private readonly userMenu: MenuNode[] = [
  // Dashboard
  {
    type: 'item',
    text: 'Dashboard',
    route: '/dashboard',
    icon: 'bi-speedometer',
  },

  // Organization Profile
  {
    type: 'item',
    text: 'Organization Profile',
    route: '/organization-profile',
    icon: 'bi-building',
  },

  // Branches
  {
    type: 'item',
    text: 'Branches',
    route: '/branches',
    icon: 'bi-diagram-3',
  },
  // DOCUMENT MANAGEMENT
  {
    type: 'group',
    text: 'Document Management',
    icon: 'bi-folder2-open',
    children: [
      {
        type: 'item',
        text: 'Recent Documents',
        route: '/document-management/recent-documents',
        icon: 'bi-clock-history',
      },
      {
        type: 'item',
        text: 'Document Folders',
        route: '/document-management/document-folders',
        icon: 'bi-folder',
      },
      {
        type: 'item',
        text: 'Documents',
        route: '/document-management/documents',
        icon: 'bi-file-earmark-text',
      },
      {
        type: 'item',
        text: 'Document Checklists',
        route: '/document-management/document-checklists',
        icon: 'bi-list-check',
      },
      {
        type: 'item',
        text: 'Document Checklist Items',
        route: '/document-management/document-checklist-items',
        icon: 'bi-card-checklist',
      },
      {
        type: 'item',
        text: 'Document Requests',
        route: '/document-management/document-requests',
        icon: 'bi-file-earmark-arrow-down',
      },
      {
        type: 'item',
        text: 'Inward / Outward Register',
        route: '/document-management/document-movements',
        icon: 'bi-arrow-left-right',
      },
      {
        type: 'item',
        text: 'Trash',
        route: '/document-management/trash',
        icon: 'bi-trash',
      },
    ],
  },

  
  // GST MANAGEMENT
  {
    type: 'group',
    text: 'GST Management',
    icon: 'bi-receipt-cutoff',
    children: [
      {
        type:'item',
        text:'GST Registration',
        route:'/gst-registration',
        icon: 'bi-file-earmark-medical',
      },
      {
        type: 'item',
        text: 'Client GST Registration',
        route: '/client-gst-registration',
        icon: 'bi-file-earmark-medical',
      },
      {
        type: 'item',
        text: 'Client GST Locations',
        route: '/clientgst-location',
        icon: 'bi-geo-alt',
      },
      {
        type: 'item',
        text: 'Tax Rates',
        route: '/tax-rates',
        icon: 'bi-percent',
      },
      {
        type: 'item',
        text: 'Tax Groups',
        route: '/tax-groups',
        icon: 'bi-collection',
      },
      {
        type: 'item',
        text: 'GST Transactions',
        route: '/gst-transactions',
        icon: 'bi-arrow-left-right',
      },
      {
        type: 'item',
        text: 'GST Import',
        route: '/gst-import',
        icon: 'bi-file-earmark-arrow-up',
      },
      {
        type: 'item',
        text: 'GST Import Lines',
        route: '/gst-Importline',
        icon: 'bi-table',
      },   
      {
        type: 'item',
        text: 'GST Returns',
        route: '/gst-returns',
        icon: 'bi-file-earmark-check',
      },
      },
      {
        type: 'item',
        text: 'GST Attachments',
        route: '/gst-attachments',
        icon: 'bi-paperclip',
      }

    ],
  },



  // Staff
  {
    type: 'item',
    text: 'Staff',
    route: '/tenant-staff',
    icon: 'bi-people',
  },

  // Roles & Permissions
  {
    type: 'item',
    text: 'Roles & Permissions',
    route: '/user-roles',
    icon: 'bi-shield-lock',
  },

  // Subscription
  {
    type: 'item',
    text: 'Subscription',
    route: '/subscription',
    icon: 'bi-arrow-repeat',
  },

  // Modules & Features
  {
    type: 'item',
    text: 'Modules & Features',
    route: '/modules-features',
    icon: 'bi-puzzle',
  },

  // Usage & Limits
  {
    type: 'item',
    text: 'Usage & Limits',
    route: '/usage-limits',
    icon: 'bi-speedometer2',
  },

  // Billing & Payments
  {
    type: 'item',
    text: 'Billing & Payments',
    route: '/billing',
    icon: 'bi-receipt',
  },

  // Activity Log
  {
    type: 'item',
    text: 'Activity Log',
    route: '/activity-log',
    icon: 'bi-clock-history',
  },
  {
  type: 'item',
  text: 'TenantUser-Role',
  route: '/tenantuser-role-list',
  icon: 'bi bi-person-lock',
},


  // Settings
  {
    type: 'item',
    text: 'Settings',
    route: '/settings',
    icon: 'bi-gear',
  },
];

  // Staff 
  private readonly staffMenu: MenuNode[] = [
    {
      type: 'item',
      text: 'Dashboard',
      route: '/staff/dashboard',
      icon: 'bi-speedometer',
    },
    {
      type: 'item',
      text: 'My Profile',
      route: '/staff/profile',
      icon: 'bi-person-circle',
    },
    {
      type: 'item',
      text: 'My Attendance',
      route: '/staff/attendance',
      icon: 'bi-calendar-check',
    },
  ];
  readonly menu: MenuNode[] =
    this.authService.hasSuperAdminRole()
      ? this.superAdminMenu
      : this.authService.hasAdminRole()
        ? [
            ...this.userMenu,
            {
              type: 'item',
              text: 'Clients',
              route: '/clients',
              icon: 'bi-people',
            },
            
          ]
        : this.authService.hasStaffRole()
          ? this.staffMenu
          : [];
    readonly user: TopbarUser = {
    name: this.storedUser?.fullName ?? 'User',
    image: 'assets/images/admin-avatar.png',
    role: this.storedUser?.roles?.join(', ') || 'Unknown',
  };
  readonly currentPath = toSignal(
    this.router.events.pipe(
      filter((event): event is NavigationEnd => event instanceof NavigationEnd),
      map((event) => event.urlAfterRedirects),
    ),
    { initialValue: this.router.url },
  );

  onLogout(): void {
    this.authService.signOut().subscribe({
      next: () => void this.router.navigate(['/auth/login']),
      error: () => {
        this.authService.logout();
        void this.router.navigate(['/auth/login']);
      },
    });
  }
}
