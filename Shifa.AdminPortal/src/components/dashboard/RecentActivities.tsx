
import { useEffect, useState } from "react";
import {
  Activity,
  FileText,
  ShieldCheck,
  UserPlus,
  CalendarPlus,
} from "lucide-react";

import { adminService } from "../../services/adminService";
import type { AuditLog } from "../../types/admin";

function formatRelativeTime(timestamp: string): string {
  const date = new Date(timestamp);

  if (Number.isNaN(date.getTime())) {
    return "Unknown date";
  }

  const seconds = Math.round((date.getTime() - Date.now()) / 1000);
  const formatter = new Intl.RelativeTimeFormat("en", {
    numeric: "auto",
  });

  const units: [number, Intl.RelativeTimeFormatUnit][] = [
    [60, "second"],
    [60, "minute"],
    [24, "hour"],
    [7, "day"],
    [4.345, "week"],
    [12, "month"],
  ];

  let value = seconds;

  for (const [limit, unit] of units) {
    if (Math.abs(value) < limit) {
      return formatter.format(Math.round(value), unit);
    }

    value /= limit;
  }

  return formatter.format(Math.round(value), "year");
}

function getActivityStyle(action: string) {
  const normalized = action.toLowerCase();

  if (normalized.includes("user") || normalized.includes("register")) {
    return {
      icon: UserPlus,
      color: "bg-blue-100 text-blue-600",
    };
  }

  if (normalized.includes("doctor") || normalized.includes("verif")) {
    return {
      icon: ShieldCheck,
      color: "bg-emerald-100 text-emerald-600",
    };
  }

  if (normalized.includes("appointment")) {
    return {
      icon: CalendarPlus,
      color: "bg-violet-100 text-violet-600",
    };
  }

  if (normalized.includes("record") || normalized.includes("file")) {
    return {
      icon: FileText,
      color: "bg-amber-100 text-amber-600",
    };
  }

  return {
    icon: Activity,
    color: "bg-slate-100 text-slate-600",
  };
}

function RecentActivities() {
  const [activities, setActivities] = useState<AuditLog[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);

  useEffect(() => {
    let isMounted = true;

    async function loadActivities() {
      try {
        const response = await adminService.getAuditLogs(1, 4);

        if (isMounted) {
          setActivities(response.items);
        }
      } catch {
        if (isMounted) {
          setError(true);
        }
      } finally {
        if (isMounted) {
          setLoading(false);
        }
      }
    }

    void loadActivities();

    return () => {
      isMounted = false;
    };
  }, []);

  return (
    <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-5 flex items-center justify-between">
        <h3 className="text-base font-bold text-[#101B38]">
          Recent Activities
        </h3>
      </div>

      {loading && (
        <p className="py-6 text-center text-sm text-slate-500">
          Loading activities...
        </p>
      )}

      {!loading && error && (
        <p role="alert" className="py-6 text-center text-sm text-red-600">
          Unable to load recent activities.
        </p>
      )}

      {!loading && !error && activities.length === 0 && (
        <p className="py-6 text-center text-sm text-slate-500">
          No activities found.
        </p>
      )}

      {!loading && !error && activities.length > 0 && (
        <div className="space-y-4">
          {activities.map((activity) => {
            const style = getActivityStyle(activity.action);
            const Icon = style.icon;

            return (
              <div key={activity.id} className="flex items-start gap-3">
                <div
                  className={`flex h-8 w-8 shrink-0 items-center justify-center rounded-full ${style.color}`}
                >
                  <Icon size={15} />
                </div>

                <div className="min-w-0">
                  <p className="text-sm font-semibold text-[#17243A]">
                    {activity.action} · {activity.entityName}
                  </p>

                  <p className="mt-0.5 text-xs text-slate-500">
                    {activity.details || `Record #${activity.entityId ?? activity.id}`}
                    {" · "}
                    {formatRelativeTime(activity.timestamp)}
                  </p>
                </div>
              </div>
            );
          })}
        </div>
      )}
    </section>
  );
}

export default RecentActivities;
