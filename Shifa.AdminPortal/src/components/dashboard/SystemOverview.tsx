
import { useEffect, useState } from "react";

import {
  CartesianGrid,
  Legend,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";

import{ adminService } from "../../services/adminService";
import type { AdminDashboard } from "../../types/admin";

export default function SystemOverview() {
  const [dashboard, setDashboard] = useState<AdminDashboard | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let isMounted = true;

    const loadDashboard = async () => {
      try {
        const response = await adminService.getDashboard();

        if (isMounted) {
          setDashboard(response);
        }
      } catch {
        if (isMounted) {
          setError("Failed to load system overview.");
        }
      }
    };

    void loadDashboard();

    return () => {
      isMounted = false;
    };
  }, []);

  const maxValue = dashboard
    ? Math.max(
        dashboard.totalUsers,
        dashboard.totalMedicalRecords,
        dashboard.totalAppointments,
        1,
      )
    : 1;

  const chartData = dashboard
    ? [
        {
          period: "Current Totals",
          users: dashboard.totalUsers,
          records: dashboard.totalMedicalRecords,
          appointments: dashboard.totalAppointments,
        },
      ]
    : [];

  const yAxisMaximum = Math.ceil(maxValue / 500) * 500 || 500;

  return (
    <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
        <h3 className="text-lg font-bold text-[#101B38]">
          System Overview
        </h3>

        <select
          disabled
          className="rounded-lg border border-slate-200 bg-white px-3 py-2 text-sm text-slate-700 outline-none disabled:cursor-default disabled:opacity-100"
          defaultValue="current"
        >
          <option value="current">Current Totals</option>
        </select>
      </div>

      <div className="h-[245px] w-full">
        {error ? (
          <div className="flex h-full items-center justify-center text-sm text-red-500">
            {error}
          </div>
        ) : !dashboard ? (
          <div className="flex h-full items-center justify-center text-sm text-slate-500">
            Loading system overview...
          </div>
        ) : (
          <ResponsiveContainer width="100%" height="100%">
            <LineChart
              data={chartData}
              margin={{ top: 5, right: 10, left: -15, bottom: 0 }}
            >
              <CartesianGrid stroke="#E9EEF5" vertical={true} />

              <XAxis
                dataKey="period"
                tick={{ fontSize: 11, fill: "#64748B" }}
                axisLine={false}
                tickLine={false}
              />

              <YAxis
                domain={[0, yAxisMaximum]}
                tick={{ fontSize: 11, fill: "#64748B" }}
                axisLine={false}
                tickLine={false}
              />

              <Tooltip />
              <Legend wrapperStyle={{ fontSize: "12px", paddingTop: "12px" }} />

              <Line
                type="monotone"
                dataKey="users"
                name="Users"
                stroke="#2476E8"
                strokeWidth={3}
                dot={{ r: 5 }}
                activeDot={{ r: 7 }}
              />

              <Line
                type="monotone"
                dataKey="records"
                name="Records"
                stroke="#18A77B"
                strokeWidth={3}
                dot={{ r: 5 }}
              />

              <Line
                type="monotone"
                dataKey="appointments"
                name="Appointments"
                stroke="#9563DD"
                strokeWidth={3}
                dot={{ r: 5 }}
              />
            </LineChart>
          </ResponsiveContainer>
        )}
      </div>
    </section>
  );
}
