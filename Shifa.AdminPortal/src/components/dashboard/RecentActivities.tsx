
import {
  UserPlus,
  ShieldCheck,
  FilePlus,
  CalendarPlus,
} from "lucide-react";

const activities = [
  {
    title: "New doctor registered",
    description: "Dr. Ahmed Hassan",
    time: "2 minutes ago",
    icon: UserPlus,
    color: "bg-blue-100 text-blue-600",
  },
  {
    title: "Permission approved",
    description: "Patient #124 requested access",
    time: "5 minutes ago",
    icon: ShieldCheck,
    color: "bg-emerald-100 text-emerald-600",
  },
  {
    title: "New medical record added",
    description: "By Dr. Sarah Khaled",
    time: "8 minutes ago",
    icon: FilePlus,
    color: "bg-amber-100 text-amber-600",
  },
  {
    title: "New appointment scheduled",
    description: "With Dr. Ahmed Hassan",
    time: "12 minutes ago",
    icon: CalendarPlus,
    color: "bg-violet-100 text-violet-600",
  },
];

export default function RecentActivities() {
  return (
    <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-5 flex items-center justify-between">
        <h3 className="text-base font-bold text-[#101B38]">
          Recent Activities
        </h3>

        <button className="text-xs font-semibold text-blue-600 hover:text-blue-800">
          View All →
        </button>
      </div>

      <div className="space-y-4">
        {activities.map((activity) => {
          const Icon = activity.icon;

          return (
            <div key={activity.title} className="flex items-start gap-3">
              <div className={`flex h-8 w-8 shrink-0 items-center justify-center rounded-full ${activity.color}`}>
                <Icon size={15} />
              </div>

              <div className="min-w-0">
                <p className="text-sm font-semibold text-[#17243A]">
                  {activity.title}
                </p>
                <p className="mt-0.5 text-xs text-slate-500">
                  {activity.description} · {activity.time}
                </p>
              </div>
            </div>
          );
        })}
      </div>
    </section>
  );
}
