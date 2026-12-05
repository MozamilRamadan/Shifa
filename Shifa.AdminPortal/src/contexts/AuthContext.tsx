
import {
  createContext,
  useState,
  type ReactNode,
} from "react";

import { authService } from "../services/authService";
import type {
  AuthenticationResponse,
  LoginRequest,
} from "../types/auth";

type AuthContextType = {
  user: AuthenticationResponse | null;
  isAuthenticated: boolean;
  isAdmin: boolean;
  login: (credentials: LoginRequest) => Promise<void>;
  logout: () => Promise<void>;
};

export const AuthContext = createContext<AuthContextType | undefined>(
  undefined
);

const STORAGE_KEY = "shifa.auth";

function getStoredUser(): AuthenticationResponse | null {
  try {
    const stored = sessionStorage.getItem(STORAGE_KEY);
    return stored ? JSON.parse(stored) as AuthenticationResponse : null;
  } catch {
    sessionStorage.removeItem(STORAGE_KEY);
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthenticationResponse | null>(
    getStoredUser
  );

  const isAuthenticated = Boolean(user?.accessToken);

  const isAdmin = Boolean(
    user?.roles.some((role) => role.toLowerCase() === "admin")
  );

  async function login(credentials: LoginRequest): Promise<void> {
    const result = await authService.login(credentials);

    if (!result.accessToken || !result.refreshToken) {
      throw new Error(
        "The server returned an invalid authentication response."
      );
    }

    if (!result.roles.some((role) => role.toLowerCase() === "admin")) {
      throw new Error(
        "Access denied. An administrator account is required."
      );
    }

    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(result));
    setUser(result);
  }

  async function logout(): Promise<void> {
    const refreshToken = user?.refreshToken;

    sessionStorage.removeItem(STORAGE_KEY);
    setUser(null);

    if (refreshToken) {
      try {
        await authService.logout({ refreshToken });
      } catch {
        // The local session is cleared even if the server logout fails.
      }
    }
  }

  return (
    <AuthContext.Provider
      value={{ user, isAuthenticated, isAdmin, login, logout }}
    >
      {children}
    </AuthContext.Provider>
  );
}
