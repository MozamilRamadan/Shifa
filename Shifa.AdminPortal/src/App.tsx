
import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";

import { AuthProvider } from "./contexts/AuthContext";
import { useAuth } from "./contexts/useAuth";
import ProtectedRoute from "./components/auth/ProtectedRoute";

import Login from "./pages/auth/Login";
import Dashboard from "./pages/Dashboard";
import UsersManagement from "./pages/UsersManagement";
import DoctorsManagement from "./pages/DoctorsManagement";
import PatientsManagement from "./pages/PatientsManagement";
import PermissionsManagement from "./pages/PermissionsManagement";
import AuditLogsManagement from "./pages/AuditLogsManagement";
import AppointmentsManagement from "./pages/AppointmentsManagement";
import MedicalRecordsManagement from "./pages/MedicalRecordsManagement";

function AppRoutes() {
  const { isAuthenticated, isAdmin } = useAuth();

  return (
    <Routes>
      <Route
        path="/login"
        element={
          isAuthenticated && isAdmin
            ? <Navigate to="/" replace />
            : <Login />
        }
      />

      <Route element={<ProtectedRoute />}>
        <Route path="/" element={<Dashboard />} />
        <Route path="/users" element={<UsersManagement />} />
        <Route path="/doctors" element={<DoctorsManagement />} />
        <Route path="/patients" element={<PatientsManagement />} />
        <Route path="/permissions" element={<PermissionsManagement  />} />
        <Route path="/audit-logs" element={<AuditLogsManagement />} />
        <Route path="/appointments" element={<AppointmentsManagement />} />
        <Route path="/medical-records"element={<MedicalRecordsManagement />}/>
      </Route>

      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <AppRoutes />
      </AuthProvider>
    </BrowserRouter>
  );
}
