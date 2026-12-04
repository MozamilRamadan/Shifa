
import {
  Users,
  Stethoscope,
  UserRound,
  FileText,
  TrendingUp,
} from "lucide-react";

const statistics = [
  {
    title: "Total Users",
    value: "1,248",
    change: "+12%",
    icon: Users,
    color: "blue",
    iconBg: "bg-blue-600",
  },
  {
    title: "Doctors",
    value: "245",
    change: "+8%",
    icon: Stethoscope,
    color: "green",
    iconBg: "bg-emerald-500",
  },
  {
    title: "Patients",
    value: "892",
    change: "+14%",
    icon: UserRound,
    color: "purple",
    iconBg: "bg-violet-500",
  },
  {
    title: "Medical Records",
    value: "3,756",
    change: "+10%",
    icon: FileText,
    color: "orange",
    iconBg: "bg-amber-500",
  },
];

const cardColors: Record<string, string> = {
  blue: "border-blue-200 bg-blue-50/70",
  green: "border-emerald-200 bg-emerald-50/70",
  purple: "border-violet-200 bg-violet-50/70",
  orange: "border-amber-200 bg-amber-50/70",
};

export default function StatsCards() {
  return (
    <section className="grid grid-cols-1 gap-5 sm:grid-cols-2 xl:grid-cols-4">
      {statistics.map((item) => {
        const Icon = item.icon;

        return (
          <article
            key={item.title}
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
              <div className="mt-1 flex flex-wrap items-center gap-3">
                <h3 className="text-[27px] font-bold text-[#101B38]">
                  {item.value}
                </h3>
                <span className="flex items-center gap-1 text-xs font-semibold text-emerald-600">
                  <TrendingUp size={14} />
                  {item.change}
                </span>
              </div>
            </div>
          </article>
        );
      })}
    </section>
  );
}
