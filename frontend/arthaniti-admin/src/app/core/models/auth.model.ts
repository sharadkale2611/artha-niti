export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  refreshToken: string;
  userId: string;
  email: string;
  fullName: string;
  tenantId: number;
  roles: string[];
}

export interface AuthApiResponse {
  success: boolean;
  message: string;
  data: AuthResponse;
}

export type StoredUser = Omit<AuthResponse, 'token' | 'refreshToken'>;