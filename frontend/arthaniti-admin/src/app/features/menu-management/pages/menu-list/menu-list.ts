import { HttpErrorResponse } from '@angular/common/http';
import {
  Component, OnInit, computed, inject, signal
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { finalize } from 'rxjs';

import { MenuService } from '../../../../core/services/menu.service';

import {
  MenuResponseDto,
  MenuScope,
  MenuType,
  MenuLocation
} from '../../../../core/models/menu.model';

import { MenuDialog } from '../menu-dialog/menu-dialog';

interface MenuRow {
  menu: MenuResponseDto;
  depth: number;
}

@Component({
  selector: 'app-menu-list',
  standalone: true,
  imports: [FormsModule, MatDialogModule, RouterLink],
  templateUrl: './menu-list.html',
  styleUrl: './menu-list.css'
})
export class MenuList implements OnInit {

  private readonly service = inject(MenuService);
  private readonly dialog = inject(MatDialog);

  readonly menus = signal<MenuResponseDto[]>([]);
  readonly loading = signal(false);
  readonly openingId = signal<number | null>(null);
  readonly pendingDeletes = signal(new Set<number>());

  readonly search = signal('');
  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  readonly menuRows = computed<MenuRow[]>(() => {

    const menus = [...this.menus()].sort((a, b) =>
      a.displayOrder - b.displayOrder ||
      a.menuId - b.menuId
    );

    const rows: MenuRow[] = [];
    const visited = new Set<number>();

    const visit = (menu: MenuResponseDto, depth: number) => {

      if (visited.has(menu.menuId)) return;

      visited.add(menu.menuId);
      rows.push({ menu, depth });

      menus
        .filter(x => x.parentMenuId === menu.menuId)
        .forEach(child => visit(child, depth + 1));
    };

    menus
      .filter(x => x.parentMenuId === null)
      .forEach(menu => visit(menu, 0));

    // Keep orphan or invalid hierarchy records visible.
    menus
      .filter(x => !visited.has(x.menuId))
      .forEach(menu => visit(menu, 0));

    return rows;
  });

  readonly filteredMenus = computed(() => {

    const query = this.search().trim().toLowerCase();

    return this.menuRows().filter(({ menu }) =>
      `${menu.name}
       ${menu.code}
       ${menu.moduleCode}
       ${menu.route ?? ''}
       ${this.parentName(menu)}
       ${this.scopeName(menu.menuScope)}
       ${this.typeName(menu.menuType)}
       ${this.locationName(menu.menuLocation)}
       ${menu.isActive ? 'active' : 'inactive'}`
        .toLowerCase()
        .includes(query)
    );
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {

    this.loading.set(true);
    this.errorMessage.set('');

    this.service.getAll()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: menus => this.menus.set(menus),
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to load menus.')
        )
      });
  }

  openCreate(): void {
    this.openDialog(null);
  }

  openEdit(menu: MenuResponseDto): void {

    if (menu.isSystemMenu || this.openingId() !== null) {
      return;
    }

    this.openingId.set(menu.menuId);
    this.errorMessage.set('');

    this.service.getById(menu.menuId)
      .pipe(finalize(() => this.openingId.set(null)))
      .subscribe({
        next: record => this.openDialog(record),
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to load menu.')
        )
      });
  }

  remove(menu: MenuResponseDto): void {

    if (
      menu.isSystemMenu ||
      this.pendingDeletes().has(menu.menuId)
    ) return;

    if (this.menus().some(x => x.parentMenuId === menu.menuId)) {
      this.errorMessage.set(
        'Cannot delete a menu that contains child menus.'
      );
      return;
    }

    if (!window.confirm(`Are you sure you want to delete "${menu.name}"?`)) {
      return;
    }

    this.pendingDeletes.set(
      new Set([...this.pendingDeletes(), menu.menuId])
    );

    this.errorMessage.set('');

    this.service.delete(menu.menuId)
      .pipe(finalize(() => {
        const remaining = new Set(this.pendingDeletes());
        remaining.delete(menu.menuId);
        this.pendingDeletes.set(remaining);
      }))
      .subscribe({
        next: response => {
          this.successMessage.set(
            response.message || 'Menu deleted successfully.'
          );
          this.load();
        },
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to delete menu.')
        )
      });
  }

  parentName(menu: MenuResponseDto): string {

    if (menu.parentMenuId === null) return 'Root Menu';

    return this.menus().find(
      x => x.menuId === menu.parentMenuId
    )?.name ?? `Menu #${menu.parentMenuId}`;
  }

  scopeName(scope: MenuScope): string {
    return MenuScope[scope] ?? 'Unknown';
  }

  typeName(type: MenuType): string {
    switch (type) {
      case MenuType.Group: return 'Group';
      case MenuType.InternalLink: return 'Internal Link';
      case MenuType.ExternalLink: return 'External Link';
      default: return 'Unknown';
    }
  }

  locationName(location: MenuLocation): string {
    switch (location) {
      case MenuLocation.Sidebar: return 'Sidebar';
      case MenuLocation.TopNavigation: return 'Top Navigation';
      case MenuLocation.ProfileMenu: return 'Profile Menu';
      default: return 'Unknown';
    }
  }

  private openDialog(record: MenuResponseDto | null): void {

    this.dialog.open(MenuDialog, {
      width: '760px',
      maxWidth: '95vw',
      maxHeight: '90vh',
      disableClose: true,
      data: {
        record,
        menus: this.menus()
      }
    }).afterClosed().subscribe(result => {

      if (!result?.saved) return;

      this.successMessage.set(
        result.created
          ? 'Menu created successfully.'
          : 'Menu updated successfully.'
      );

      this.load();
    });
  }

  private describeError(error: unknown, fallback: string): string {

    if (error instanceof HttpErrorResponse) {
      return error.error?.message || error.message || fallback;
    }

    return error instanceof Error ? error.message : fallback;
  }
}