export interface StateCreateDto {
  stateName: string;
  code: string;
  isActive: boolean;
}

export interface StateUpdateDto {
  stateName: string;
  code: string;
  isActive: boolean;
}

export interface StateResponseDto {
  stateId: number;
  stateName: string;
  code: string;
  isActive: boolean;
  isDeleted: boolean;

  createdAt: string;
  createdBy: string | null;

  updatedAt: string | null;
  updatedBy: string | null;
}