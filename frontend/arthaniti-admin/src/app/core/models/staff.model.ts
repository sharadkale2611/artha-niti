
export interface StaffCreateDto {
  employeeCode?: string;
  firstName: string;
  lastName: string;
  email: string;
  mobile: string;
  gender?: string | null;
  dateOfBirth?: string | null;
  dateOfJoining: string;
  employmentType?: string | null;
  address?: string | null;
  profilePhoto?: string | null;
}

export interface StaffUpdateDto {
  employeeCode: string;
  firstName: string;
  lastName: string;
  email: string;
  mobile: string;
  gender?: string | null;
  dateOfBirth?: string | null;
  dateOfJoining: string;
  employmentType?: string | null;
  address?: string | null;
  profilePhoto?: string | null;
  isActive: boolean;
}

export interface StaffResponseDto {
  staffId: number;

   userId: string | null;
  employeeCode: string;
  firstName: string;
  lastName: string;
  email: string;
  mobile: string;
  gender?: string | null;
  dateOfBirth?: string | null;
  dateOfJoining: string;
  employmentType?: string | null;
  address?: string | null;
  profilePhoto?: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy?: string | null;
  updatedAt?: string | null;
  updatedBy?: string | null;
}
