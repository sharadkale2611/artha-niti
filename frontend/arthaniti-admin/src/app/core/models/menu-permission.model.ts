// CREATE DTO
export interface MenuPermissionCreateDto {
  menuId: number;
  permissionId: number;
  isActive: boolean;
}

// UPDATE DTO
export interface MenuPermissionUpdateDto {
  menuId: number;
  permissionId: number;
  isActive: boolean;
}

// RESPONSE DTO
export interface MenuPermissionResponseDto {
  menuPermissionId: number;

  menuId: number;
  permissionId: number;

  isActive: boolean;
  isDeleted: boolean;

  createdAt: string;
  createdBy: string | null;

  updatedAt: string | null;
  updatedBy: string | null;
}
