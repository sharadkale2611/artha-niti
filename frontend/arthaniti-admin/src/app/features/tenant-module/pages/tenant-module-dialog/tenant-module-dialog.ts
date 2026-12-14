
import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  OnInit,
  Output,
  inject
} from '@angular/core';
import { FormsModule } from '@angular/forms';

import { TenantModuleService } from '../../../../core/services/tenant-module.service';

import {
  TenantModule,
  TenantModuleCreateDto,
  TenantModuleUpdateDto
} from '../../../../core/models/tenant-module.model';

@Component({
  selector: 'app-tenant-module-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tenant-module-dialog.html',
  styleUrls: ['./tenant-module-dialog.css']
})
export class TenantModuleDialogComponent implements OnInit {

  private readonly moduleService = inject(TenantModuleService);

  @Input() module: TenantModule | null = null;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  moduleId: number | null = null;

  isEditMode = false;
  isSaving = false;
  isLoading = false;

  moduleName = '';
  isActive = true;

  errorMessage = '';

  // INITIALIZE DIALOG
  ngOnInit(): void {

    // Loading API call is not required
    this.isLoading = false;
    this.errorMessage = '';

    if (this.module) {

      // EDIT MODE
      this.moduleId = this.module.moduleId;
      this.isEditMode = true;

      // Use data received from Tenant Module List
      this.moduleName = this.module.moduleName ?? '';
      this.isActive = this.module.isActive;

    } else {

      // ADD MODE
      this.moduleId = null;
      this.isEditMode = false;

      this.moduleName = '';
      this.isActive = true;
    }
  }

  // SAVE / UPDATE MODULE
  saveModule(): void {

    this.errorMessage = '';

    const name = this.moduleName.trim();

    if (!name) {
      this.errorMessage = 'Please enter module name.';
      return;
    }

    if (this.isSaving) {
      return;
    }

    this.isSaving = true;

    if (this.isEditMode && this.moduleId !== null) {

      // UPDATE MODULE
      const dto: TenantModuleUpdateDto = {
        moduleName: name,
        isActive: this.isActive
      };

      this.moduleService.update(this.moduleId, dto).subscribe({

        next: () => {
          this.isSaving = false;
          this.saved.emit();
        },

        error: (error) => {

          console.error('Error updating module:', error);

          this.errorMessage =
            error?.error?.message ??
            'Failed to update module.';

          this.isSaving = false;
        }
      });

    } else {

      // CREATE MODULE
      const dto: TenantModuleCreateDto = {
        moduleName: name,
        isActive: this.isActive
      };

      this.moduleService.create(dto).subscribe({

        next: () => {
          this.isSaving = false;
          this.saved.emit();
        },

        error: (error) => {

          console.error('Error creating module:', error);

          this.errorMessage =
            error?.error?.message ??
            'Failed to add module.';

          this.isSaving = false;
        }
      });
    }
  }

  // CLOSE DIALOG
  closeDialog(): void {

    if (this.isSaving) {
      return;
    }

    this.closed.emit();
  }
}
