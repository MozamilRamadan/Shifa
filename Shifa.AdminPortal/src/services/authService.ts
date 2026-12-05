
import api from "./api";

import type {
  LoginRequest,
  AuthenticationResponse,
  RefreshTokenRequest,
  LogoutRequest,
} from "../types/auth";

const AUTH_ENDPOINT = "/Authentication";

export const authService = {
  async login(
    request: LoginRequest,
  ): Promise<AuthenticationResponse> {
    const response = await api.post<AuthenticationResponse>(
      `${AUTH_ENDPOINT}/login`,
      request,
    );

    return response.data;
  },

  async refresh(
    request: RefreshTokenRequest,
  ): Promise<AuthenticationResponse> {
    const response = await api.post<AuthenticationResponse>(
      `${AUTH_ENDPOINT}/refresh`,
      request,
    );

    return response.data;
  },

  async logout(request: LogoutRequest): Promise<void> {
    await api.post(`${AUTH_ENDPOINT}/logout`, request);
  },
};
