import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { finalize, forkJoin } from 'rxjs';

import { MenuService } from '../../../../core/services/menu.service';

import {
  MenuPermissionService
} from '../../../../core/services/menu-permission.service';

import type {
  MenuResponseDto
} from '../../../../core/models/menu.model';

import type {
  MenuPermissionResponseDto
} from '../../../../core/models/menu-permission.model';

@Component({
  selector: 'app-menu-permissions',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './menu-permissions.html',
  styleUrls: [
    '../menu-list/menu-list.css',
    './menu-permissions.css'
  ]
})
export class MenuPermissions implements OnInit {

  private readonly route = inject(ActivatedRoute);
  private readonly menuService = inject(MenuService);
  private readonly service = inject(MenuPermissionService);

  readonly menuId = Number(
    this.route.snapshot.paramMap.get('menuId')
  );

  readonly menu = signal<MenuResponseDto | null>(null);

  readonly assignments = signal<MenuPermissionResponseDto[]>([]);

  readonly permissionId = signal<number | null>(null);
  readonly isActive = signal(true);

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  ngOnInit(): void {
    this.load();
  }

  load(): void {

    if (!Number.isSafeInteger(this.menuId) || this.menuId <= 0) {
      this.errorMessage.set('Invalid menu ID.');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    forkJoin({
      menu: this.menuService.getById(this.menuId),
      assignments: this.service.getByMenuId(this.menuId)
    })
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: result => {
          this.menu.set(result.menu);
          this.assignments.set(result.assignments);
        },
        error: error => this.showError(error)
      });
  }

  get canAssign(): boolean {

    const id = this.permissionId();

    return !!this.menu() &&
      id !== null &&
      Number.isInteger(id) &&
      id > 0 &&
      id <= 2147483647 &&
      !this.loading() &&
      !this.saving();
  }

  assign(): void {

    if (!this.canAssign) return;

    const permissionId = this.permissionId()!;

    if (this.assignments().some(x =>
      x.permissionId === permissionId
    )) {
      this.errorMessage.set(
        'This permission is already assigned to the menu.'
      );
      return;
    }

    this.saving.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.service.create({
      menuId: this.menuId,
      permissionId,
      isActive: this.isActive()
    })
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: record => {
          this.assignments.update(items => [...items, record]);
          this.permissionId.set(null);
          this.isActive.set(true);
          this.successMessage.set(
            'Permission assigned successfully.'
          );
        },
        error: error => this.showError(error)
      });
  }

  toggleStatus(assignment: MenuPermissionResponseDto): void {

    if (this.saving() || this.loading()) return;

    this.errorMessage.set('');
    this.successMessage.set('');
    this.saving.set(true);

    this.service.updateStatus(
      assignment,
      !assignment.isActive
    )
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: updated => {

          this.assignments.update(items =>
            items.map(item =>
              item.menuPermissionId === updated.menuPermissionId
                ? updated
                : item
            )
          );

          this.successMessage.set('Permission status updated.');
        },
        error: error => this.showError(error)
      });
  }

  remove(assignment: MenuPermissionResponseDto): void {

    if (this.saving() || this.loading()) return;

    if (!window.confirm('Remove this permission from the menu?')) {
      return;
    }

    this.errorMessage.set('');
    this.successMessage.set('');
    this.saving.set(true);

    this.service.delete(assignment.menuPermissionId)
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: deleted => {

          if (!deleted) {
            this.errorMessage.set('Unable to remove permission.');
            return;
          }

          this.assignments.update(items =>
            items.filter(item =>
              item.menuPermissionId !== assignment.menuPermissionId
            )
          );

          this.successMessage.set('Permission removed successfully.');
        },
        error: error => this.showError(error)
      });
  }

  private showError(error: unknown): void {

    this.errorMessage.set(
      error instanceof HttpErrorResponse
        ? error.error?.message || error.message
        : error instanceof Error
          ? error.message
          : 'Unable to process menu permissions.'
    );
  }
}