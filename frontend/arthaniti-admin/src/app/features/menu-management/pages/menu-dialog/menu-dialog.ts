import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef
} from '@angular/material/dialog';

import { finalize } from 'rxjs';

import {
  MenuCreateDto,
  MenuUpdateDto,
  MenuResponseDto,
  MenuScope,
  MenuType,
  MenuLocation
} from '../../../../core/models/menu.model';

import { MenuService } from '../../../../core/services/menu.service';

interface MenuDialogData {
  record: MenuResponseDto | null;
  menus: MenuResponseDto[];
}

@Component({
  selector: 'app-menu-dialog',
  standalone: true,
  imports: [FormsModule, MatDialogModule],
  templateUrl: './menu-dialog.html',
  styleUrl: './menu-dialog.css'
})
export class MenuDialog {

  private readonly service = inject(MenuService);
  private readonly dialogRef = inject(MatDialogRef<MenuDialog>);
  private readonly data = inject<MenuDialogData>(MAT_DIALOG_DATA);

  readonly MenuScope = MenuScope;
  readonly MenuType = MenuType;
  readonly MenuLocation = MenuLocation;

  readonly saving = signal(false);
  readonly errorMessage = signal('');

  readonly form: MenuCreateDto = {
    parentMenuId: this.data.record?.parentMenuId ?? null,
    code: this.data.record?.code ?? '',
    name: this.data.record?.name ?? '',
    description: this.data.record?.description ?? '',
    route: this.data.record?.route ?? '',
    icon: this.data.record?.icon ?? '',
    moduleCode: this.data.record?.moduleCode ?? '',
    pluginCode: this.data.record?.pluginCode ?? '',
    menuScope: this.data.record?.menuScope ?? MenuScope.Tenant,
    menuType: this.data.record?.menuType ?? MenuType.InternalLink,
    menuLocation: this.data.record?.menuLocation ?? MenuLocation.Sidebar,
    displayOrder: this.data.record?.displayOrder ?? 0,
    isVisible: this.data.record?.isVisible ?? true,
    isSystemMenu: this.data.record?.isSystemMenu ?? false,
    isActive: this.data.record?.isActive ?? true
  };

  get isEditing(): boolean {
    return this.data.record !== null;
  }

  get title(): string {
    return this.isEditing ? 'Edit Menu' : 'Add Menu';
  }

  get hasChildren(): boolean {
    return this.isEditing && this.data.menus.some(
      menu => menu.parentMenuId === this.data.record?.menuId
    );
  }

  get parentMenus(): MenuResponseDto[] {

    return this.data.menus
      .filter(menu =>
        menu.menuType === MenuType.Group &&
        menu.isActive &&
        menu.menuScope === this.form.menuScope &&
        menu.menuLocation === this.form.menuLocation &&
        menu.menuId !== this.data.record?.menuId &&
        !this.wouldCreateCycle(menu.menuId)
      )
      .sort((a, b) =>
        a.displayOrder - b.displayOrder ||
        a.menuId - b.menuId
      );
  }

  onScopeChange(scope: MenuScope): void {
    this.form.menuScope = scope;
    this.validateSelectedParent();
  }

  onLocationChange(location: MenuLocation): void {
    this.form.menuLocation = location;
    this.validateSelectedParent();
  }

  onTypeChange(type: MenuType): void {

    this.form.menuType = type;

    if (type === MenuType.Group) {
      this.form.route = null;
    }
  }

  private validateSelectedParent(): void {

    if (!this.parentMenus.some(
      menu => menu.menuId === this.form.parentMenuId
    )) {
      this.form.parentMenuId = null;
    }
  }

  get validationError(): string {

    if (!this.form.name.trim()) {
      return 'Menu name is required.';
    }

    if (!this.form.code.trim()) {
      return 'Menu code is required.';
    }

    if (!this.form.moduleCode.trim()) {
      return 'Module code is required.';
    }

    if (
      this.form.name.length > 150 ||
      this.form.code.length > 150 ||
      this.form.moduleCode.length > 100 ||
      (this.form.description?.length ?? 0) > 500 ||
      (this.form.route?.length ?? 0) > 500 ||
      (this.form.icon?.length ?? 0) > 100 ||
      (this.form.pluginCode?.length ?? 0) > 100
    ) {
      return 'One or more fields exceed their maximum length.';
    }

    if (
      !Number.isInteger(this.form.displayOrder) ||
      this.form.displayOrder < 0 ||
      this.form.displayOrder > 2147483647
    ) {
      return 'Enter a valid display order.';
    }

    if (
      this.form.parentMenuId != null &&
      !this.parentMenus.some(
        menu => menu.menuId === this.form.parentMenuId
      )
    ) {
      return 'Please select a valid parent menu.';
    }

    const route = this.form.route?.trim() ?? '';

    if (this.form.menuType === MenuType.InternalLink) {

      if (!route.startsWith('/') || route.startsWith('//')) {
        return 'Internal route must start with a single /.';
      }
    }

    if (this.form.menuType === MenuType.ExternalLink) {

      try {
        const url = new URL(route);

        if (!['http:', 'https:'].includes(url.protocol)) {
          return 'External URL must use HTTP or HTTPS.';
        }
      } catch {
        return 'Enter a valid external URL.';
      }
    }

    if (
      this.data.menus.some(menu =>
        menu.menuId !== this.data.record?.menuId &&
        menu.code.toLowerCase() === this.form.code.trim().toLowerCase()
      )
    ) {
      return 'Menu code already exists.';
    }

    if (this.hasChildren && this.form.menuType !== MenuType.Group) {
      return 'A menu with children must remain a Group.';
    }

    return '';
  }

  get isValid(): boolean {
    return !this.validationError;
  }

  save(): void {

    if (!this.isValid || this.saving()) return;

    const dto: MenuCreateDto = {
      ...this.form,
      parentMenuId: this.form.parentMenuId ?? null,
      name: this.form.name.trim(),
      code: this.form.code.trim(),
      moduleCode: this.form.moduleCode.trim(),
      description: this.form.description?.trim() || null,
      pluginCode: this.form.pluginCode?.trim() || null,
      route: this.form.menuType === MenuType.Group
        ? null
        : this.form.route?.trim() || null,
      icon: this.form.icon?.trim() || null
    };

    const { isSystemMenu, ...updateFields } = dto;
    const updateDto: MenuUpdateDto = updateFields;

    this.errorMessage.set('');
    this.saving.set(true);

    const request = this.data.record
      ? this.service.update(this.data.record.menuId, updateDto)
      : this.service.create({ ...updateDto, isSystemMenu });

    request.pipe(
      finalize(() => this.saving.set(false))
    ).subscribe({
      next: () => this.dialogRef.close({
        saved: true,
        created: !this.isEditing
      }),
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(
          error.error?.message ||
          error.message ||
          'Unable to save menu.'
        );
      }
    });
  }

  cancel(): void {
    if (!this.saving()) {
      this.dialogRef.close(false);
    }
  }

  private wouldCreateCycle(parentId: number): boolean {

    const editingId = this.data.record?.menuId;
    const visited = new Set<number>();

    let currentId: number | null = parentId;

    while (currentId !== null) {

      if (currentId === editingId || visited.has(currentId)) {
        return true;
      }

      visited.add(currentId);

      currentId = this.data.menus.find(
        menu => menu.menuId === currentId
      )?.parentMenuId ?? null;
    }

    return false;
  }
}