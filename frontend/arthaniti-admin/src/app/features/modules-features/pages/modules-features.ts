import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  computed,
  inject,
  signal
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { TenantModuleService } from '../../../core/services/tenant-module.service';
import { SubscriptionFeatureService } from '../../../core/services/subscription-feature.service';
import { TenantManagementService } from '../../../core/services/tenant-management.service';

import { TenantModule,TenantModuleCreateDto } from '../../../core/models/tenant-module.model';

import { SubscriptionFeature,
    SubscriptionFeatureCreateDto,
    SubscriptionFeatureUpdateDto,
    SubscriptionFeatureType,
    SUBSCRIPTION_FEATURE_TYPES
 } from '../../../core/models/subscription-feature.model';

import { TenantManagement } from '../../../core/models/tenant-management.model';

@Component({
  selector: 'app-modules-features',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './modules-features.html',
  styleUrls: ['./modules-features.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ModulesFeatures implements OnInit {

  private readonly moduleService = inject(TenantModuleService);
  private readonly featureService = inject(SubscriptionFeatureService);
  private readonly tenantManagementService = inject(TenantManagementService);

  // DATA SIGNALS

  readonly modules = signal<TenantModule[]>([]);
  readonly features = signal<SubscriptionFeature[]>([]);
  readonly tenants = signal<TenantManagement[]>([]);
  readonly tenantModules = signal<TenantModule[]>([]);

  readonly selectedTenantId = signal<number | null>(null);

  readonly activeTab =
    signal<'overview' | 'modules' | 'features'>('overview');

  readonly search = signal('');

  // LOADING AND MESSAGES

  readonly loading = signal(false);
  readonly featuresLoading = signal(false);
  readonly saving = signal(false);

  readonly tenantsLoading = signal(false);
  readonly tenantModulesLoading = signal(false);
  readonly tenantModuleSaving = signal(false);

  readonly error = signal('');
  readonly success = signal('');

  readonly tenantError = signal('');
  readonly tenantSuccess = signal('');

  // DIALOGS

  readonly moduleDialog = signal(false);
  readonly featureDialog = signal(false);

  readonly editingModuleId = signal<number | null>(null);
  readonly editingFeatureId = signal<number | null>(null);

  readonly featureTypes = SUBSCRIPTION_FEATURE_TYPES;

  moduleForm: TenantModuleCreateDto = {
    moduleName: '',
    isActive: true
  };

  featureForm = this.emptyFeatureForm();

  // COMPUTED VALUES

  readonly activeModules = computed(() =>
    this.modules().filter(x => x.isActive).length
  );

  readonly activeFeatures = computed(() =>
    this.features().filter(x => x.isActive).length
  );

  readonly activeTenantModules = computed(() =>
    this.tenantModules().filter(x => x.isActive).length
  );

  readonly selectedTenant = computed(() =>
    this.tenants().find(
      x => x.tenantId === this.selectedTenantId()
    ) ?? null
  );

  readonly filteredModules = computed(() => {
    const search = this.search().trim().toLowerCase();

    return this.modules().filter(x =>
      x.moduleName.toLowerCase().includes(search)
    );
  });

  readonly filteredFeatures = computed(() => {
    const search = this.search().trim().toLowerCase();

    return this.features().filter(x =>
      `${x.name} ${x.code} ${x.moduleCode}`
        .toLowerCase()
        .includes(search)
    );
  });

  readonly busy = computed(() =>
    this.saving() || this.tenantModuleSaving()
  );

  // MODULE METADATA

  private readonly moduleMetadata: Record<
    string,
    { category: string; description: string }
  > = {
    'client management': {
      category: 'Compliance',
      description: 'Manage client records and engagements'
    },
    'gst management': {
      category: 'Compliance',
      description: 'GST returns, invoices and reconciliation'
    },
    'income tax management': {
      category: 'Compliance',
      description: 'Income tax filing and tracking'
    },
    'tds management': {
      category: 'Compliance',
      description: 'TDS returns and challans'
    },
    'audit management': {
      category: 'Compliance',
      description: 'Audit assignments and workpapers'
    },
    'staff management': {
      category: 'Operations',
      description: 'Manage staff and responsibilities'
    },
    'task management': {
      category: 'Operations',
      description: 'Manage tasks and workflow assignments'
    },
    'document management': {
      category: 'Operations',
      description: 'Manage client documents and files'
    },
    'billing and payments': {
      category: 'Operations',
      description: 'Manage invoices and payments'
    },
    'notifications': {
      category: 'Operations',
      description: 'Manage alerts and reminders'
    },
    'reports and analytics': {
      category: 'Operations',
      description: 'Monitor reports and business performance'
    },
    'permissions': {
      category: 'Administration',
      description: 'Manage roles and access permissions'
    }
  };

  // INITIALIZATION

  ngOnInit(): void {
    this.loadModules();
    this.loadFeatures();
    this.loadTenants();
  }

  setTab(tab: 'overview' | 'modules' | 'features'): void {
    this.activeTab.set(tab);
    this.search.set('');
    this.clearMessages();
  }

  // LOAD MODULES

  loadModules(): void {
    this.loading.set(true);

    this.moduleService.getAll()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: data => this.modules.set(data),
        error: err => this.handleError(err)
      });
  }

  // LOAD FEATURES

  loadFeatures(): void {
    this.featuresLoading.set(true);

    this.featureService.getAll()
      .pipe(finalize(() => this.featuresLoading.set(false)))
      .subscribe({
        next: data => this.features.set(data),
        error: err => this.handleError(err)
      });
  }

  // LOAD TENANTS

  loadTenants(): void {
    this.tenantsLoading.set(true);
    this.tenantError.set('');

    this.tenantManagementService.getAll()
      .pipe(finalize(() => this.tenantsLoading.set(false)))
      .subscribe({
        next: response => {
          if (!response.success) {
            this.tenantError.set(response.message);
            return;
          }

          this.tenants.set(response.data ?? []);
        },
        error: err => {
          this.tenantError.set(
            err?.error?.message ?? 'Unable to load tenants.'
          );
        }
      });
  }

  // TENANT SELECTION

  onTenantChange(tenantId: number | null): void {
    if (this.busy()) {
      return;
    }

    this.selectedTenantId.set(tenantId);
    this.tenantModules.set([]);
    this.tenantError.set('');
    this.tenantSuccess.set('');

    if (tenantId === null || tenantId <= 0) {
      this.tenantModulesLoading.set(false);
      return;
    }

    this.loadTenantModules(tenantId);
  }

  // LOAD TENANT MODULES

  loadTenantModules(tenantId: number): void {
    this.tenantModulesLoading.set(true);

    this.moduleService.getByTenantId(tenantId)
      .pipe(
        finalize(() => {
          if (this.selectedTenantId() === tenantId) {
            this.tenantModulesLoading.set(false);
          }
        })
      )
      .subscribe({
        next: data => {
          if (this.selectedTenantId() === tenantId) {
            this.tenantModules.set(data);
          }
        },
        error: err => {
          if (this.selectedTenantId() === tenantId) {
            this.tenantError.set(
              err?.error?.message ??
              'Unable to load tenant modules.'
            );
          }
        }
      });
  }

  // TENANT MODULE STATUS

  toggleTenantModule(module: TenantModule): void {
    const tenantId = this.selectedTenantId();

    if (
      tenantId === null ||
      module.tenantId !== tenantId ||
      this.busy()
    ) {
      return;
    }

    const newStatus = !module.isActive;

    this.tenantError.set('');
    this.tenantSuccess.set('');
    this.tenantModuleSaving.set(true);

    this.moduleService.updateTenantModuleStatus(
      tenantId,
      module.moduleId,
      newStatus
    )
      .pipe(
        finalize(() => this.tenantModuleSaving.set(false))
      )
      .subscribe({
        next: updated => {
          if (!updated) {
            this.tenantError.set(
              'Unable to update module status.'
            );
            return;
          }

          this.tenantModules.update(items =>
            items.map(x =>
              x.moduleId === module.moduleId &&
              x.tenantId === tenantId
                ? { ...x, isActive: newStatus }
                : x
            )
          );

          // Keep both panels synchronized if the
          // selected tenant is the authenticated tenant.

          this.modules.update(items =>
            items.map(x =>
              x.moduleId === module.moduleId &&
              x.tenantId === tenantId
                ? { ...x, isActive: newStatus }
                : x
            )
          );

          this.tenantSuccess.set(
            `${module.moduleName} ${
              newStatus ? 'enabled' : 'disabled'
            } successfully.`
          );
        },
        error: err => {
          this.tenantError.set(
            err?.error?.message ??
            'Unable to update tenant module status.'
          );
        }
      });
  }

  // MODULE CATEGORY AND DESCRIPTION

  getModuleMetadata(moduleName: string): {
    category: string;
    description: string;
  } {
    const key = moduleName
      .trim()
      .toLowerCase()
      .replace(/ module$/, '');

    return this.moduleMetadata[key] ?? {
      category: 'General',
      description: 'Manage module availability'
    };
  }

  // MODULE CRUD

  openModuleDialog(module?: TenantModule): void {
    this.clearMessages();

    this.editingModuleId.set(module?.moduleId ?? null);

    this.moduleForm = {
      moduleName: module?.moduleName ?? '',
      isActive: module?.isActive ?? true
    };

    this.moduleDialog.set(true);
  }

  closeModuleDialog(): void {
    this.moduleDialog.set(false);
    this.editingModuleId.set(null);
  }

  saveModule(): void {
    if (this.busy()) {
      return;
    }

    this.clearMessages();

    const name = this.moduleForm.moduleName.trim();

    if (!name || name.length > 100) {
      this.error.set(
        'Module name must contain 1 to 100 characters.'
      );
      return;
    }

    const dto: TenantModuleCreateDto = {
      moduleName: name,
      isActive: this.moduleForm.isActive
    };

    const id = this.editingModuleId();

    const request = id !== null
      ? this.moduleService.update(id, dto)
      : this.moduleService.create(dto);

    this.saving.set(true);

    request
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => {
          this.success.set('Module saved successfully.');
          this.closeModuleDialog();
          this.refreshModuleData();
        },
        error: err => this.handleError(err)
      });
  }

  toggleModule(module: TenantModule): void {
    if (this.busy()) {
      return;
    }

    this.clearMessages();
    this.saving.set(true);

    this.moduleService.updateStatus(
      module,
      !module.isActive
    )
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: updated => {
          this.modules.update(items =>
            items.map(x =>
              x.moduleId === updated.moduleId
                ? updated
                : x
            )
          );

          this.tenantModules.update(items =>
            items.map(x =>
              x.moduleId === updated.moduleId &&
              x.tenantId === updated.tenantId
                ? updated
                : x
            )
          );

          this.success.set(
            'Module status updated successfully.'
          );
        },
        error: err => this.handleError(err)
      });
  }

  deleteModule(module: TenantModule): void {
    if (
      this.busy() ||
      !confirm(`Delete ${module.moduleName}?`)
    ) {
      return;
    }

    this.clearMessages();
    this.saving.set(true);

    this.moduleService.delete(module.moduleId)
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: deleted => {
          if (!deleted) {
            this.error.set('Unable to delete module.');
            return;
          }

          this.success.set('Module deleted successfully.');
          this.refreshModuleData();
        },
        error: err => this.handleError(err)
      });
  }

  private refreshModuleData(): void {
    this.loadModules();

    const tenantId = this.selectedTenantId();

    if (tenantId !== null) {
      this.loadTenantModules(tenantId);
    }
  }

  // FEATURE CRUD

  private emptyFeatureForm():
    SubscriptionFeatureCreateDto & { isActive: boolean } {

    return {
      code: '',
      name: '',
      description: '',
      moduleCode: '',
      pluginCode: '',
      featureType: SubscriptionFeatureType.BooleanFeature,
      unit: '',
      defaultValue: '',
      displayOrder: 0,
      isVisible: true,
      isSystemFeature: false,
      isActive: true
    };
  }

  openFeatureDialog(feature?: SubscriptionFeature): void {
    if (feature?.isSystemFeature) {
      return;
    }

    this.clearMessages();

    this.editingFeatureId.set(
      feature?.subscriptionFeatureId ?? null
    );

    this.featureForm = feature
      ? {
          code: feature.code,
          name: feature.name,
          description: feature.description,
          moduleCode: feature.moduleCode,
          pluginCode: feature.pluginCode,
          featureType: feature.featureType,
          unit: feature.unit,
          defaultValue: feature.defaultValue,
          displayOrder: feature.displayOrder,
          isVisible: feature.isVisible,
          isSystemFeature: feature.isSystemFeature,
          isActive: feature.isActive
        }
      : this.emptyFeatureForm();

    this.featureDialog.set(true);
  }

  closeFeatureDialog(): void {
    this.featureDialog.set(false);
    this.editingFeatureId.set(null);
  }

  saveFeature(): void {
    if (this.busy()) {
      return;
    }

    this.clearMessages();

    const form = this.featureForm;

    if (
      !form.code.trim() ||
      !form.name.trim() ||
      !form.moduleCode.trim()
    ) {
      this.error.set(
        'Code, name and module code are required.'
      );
      return;
    }

    if (
      form.code.trim().length > 100 ||
      form.name.trim().length > 150 ||
      form.moduleCode.trim().length > 100
    ) {
      this.error.set('Feature field length is invalid.');
      return;
    }

    if (
      form.featureType === SubscriptionFeatureType.BooleanFeature &&
      form.defaultValue?.trim() &&
      !['true', 'false'].includes(
        form.defaultValue.trim().toLowerCase()
      )
    ) {
      this.error.set(
        'Boolean default value must be true or false.'
      );
      return;
    }

    if (
      form.featureType === SubscriptionFeatureType.NumericLimit &&
      form.defaultValue?.trim() &&
      (
        !Number.isFinite(Number(form.defaultValue)) ||
        Number(form.defaultValue) < 0
      )
    ) {
      this.error.set(
        'Numeric default value must be a non-negative number.'
      );
      return;
    }

    if (
      !Number.isInteger(form.displayOrder) ||
      form.displayOrder < 0
    ) {
      this.error.set(
        'Display order must be a non-negative integer.'
      );
      return;
    }

    const common = {
      code: form.code.trim().toUpperCase(),
      name: form.name.trim(),
      description: form.description?.trim() || null,
      moduleCode: form.moduleCode.trim().toUpperCase(),
      pluginCode: form.pluginCode?.trim() || null,
      featureType: form.featureType,
      unit: form.unit?.trim() || null,
      defaultValue: form.defaultValue?.trim() || null,
      displayOrder: form.displayOrder,
      isVisible: form.isVisible
    };

    const createDto: SubscriptionFeatureCreateDto = {
      ...common,
      isSystemFeature: form.isSystemFeature
    };

    const updateDto: SubscriptionFeatureUpdateDto = {
      ...common,
      isActive: form.isActive
    };

    const id = this.editingFeatureId();

    const request = id !== null
      ? this.featureService.update(id, updateDto)
      : this.featureService.create(createDto);

    this.saving.set(true);

    request
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => {
          this.success.set('Feature saved successfully.');
          this.closeFeatureDialog();
          this.loadFeatures();
        },
        error: err => this.handleError(err)
      });
  }

  toggleFeature(feature: SubscriptionFeature): void {
    if (feature.isSystemFeature || this.busy()) {
      return;
    }

    this.clearMessages();
    this.saving.set(true);

    this.featureService.updateStatus(
      feature,
      !feature.isActive
    )
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => {
          this.success.set(
            'Feature status updated successfully.'
          );
          this.loadFeatures();
        },
        error: err => this.handleError(err)
      });
  }

  deleteFeature(feature: SubscriptionFeature): void {
    if (
      feature.isSystemFeature ||
      this.busy() ||
      !confirm(`Delete ${feature.name}?`)
    ) {
      return;
    }

    this.clearMessages();
    this.saving.set(true);

    this.featureService.delete(feature.subscriptionFeatureId)
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => {
          this.success.set('Feature deleted successfully.');
          this.loadFeatures();
        },
        error: err => this.handleError(err)
      });
  }

  getFeatureType(type: number): string {
    return this.featureTypes.find(
      x => x.value === type
    )?.label ?? 'Unknown';
  }

  private clearMessages(): void {
    this.error.set('');
    this.success.set('');
  }

  private handleError(err: any): void {
    this.error.set(
      err?.error?.message ??
      err?.error?.title ??
      'Something went wrong. Please try again.'
    );
  }
}