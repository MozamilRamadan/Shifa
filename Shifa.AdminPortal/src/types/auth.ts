
export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthenticationResponse {
  userId: number;
  email: string;
  firstName: string;
  lastName: string;
  roles: string[];
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken: string;
  refreshTokenExpiresAt: string;
}

export interface RefreshTokenRequest {
  refreshToken: string;
}

export interface LogoutRequest {
  refreshToken: string;
}
