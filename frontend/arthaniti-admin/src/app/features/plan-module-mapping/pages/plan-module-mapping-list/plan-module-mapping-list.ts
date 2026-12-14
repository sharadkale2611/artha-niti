import { CommonModule } from '@angular/common';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';

import {
  ChangeDetectorRef,
  Component,
  OnInit,
  inject
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import {
  forkJoin,
  finalize,
  timeout,
  TimeoutError
} from 'rxjs';

import {
  PlanModuleMapping,
  PlanModuleMappingCreate,
  PlanModuleMappingUpdate
} from '../../../../core/models/plan-module-mapping.model';

import {
  PlanModuleMappingService
} from '../../../../core/services/plan-module-mapping.service';

import {
  PlanModuleMappingDialogComponent,
  DialogPlan
} from '../plan-module-mapping-dialog/plan-module-mapping-dialog';

interface TenantModule {
  moduleId: number;
  moduleName: string;
  isActive: boolean;
  isDeleted: boolean;
}

interface SubscriptionPlan {
  subscriptionPlanId: number;
  planName: string;
  isActive: boolean;
  isDeleted: boolean;
}

interface ModulePlanAccess {
  subscriptionPlanId: number;
  isIncluded: boolean;
}

interface ModulePlanRow extends TenantModule {
  planAccess: ModulePlanAccess[];
}

@Component({
  selector: 'app-plan-module-mapping',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    PlanModuleMappingDialogComponent
  ],
  templateUrl: './plan-module-mapping-list.html',
  styleUrls: ['./plan-module-mapping-list.css']
})
export class PlanModuleMappingComponent implements OnInit {

  private readonly http = inject(HttpClient);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly mappingService = inject(PlanModuleMappingService);

  private readonly moduleApiUrl =
    'https://localhost:7051/api/TenantModule';

  private readonly planApiUrl =
    'https://localhost:7051/api/SubscriptionPlans';

  readonly planOrder = [
    'FREE TRIAL',
    'STARTER',
    'PROFESSIONAL',
    'ENTERPRISE'
  ];

  readonly pageSize = 10;

  tenantModules: TenantModule[] = [];
  subscriptionPlans: SubscriptionPlan[] = [];
  mappingRecords: PlanModuleMapping[] = [];
  modules: ModulePlanRow[] = [];

  // DIALOG
  showEditDialog = false;
  selectedModule: ModulePlanRow | null = null;
  dialogPlans: DialogPlan[] = [];

  isLoading = false;
  isSaving = false;

  errorMessage = '';
  actionError = '';
  successMessage = '';

  searchText = '';
  currentPage = 1;

  ngOnInit(): void {
    this.loadInitialData();
  }

  // =====================================
  // LOAD INITIAL DATA
  // =====================================

