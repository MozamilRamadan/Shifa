
import { useEffect, useState } from "react";
import {
  Cell,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
} from "recharts";

import { adminService } from "../../services/adminService";
import type { AdminDashboard } from "../../types/admin";

const COLORS = {
  patients: "#2476E8",
  doctors: "#18A77B",
  admins: "#9563DD",
};

export default function RoleDistribution() {
  const [dashboard, setDashboard] = useState<AdminDashboard | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let isMounted = true;

    async function loadDashboard() {
      try {
        const data = await adminService.getDashboard();

        if (isMounted) {
          setDashboard(data);
        }
      } catch {
        if (isMounted) {
          setError("Unable to load role distribution.");
        }
      } finally {
        if (isMounted) {
          setLoading(false);
        }
      }
    }

    void loadDashboard();

    return () => {
      isMounted = false;
    };
  }, []);

  const roles = dashboard
    ? [
        {
          name: "Patients",
          value: dashboard.totalPatients,
          color: COLORS.patients,
        },
        {
          name: "Doctors",
          value: dashboard.totalDoctors,
          color: COLORS.doctors,
        },
        {
          name: "Admins",
          value: Math.max(
            0,
            dashboard.totalUsers -
              dashboard.totalPatients -
              dashboard.totalDoctors,
          ),
          color: COLORS.admins,
        },
      ]
    : [];

  const totalUsers = dashboard?.totalUsers ?? 0;

  const roleData = roles.map((role) => ({
    ...role,
    percentage:
      totalUsers > 0
        ? Number(((role.value / totalUsers) * 100).toFixed(1))
        : 0,
  }));

  return (
    <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <h3 className="text-lg font-bold text-[#101B38]">
        Role Distribution
      </h3>

      {loading ? (
        <p className="py-20 text-center text-sm text-slate-500">
          Loading role distribution...
        </p>
      ) : error ? (
        <p role="alert" className="py-20 text-center text-sm text-red-600">
          {error}
        </p>
      ) : (
        <div className="mt-5 grid grid-cols-1 items-center gap-4 sm:grid-cols-2">
          <div className="relative h-[220px]">
            <ResponsiveContainer width="100%" height="100%">
              <PieChart>
                <Pie
                  data={roleData}
                  dataKey="value"
                  nameKey="name"
                  cx="50%"
                  cy="50%"
                  innerRadius={62}
                  outerRadius={91}
                  paddingAngle={2}
                  stroke="none"
                >
                  {roleData.map((role) => (
                    <Cell key={role.name} fill={role.color} />
                  ))}
                </Pie>
                <Tooltip
                  formatter={(value) => [
                    value,
                    "Users",
                  ]}
                />
              </PieChart>
            </ResponsiveContainer>

            <div className="pointer-events-none absolute inset-0 flex flex-col items-center justify-center">
              <span className="text-2xl font-bold text-[#101B38]">
                {totalUsers.toLocaleString()}
              </span>
              <span className="text-xs text-slate-500">
                Total Users
              </span>
            </div>
          </div>

          <div className="space-y-6">
            {roleData.map((role) => (
              <div
                key={role.name}
                className="flex items-center justify-between gap-2"
              >
                <div className="flex items-center gap-2">
                  <span
                    className="h-3 w-3 rounded-full"
                    style={{ backgroundColor: role.color }}
                  />
                  <span className="text-sm text-slate-700">
                    {role.name}
                  </span>
                </div>

                <span className="text-sm font-semibold text-[#101B38]">
                  {role.percentage}%
                </span>
              </div>
            ))}
          </div>
        </div>
      )}
    </section>
  );
}
