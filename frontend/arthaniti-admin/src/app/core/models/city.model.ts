export interface CityCreateDto {
  stateId: number;
  cityName: string;
  isActive: boolean;
}

export interface CityUpdateDto {
  stateId: number;
  cityName: string;
  isActive: boolean;
}

export interface CityResponseDto {
  cityId: number;
  stateId: number;
  stateName: string;
  cityName: string;
  isActive: boolean;
  isDeleted: boolean;

  createdAt: string;
  createdBy: string | null;

  updatedAt: string | null;
  updatedBy: string | null;
}