  loadInitialData(preserveSuccessMessage = false): void {

    this.isLoading = true;
    this.errorMessage = '';
    this.actionError = '';

    if (!preserveSuccessMessage) {
      this.successMessage = '';
    }

    this.tenantModules = [];
    this.subscriptionPlans = [];
    this.mappingRecords = [];
    this.modules = [];

    this.showEditDialog = false;
    this.selectedModule = null;
    this.dialogPlans = [];

    this.http.get<any>(this.moduleApiUrl)
      .pipe(timeout(15000))
      .subscribe({

        next: response => {

          const data = this.extractData<any>(
            response,
            ['tenantModules', 'modules']
          );

          this.tenantModules = data.map(item => ({

            moduleId: Number(
              this.getValue(
                item,
                'moduleId',
                'ModuleId',
                'id',
                'Id'
              ) ?? 0
            ),

            moduleName: String(
              this.getValue(
                item,
                'moduleName',
                'ModuleName',
                'name',
                'Name'
              ) ?? ''
            ).trim(),

            isActive: this.toBoolean(
              this.getValue(item, 'isActive', 'IsActive'),
              true
            ),

            isDeleted: this.toBoolean(
              this.getValue(item, 'isDeleted', 'IsDeleted'),
              false
            )

          })).filter(item =>
            item.moduleId > 0 &&
            !!item.moduleName &&
            item.isActive &&
            !item.isDeleted
          );

          this.modules = this.tenantModules.map(item => ({
            ...item,
            planAccess: []
          }));

          this.currentPage = 1;
          this.cdr.detectChanges();

          if (!this.tenantModules.length) {

            this.errorMessage =
              'No saved active Tenant Modules found.';

            this.isLoading = false;
            this.cdr.detectChanges();
            return;
          }

          this.loadPlansAndMappings();
        },

        error: error => {

          console.error('TENANT MODULE API ERROR:', error);

          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to fetch Tenant Modules.'
          );

          this.isLoading = false;
          this.cdr.detectChanges();
        }
      });
  }

  // =====================================
  // LOAD PLANS AND MAPPINGS
  // =====================================

  private loadPlansAndMappings(): void {

    forkJoin({

      plans: this.http.get<any>(this.planApiUrl)
        .pipe(timeout(15000)),

      mappings: this.mappingService.getAll()
        .pipe(timeout(15000))

    }).pipe(

      finalize(() => {
        this.isLoading = false;
        this.cdr.detectChanges();
      })

    ).subscribe({

      next: ({ plans, mappings }) => {

        const planData = this.extractData<any>(
          plans,
          ['subscriptionPlans', 'plans']
        );

        const actualPlans: SubscriptionPlan[] =
          planData.map(item => ({

            subscriptionPlanId: Number(
              this.getValue(
                item,
                'subscriptionPlanId',
                'SubscriptionPlanId',
                'id',
                'Id'
              ) ?? 0
            ),

            planName: String(
              this.getValue(
                item,
                'planName',
                'PlanName',
                'subscriptionPlanName',
                'SubscriptionPlanName',
                'name',
                'Name'
              ) ?? ''
            ).trim(),

            isActive: this.toBoolean(
              this.getValue(item, 'isActive', 'IsActive'),
              true
            ),

            isDeleted: this.toBoolean(
              this.getValue(item, 'isDeleted', 'IsDeleted'),
              false
            )

          })).filter(item =>
            item.subscriptionPlanId > 0 &&
            !!item.planName &&
            item.isActive &&
            !item.isDeleted
          );

        this.subscriptionPlans = actualPlans.sort((a, b) => {

          const ai = this.planOrder.indexOf(
            this.normalizePlanName(a.planName)
          );

          const bi = this.planOrder.indexOf(
            this.normalizePlanName(b.planName)
          );

          return (ai < 0 ? 999 : ai) -
                 (bi < 0 ? 999 : bi);
        });

        this.mappingRecords = this.extractMappingData(mappings);

        if (!this.subscriptionPlans.length) {

          this.errorMessage =
            'Tenant Modules loaded, but no active Subscription Plans found.';

          this.buildModuleMatrix();
          return;
        }

        this.buildModuleMatrix();
      },

      error: error => {

        console.error('PLAN OR MAPPING API ERROR:', error);

        this.errorMessage = this.getErrorMessage(
          error,
          'Tenant Modules loaded, but Subscription Plans or Mapping API failed.'
        );

        this.modules = this.tenantModules.map(item => ({
          ...item,
          planAccess: []
        }));
      }
    });
  }

  // =====================================
  // BUILD MODULE MATRIX
  // =====================================

  private buildModuleMatrix(): void {

    this.modules = this.tenantModules.map(module => ({

      ...module,

      planAccess: this.subscriptionPlans.map(plan => {

        const record = this.mappingRecords.find(item =>
          Number(item.moduleId) === module.moduleId &&
          Number(item.subscriptionPlanId) === plan.subscriptionPlanId &&
          !item.isDeleted
        );

        return {
          subscriptionPlanId: plan.subscriptionPlanId,
          isIncluded: record?.isIncluded ?? false
        };
      })
    }));

    this.currentPage = 1;
    this.cdr.detectChanges();
  }

  // =====================================
  // GET SAVED ACCESS
  // =====================================

  isIncluded(
    row: ModulePlanRow,
    planId: number
  ): boolean {

    return row.planAccess.find(
      item => item.subscriptionPlanId === planId
    )?.isIncluded ?? false;
  }

  // =====================================
  // SAVE CHECKBOX CHANGE DIRECTLY
  // =====================================

  onPlanAccessChange(
    row: ModulePlanRow,
    planId: number,
    event: Event
  ): void {

    const checkbox = event.target as HTMLInputElement | null;

    if (!checkbox || this.isLoading || this.isSaving || this.showEditDialog) {
      if (checkbox) {
        checkbox.checked = this.isIncluded(row, planId);
      }
      return;
    }

    const checked = checkbox.checked;

    const access = row.planAccess.find(
      item => item.subscriptionPlanId === planId
    );

    const previousValue = access?.isIncluded ?? false;

    if (previousValue === checked) {
      return;
    }

    const existing = this.mappingRecords.find(record =>
      Number(record.moduleId) === row.moduleId &&
      Number(record.subscriptionPlanId) === planId &&
      !this.toBoolean(record.isDeleted, false)
    );

    // No database record exists and the user unchecked the box.
    if (!existing && !checked) {
      checkbox.checked = false;
      return;
    }

    // Update UI immediately. Roll back if API fails.
    if (access) {
      access.isIncluded = checked;
    } else {
      row.planAccess.push({
        subscriptionPlanId: planId,
        isIncluded: checked
      });
    }

    this.isSaving = true;
    this.actionError = '';
    this.successMessage = '';

    const rollback = (): void => {

      const currentAccess = row.planAccess.find(
        item => item.subscriptionPlanId === planId
      );

      if (currentAccess) {
        currentAccess.isIncluded = previousValue;
      } else {
        row.planAccess.push({
          subscriptionPlanId: planId,
          isIncluded: previousValue
        });
      }

      checkbox.checked = previousValue;
      this.cdr.detectChanges();
    };

    // CREATE NEW MAPPING
    if (!existing) {

      const payload: PlanModuleMappingCreate = {
        moduleId: row.moduleId,
        subscriptionPlanId: planId,
        isIncluded: checked
      };

      this.mappingService.create(payload).pipe(
        timeout(15000),
        finalize(() => {
          this.isSaving = false;
          this.cdr.detectChanges();
        })
      ).subscribe({

        next: response => {

          if (response?.success === false) {
            rollback();

            this.actionError =
              response.message || 'Unable to save module access.';

            return;
          }

          this.successMessage = 'Module access saved successfully.';
          this.loadInitialData(true);
        },

        error: error => {

          console.error('CREATE MAPPING ERROR:', error);

          rollback();

          this.actionError = this.getErrorMessage(
            error,
            'Unable to save module access.'
          );
        }
      });

      return;
    }

    // UPDATE EXISTING MAPPING
    const mappingId = Number(existing.planModuleMappingId);

    if (!mappingId || mappingId <= 0) {

      rollback();

      this.isSaving = false;

      this.actionError =
        'Invalid mapping ID. Please check the Mapping API response.';

      this.cdr.detectChanges();
      return;
    }

    const payload: PlanModuleMappingUpdate = {
      moduleId: row.moduleId,
      subscriptionPlanId: planId,
      isIncluded: checked,
      isActive: true
    };

    this.mappingService.update(mappingId, payload).pipe(
      timeout(15000),
      finalize(() => {
        this.isSaving = false;
        this.cdr.detectChanges();
      })
    ).subscribe({

      next: response => {

        if (response?.success === false) {

          rollback();

          this.actionError =
            response.message || 'Unable to update module access.';

          return;
        }

        this.successMessage = 'Module access updated successfully.';
        this.loadInitialData(true);
      },

      error: error => {

        console.error('UPDATE MAPPING ERROR:', error);

        rollback();

        this.actionError = this.getErrorMessage(
          error,
          'Unable to update module access.'
        );
      }
    });
  }

  // =====================================
  // OPEN EDIT DIALOG
  // =====================================

  openEditDialog(row: ModulePlanRow): void {

    if (this.isLoading || this.isSaving) {
      return;
    }

    this.selectedModule = row;

    this.dialogPlans = this.subscriptionPlans.map(plan => ({

      subscriptionPlanId: plan.subscriptionPlanId,

      planName: plan.planName,

      isIncluded: this.isIncluded(
        row,
        plan.subscriptionPlanId
      )

    }));

    this.actionError = '';
    this.successMessage = '';

    this.showEditDialog = true;
    this.cdr.detectChanges();
  }

  // =====================================
  // CLOSE EDIT DIALOG
  // =====================================

  closeEditDialog(): void {

    if (this.isSaving) {
      return;
    }

    this.showEditDialog = false;
    this.selectedModule = null;
    this.dialogPlans = [];

    this.cdr.detectChanges();
  }

  // =====================================
  // SAVE DIALOG CHANGES
  // =====================================

  saveDialogChanges(draftPlans: DialogPlan[]): void {

    if (
      this.isSaving ||
      !this.selectedModule
    ) {
      return;
    }

    const moduleId = this.selectedModule.moduleId;
    const requests: any[] = [];

    this.actionError = '';
    this.successMessage = '';

    for (const draft of draftPlans) {

      const existing = this.mappingRecords.find(record =>
        Number(record.moduleId) === moduleId &&
        Number(record.subscriptionPlanId) === draft.subscriptionPlanId &&
        !record.isDeleted
      );

      if (existing) {

        const oldValue = this.toBoolean(
          existing.isIncluded,
          false
        );

        if (oldValue !== draft.isIncluded) {

          const id = Number(existing.planModuleMappingId);

          if (!id || id <= 0) {

            this.actionError =
              'Invalid mapping ID. Please check the Mapping API response.';

            return;
          }

          const payload: PlanModuleMappingUpdate = {
            moduleId: moduleId,
            subscriptionPlanId: draft.subscriptionPlanId,
            isIncluded: draft.isIncluded,
            isActive: true
          };

          requests.push(
            this.mappingService.update(id, payload)
          );
        }

      } else if (draft.isIncluded) {

        const payload: PlanModuleMappingCreate = {
          moduleId: moduleId,
          subscriptionPlanId: draft.subscriptionPlanId,
          isIncluded: true
        };

        requests.push(
          this.mappingService.create(payload)
        );
      }
    }

    if (!requests.length) {

      this.showEditDialog = false;
      this.selectedModule = null;
      this.dialogPlans = [];

      this.successMessage =
        'No mapping changes to save.';

      return;
    }

    this.isSaving = true;

    forkJoin(requests).pipe(

      timeout(15000),

      finalize(() => {
        this.isSaving = false;
        this.cdr.detectChanges();
      })

    ).subscribe({

      next: responses => {

        const failed = responses.find(
          (response: any) =>
            response?.success === false
        );

        if (failed) {

          this.actionError =
            failed.message ||
            'Failed to save plan module mapping.';

          return;
        }

        this.showEditDialog = false;
        this.selectedModule = null;
        this.dialogPlans = [];

        this.successMessage =
          'Plan module mapping saved successfully.';

        this.loadInitialData(true);
      },

      error: error => {

        console.error(
          'PLAN MODULE MAPPING SAVE ERROR:',
          error
        );

        this.actionError = this.getErrorMessage(
          error,
          'Failed to save plan module mapping.'
        );
      }
    });
  }

  // =====================================
  // SEARCH AND PAGINATION
  // =====================================

  get filteredModules(): ModulePlanRow[] {

    const search = this.searchText.trim().toLowerCase();

    return this.modules.filter(item =>
      !search ||
      item.moduleName.toLowerCase().includes(search)
    );
  }

  onFiltersChanged(): void {
    this.currentPage = 1;
  }

  get pagedModules(): ModulePlanRow[] {

    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredModules.slice(
      start,
      start + this.pageSize
    );
  }

  get pageCount(): number {

    return Math.max(
      1,
      Math.ceil(this.filteredModules.length / this.pageSize)
    );
  }

  previousPage(): void {

    if (this.showEditDialog || this.isSaving) {
      return;
    }

    this.currentPage = Math.max(1, this.currentPage - 1);
  }

  nextPage(): void {

    if (this.showEditDialog || this.isSaving) {
      return;
    }

    this.currentPage = Math.min(this.pageCount, this.currentPage + 1);
  }

  refresh(): void {

    if (this.showEditDialog || this.isSaving) {
      return;
    }

    this.loadInitialData();
  }

  // =====================================
  // TRACK BY
  // =====================================

  trackByModuleId(
    _index: number,
    row: TenantModule
  ): number {
    return row.moduleId;
  }

  trackByPlanId(
    _index: number,
    plan: SubscriptionPlan
  ): number {
    return plan.subscriptionPlanId;
  }

  // =====================================
  // EXTRACT MAPPING DATA
  // =====================================

  private extractMappingData(
    response: any
  ): PlanModuleMapping[] {

    return this.extractData<any>(
      response,
      ['planModuleMappings', 'mappings']
    ).map(record => ({

      planModuleMappingId: Number(
        this.getValue(
          record,
          'planModuleMappingId',
          'PlanModuleMappingId',
          'id',
          'Id'
        ) ?? 0
      ),

      moduleId: Number(
        this.getValue(record, 'moduleId', 'ModuleId') ?? 0
      ),

      subscriptionPlanId: Number(
        this.getValue(
          record,
          'subscriptionPlanId',
          'SubscriptionPlanId'
        ) ?? 0
      ),

      isIncluded: this.toBoolean(
        this.getValue(record, 'isIncluded', 'IsIncluded'),
        false
      ),

      isActive: this.toBoolean(
        this.getValue(record, 'isActive', 'IsActive'),
        true
      ),

      isDeleted: this.toBoolean(
        this.getValue(record, 'isDeleted', 'IsDeleted'),
        false
      )

    } as PlanModuleMapping));
  }

  // =====================================
  // EXTRACT API RESPONSE
  // =====================================

  private extractData<T>(
    response: any,
    collectionKeys: string[] = []
  ): T[] {

    let result = response;

    const keys = [
      ...collectionKeys,
      'data',
      'result',
      'items',
      'records',
      'value',
      '$values'
    ];

    for (let i = 0; i < 8; i++) {

      if (Array.isArray(result)) {
        return result as T[];
      }

      if (!result || typeof result !== 'object') {
        return [];
      }

      const actual = Object.keys(result).find(
        key => keys.some(
          expected =>
            expected.toLowerCase() === key.toLowerCase()
        )
      );

      if (!actual || result[actual] == null) {
        return [];
      }

      result = result[actual];
    }

    return Array.isArray(result) ? result as T[] : [];
  }

  // =====================================
  // GET PROPERTY VALUE
  // =====================================

  private getValue(
    obj: any,
    ...names: string[]
  ): any {

    if (!obj || typeof obj !== 'object') {
      return undefined;
    }

    for (const name of names) {

      if (obj[name] !== undefined) {
        return obj[name];
      }

      const actual = Object.keys(obj).find(
        key => key.toLowerCase() === name.toLowerCase()
      );

      if (actual) {
        return obj[actual];
      }
    }

    return undefined;
  }

  // =====================================
  // BOOLEAN CONVERSION
  // =====================================

  private toBoolean(
    value: any,
    defaultValue: boolean
  ): boolean {

    if (value === null || value === undefined) {
      return defaultValue;
    }

    if (typeof value === 'boolean') {
      return value;
    }

    if (typeof value === 'number') {
      return value !== 0;
    }

    if (typeof value === 'string') {

      const normalized = value.trim().toLowerCase();

      if (['false', '0', 'no'].includes(normalized)) {
        return false;
      }

      if (['true', '1', 'yes'].includes(normalized)) {
        return true;
      }
    }

    return Boolean(value);
  }

  // =====================================
  // NORMALIZE PLAN NAME
  // =====================================

  private normalizePlanName(value: string): string {

    return String(value ?? '')
      .trim()
      .toUpperCase()
      .replace(/[\s_-]+/g, ' ');
  }

  // =====================================
  // ERROR MESSAGE
  // =====================================

  private getErrorMessage(
    error: unknown,
    fallback: string
  ): string {

    if (error instanceof TimeoutError) {
      return 'Request timed out. Please check whether the backend API is running.';
    }

    const httpError =
      error instanceof HttpErrorResponse
        ? error
        : null;

    const body = httpError?.error;

    if (body && typeof body === 'object') {

      const obj = body as Record<string, unknown>;

      const message =
        typeof obj['message'] === 'string'
          ? obj['message']
          : '';

      const errors = Array.isArray(obj['errors'])
        ? obj['errors'].filter(
            (item): item is string =>
              typeof item === 'string'
          )
        : [];

      if (errors.length || message) {
        return errors.join(' ') || message;
      }
    }

    switch (httpError?.status) {

      case 0:
        return 'Unable to connect to backend API. Check API URL, server and CORS settings.';

      case 400:
        return 'Invalid request. Please check the submitted data.';

      case 401:
        return 'Your session has expired. Please sign in again.';

      case 403:
        return 'You do not have permission to manage plan module mapping.';

      case 404:
        return 'Requested API endpoint was not found.';

      case 500:
        return 'Internal server error. Please try again later.';

      default:
        return httpError?.message ||
          (error instanceof Error ? error.message : fallback);
    }
  }
}