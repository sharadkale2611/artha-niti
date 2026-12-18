// ==============================
// MENU ENUMS
// ==============================

export enum MenuScope {
  Platform = 1,
  Tenant = 2
}

export enum MenuType {
  Group = 1,
  InternalLink = 2,
  ExternalLink = 3
}

export enum MenuLocation {
  Sidebar = 1,
  TopNavigation = 2,
  ProfileMenu = 3
}

// ==============================
// CREATE DTO
// ==============================

export interface MenuCreateDto {
  parentMenuId?: number | null;

  code: string;
  name: string;
  description?: string | null;

  route?: string | null;
  icon?: string | null;

  moduleCode: string;
  pluginCode?: string | null;

  menuScope: MenuScope;
  menuType: MenuType;
  menuLocation: MenuLocation;

  displayOrder: number;

  isVisible: boolean;
  isSystemMenu: boolean;
  isActive: boolean;
}

// ==============================
// UPDATE DTO
// ==============================

export interface MenuUpdateDto {
  parentMenuId?: number | null;

  code: string;
  name: string;
  description?: string | null;

  route?: string | null;
  icon?: string | null;

  moduleCode: string;
  pluginCode?: string | null;

  menuScope: MenuScope;
  menuType: MenuType;
  menuLocation: MenuLocation;

  displayOrder: number;

  isVisible: boolean;
  isActive: boolean;
}

// ==============================
// RESPONSE DTO
// ==============================

export interface MenuResponseDto {
  menuId: number;
  parentMenuId: number | null;

  code: string;
  name: string;
  description: string | null;

  route: string | null;
  icon: string | null;

  moduleCode: string;
  pluginCode: string | null;

  menuScope: MenuScope;
  menuType: MenuType;
  menuLocation: MenuLocation;

  displayOrder: number;

  isVisible: boolean;
  isSystemMenu: boolean;
  isActive: boolean;

  createdAt: string;
  createdBy: string | null;

  updatedAt: string | null;
  updatedBy: string | null;
}

// ==============================
// FRONTEND MENU TREE
// ==============================

export interface MenuTreeNode extends MenuResponseDto {
  children: MenuTreeNode[];
}