
import { createContext } from "react";
import type {
  AuthenticationResponse,
  LoginRequest,
} from "../types/auth";

export type AuthContextType = {
  user: AuthenticationResponse | null;
  isAuthenticated: boolean;
  isAdmin: boolean;
  login: (credentials: LoginRequest) => Promise<void>;
  logout: () => Promise<void>;
};

export const AuthContext = createContext<AuthContextType | undefined>(
  undefined
);
