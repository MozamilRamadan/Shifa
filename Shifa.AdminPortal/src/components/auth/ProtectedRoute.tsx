
import { Navigate, Outlet } from "react-router-dom";
import { useAuth } from "../../contexts/useAuth";

export default function ProtectedRoute() {
  const { isAuthenticated, isAdmin } = useAuth();

  if (!isAuthenticated || !isAdmin) {
    return <Navigate to="/login" replace />;
  }

  return <Outlet />;
}
