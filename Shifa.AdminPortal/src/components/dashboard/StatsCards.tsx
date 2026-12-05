
import { useEffect, useState } from "react";
import {
  Users,
  Stethoscope,
  UserRound,
  FileText,
} from "lucide-react";

import { adminService } from "../../services/adminService";
import type { AdminDashboard } from "../../types/admin";

const cardColors: Record<string, string> = {
  blue: "border-blue-200 bg-blue-50/70",
  green: "border-emerald-200 bg-emerald-50/70",
  purple: "border-violet-200 bg-violet-50/70",
  orange: "border-amber-200 bg-amber-50/70",
};

const statisticsConfig = [
  {
    title: "Total Users",
    key: "totalUsers",
    icon: Users,
    color: "blue",
    iconBg: "bg-blue-600",
  },
  {
    title: "Doctors",
    key: "totalDoctors",
    icon: Stethoscope,
    color: "green",
    iconBg: "bg-emerald-500",
  },
  {
    title: "Patients",
    key: "totalPatients",
    icon: UserRound,
    color: "purple",
    iconBg: "bg-violet-500",
  },
  {
    title: "Medical Records",
    key: "totalMedicalRecords",
    icon: FileText,
    color: "orange",
    iconBg: "bg-amber-500",
  },
] as const;

export default function StatsCards() {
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
          setError(null);
        }
      } catch {
        if (isMounted) {
          setError("Unable to load dashboard statistics.");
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

  if (loading) {
    return (
      <section className="grid grid-cols-1 gap-5 sm:grid-cols-2 xl:grid-cols-4">
        {statisticsConfig.map((item) => (
          <div
            key={item.key}
            className="flex min-h-[108px] animate-pulse items-center gap-5 rounded-xl border border-slate-200 bg-white px-5 py-4"
          >
            <div className="h-[68px] w-[68px] rounded-2xl bg-slate-200" />
            <div className="flex-1 space-y-3">
              <div className="h-3 w-24 rounded bg-slate-200" />
              <div className="h-7 w-16 rounded bg-slate-200" />
            </div>
          </div>
        ))}
      </section>
    );
  }

  if (error || !dashboard) {
    return (
      <div
        role="alert"
        className="rounded-xl border border-red-200 bg-red-50 p-5 text-sm text-red-700"
      >
        {error ?? "Dashboard data is unavailable."}
      </div>
    );
  }

  return (
    <section className="grid grid-cols-1 gap-5 sm:grid-cols-2 xl:grid-cols-4">
      {statisticsConfig.map((item) => {
        const Icon = item.icon;
        const value = dashboard[item.key];

        return (
          <article
            key={item.key}
            className={`flex min-h-[108px] items-center gap-5 rounded-xl border px-5 py-4 shadow-sm ${cardColors[item.color]}`}
          >
            <div
              className={`flex h-[68px] w-[68px] shrink-0 items-center justify-center rounded-2xl text-white shadow-sm ${item.iconBg}`}
            >
              <Icon size={33} />
            </div>

            <div className="min-w-0 flex-1">
              <p className="whitespace-nowrap text-sm text-slate-600">
                {item.title}
              </p>

              <h3 className="mt-1 text-[27px] font-bold text-[#101B38]">
                {value.toLocaleString()}
              </h3>

              {item.key === "totalDoctors" && (
                <p className="mt-1 text-xs text-slate-500">
                  {dashboard.verifiedDoctors.toLocaleString()} verified ·{" "}
                  {dashboard.pendingDoctors.toLocaleString()} pending
                </p>
              )}
            </div>
          </article>
        );
      })}
    </section>
  );
}
