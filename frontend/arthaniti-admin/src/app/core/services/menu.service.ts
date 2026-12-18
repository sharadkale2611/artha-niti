import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  MenuCreateDto,
  MenuUpdateDto,
  MenuResponseDto,
  MenuTreeNode,
  MenuType,
} from '../models/menu.model';

@Injectable({
  providedIn: 'root',
})
export class MenuService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    environment.apiUrl.replace(/\/+$/, '');

  private readonly menuUrl =
    `${this.apiUrl}/Menus`;

  // GET ALL MENUS
  getAll(): Observable<MenuResponseDto[]> {
    return this.http.get<MenuResponseDto[]>(
      this.menuUrl
    );
  }

  // GET MENU BY ID
  getById(id: number): Observable<MenuResponseDto> {
    return this.http.get<MenuResponseDto>(
      `${this.menuUrl}/${id}`
    );
  }

  // CREATE MENU
  create(dto: MenuCreateDto): Observable<MenuResponseDto> {
    return this.http.post<MenuResponseDto>(
      this.menuUrl,
      dto
    );
  }

  // UPDATE MENU
  update(
    id: number,
    dto: MenuUpdateDto
  ): Observable<MenuResponseDto> {
    return this.http.put<MenuResponseDto>(
      `${this.menuUrl}/${id}`,
      dto
    );
  }

  // DELETE MENU
  delete(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.menuUrl}/${id}`
    );
  }

  // GET ACTIVE PARENT MENUS
  getParentMenus(): Observable<MenuResponseDto[]> {
    return this.getAll().pipe(
      map(menus =>
        menus
          .filter(menu =>
            menu.menuType === MenuType.Group &&
            menu.isActive
          )
          .sort((a, b) =>
            a.displayOrder - b.displayOrder ||
            a.menuId - b.menuId
          )
      )
    );
  }

  // GET MENU TREE
  getMenuTree(): Observable<MenuTreeNode[]> {
    return this.getAll().pipe(
      map(menus => this.buildMenuTree(menus))
    );
  }

  // BUILD PARENT-CHILD HIERARCHY
  buildMenuTree(
    menus: MenuResponseDto[]
  ): MenuTreeNode[] {

    const build = (
      parentId: number | null,
      ancestors: Set<number>
    ): MenuTreeNode[] => {

      return menus
        .filter(menu =>
          menu.parentMenuId === parentId &&
          !ancestors.has(menu.menuId)
        )
        .sort((a, b) =>
          a.displayOrder - b.displayOrder ||
          a.menuId - b.menuId
        )
        .map(menu => {

          const visited = new Set(ancestors);
          visited.add(menu.menuId);

          return {
            ...menu,
            children: build(menu.menuId, visited),
          };

        });
    };

    return build(null, new Set<number>());
  }
}