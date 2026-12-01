export const modules = ['Client Management', 'GST Management', 'Income Tax Management',
  'TDS Management', 'Audit Management', 'Staff Management', 'Task Management',
  'Document Management', 'Billing and Payments', 'Notifications', 'Reports and Analytics'];

export const plans = [
  { id: 1, title: 'Free Trial · ₹0/mo', detail: '5 users · 1 branch · 5 GB · 14 day trial', count: 5 },
  { id: 2, title: 'Starter · ₹2,499/mo', detail: '10 users · 2 branches · 25 GB', count: 6 },
  { id: 3, title: 'Professional · ₹6,499/mo', detail: '30 users · 5 branches · 100 GB', count: 9 },
  { id: 4, title: 'Enterprise · ₹14,999/mo', detail: '100 users · 20 branches · 500 GB', count: 11 }
];

export function newApplication() {
  return {
    organization: { tenantName: '', displayName: '', businessType: 'CA Firm', tenantCode: '', subdomain: '' },
    contact: { contactPersonName: '', email: '', phoneNumber: '', gstin: '', pan: '', city: '', state: '', pinCode: '', address: '' },
    administrator: { fullName: '', email: '', roleCode: 'TenantAdmin' },
    planId: plans[1].id,
    moduleNames: modules.slice(0, plans[1].count)
  };
}
export type TenantOnboardingRequest = ReturnType<typeof newApplication>;
