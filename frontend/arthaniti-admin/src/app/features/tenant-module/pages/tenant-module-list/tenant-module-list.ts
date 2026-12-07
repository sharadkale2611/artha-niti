
import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  OnInit,
  inject
} from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';

import { TenantModuleService } from '../../../../core/services/tenant-module.service';
import { TenantModule } from '../../../../core/models/tenant-module.model';
import { TenantModuleDialogComponent } from '../tenant-module-dialog/tenant-module-dialog';

@Component({
  selector: 'app-tenant-module-list',
  standalone: true,
  imports: [CommonModule, TenantModuleDialogComponent],
  templateUrl: './tenant-module-list.html',
  styleUrls: ['./tenant-module-list.css']
})
export class TenantModuleListComponent implements OnInit {

  private readonly moduleService = inject(TenantModuleService);
  private readonly cdr = inject(ChangeDetectorRef);

  modules: TenantModule[] = [];
  filteredModules: TenantModule[] = [];

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  searchText = '';
  currentPage = 1;
  pageSize = 10;

  // DIALOG
  showDialog = false;
  selectedModule: TenantModule | null = null;

  ngOnInit(): void {
    this.loadModules();
  }

  // LOAD MODULES
  loadModules(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.moduleService.getAll().subscribe({
      next: (response: TenantModule[]) => {

        this.modules = (response ?? []).filter(
          (module: TenantModule) => !module.isDeleted
        );

        this.applySearch();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {

        console.error('Loading Error:', error);

        this.errorMessage =
          error.error?.message ?? 'Unable to load tenant modules.';

        this.modules = [];
        this.filteredModules = [];
        this.isLoading = false;

        this.cdr.detectChanges();
      }
    });
  }

  // SEARCH
  applySearch(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredModules = this.modules.filter(
      (module: TenantModule) => {
        return (
          (module.moduleName ?? '').toLowerCase().includes(search) ||
          module.tenantId.toString().includes(search) ||
          module.moduleId.toString().includes(search)
        );
      }
    );

    this.currentPage = 1;
  }

  onSearchChange(value: string): void {
    this.searchText = value;
    this.applySearch();
  }

  // PAGINATION
  get totalPages(): number {
    return Math.ceil(this.filteredModules.length / this.pageSize);
  }

  get paginatedModules(): TenantModule[] {
    const startIndex = (this.currentPage - 1) * this.pageSize;

    return this.filteredModules.slice(
      startIndex,
      startIndex + this.pageSize
    );
  }

  get startRecord(): number {
    return this.filteredModules.length === 0
      ? 0
      : (this.currentPage - 1) * this.pageSize + 1;
  }

  get endRecord(): number {
    return Math.min(
      this.currentPage * this.pageSize,
      this.filteredModules.length
    );
  }

  changePage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
    }
  }

  // OPEN ADD DIALOG
  addModule(): void {
    this.selectedModule = null;
    this.errorMessage = '';
    this.successMessage = '';
    this.showDialog = true;
  }

  // OPEN EDIT DIALOG
  editModule(module: TenantModule): void {
    // Pass selected module directly to dialog
    this.selectedModule = { ...module };

    this.errorMessage = '';
    this.successMessage = '';
    this.showDialog = true;
  }

  // CLOSE DIALOG
  closeDialog(): void {
    this.showDialog = false;
    this.selectedModule = null;
  }

  // AFTER SUCCESSFUL SAVE / UPDATE
  onModuleSaved(): void {
    const wasEdit = this.selectedModule !== null;

    this.closeDialog();

    this.successMessage = wasEdit
      ? 'Tenant module updated successfully.'
      : 'Tenant module added successfully.';

    this.loadModules();
  }

  // UPDATE STATUS
  toggleStatus(module: TenantModule): void {
    const newStatus = !module.isActive;

    this.successMessage = '';
    this.errorMessage = '';

    this.moduleService.updateTenantModuleStatus(
      module.tenantId,
      module.moduleId,
      newStatus
    ).subscribe({
      next: (success: boolean) => {

        if (success) {
          module.isActive = newStatus;
          this.successMessage =
            'Tenant module status updated successfully.';
        } else {
          this.errorMessage =
            'Unable to update tenant module status.';
        }

        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {

        console.error('Status Update Error:', error);

        this.errorMessage =
          error.error?.message ??
          'Failed to update module status.';

        this.cdr.detectChanges();
      }
    });
  }

  // DELETE MODULE
  deleteModule(module: TenantModule): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete "${module.moduleName}"?`
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.moduleService.delete(module.moduleId).subscribe({
      next: (success: boolean) => {

        if (success) {
          this.successMessage =
            'Tenant module deleted successfully.';

          this.loadModules();
        } else {
          this.errorMessage =
            'Unable to delete tenant module.';
        }

        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {

        console.error('Delete Error:', error);

        this.errorMessage =
          error.error?.message ??
          'Failed to delete tenant module.';

        this.cdr.detectChanges();
      }
    });
  }

  // REFRESH
  refresh(): void {
    this.searchText = '';
    this.currentPage = 1;
    this.loadModules();
  }
}
