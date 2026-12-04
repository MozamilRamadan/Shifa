
import {
  Cell,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
} from "recharts";

const roles = [
  { name: "Patients", value: 71.6, color: "#2476E8" },
  { name: "Doctors", value: 19.6, color: "#18A77B" },
  { name: "Admins", value: 8.8, color: "#9563DD" },
];

export default function RoleDistribution() {
  return (
    <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <h3 className="text-lg font-bold text-[#101B38]">
        Role Distribution
      </h3>

      <div className="mt-5 grid grid-cols-1 items-center gap-4 sm:grid-cols-2">
        <div className="relative h-[220px]">
          <ResponsiveContainer width="100%" height="100%">
            <PieChart>
              <Pie
                data={roles}
                dataKey="value"
                nameKey="name"
                cx="50%"
                cy="50%"
                innerRadius={62}
                outerRadius={91}
                paddingAngle={2}
                stroke="none"
              >
                {roles.map((role) => (
                  <Cell key={role.name} fill={role.color} />
                ))}
              </Pie>
              <Tooltip formatter={(value) => `${value}%`} />
            </PieChart>
          </ResponsiveContainer>

          <div className="pointer-events-none absolute inset-0 flex flex-col items-center justify-center">
            <span className="text-2xl font-bold text-[#101B38]">
              1,248
            </span>
            <span className="text-xs text-slate-500">Total Users</span>
          </div>
        </div>

        <div className="space-y-6">
          {roles.map((role) => (
            <div key={role.name} className="flex items-center justify-between gap-2">
              <div className="flex items-center gap-2">
                <span
                  className="h-3 w-3 rounded-full"
                  style={{ backgroundColor: role.color }}
                />
                <span className="text-sm text-slate-700">{role.name}</span>
              </div>

              <span className="text-sm font-semibold text-[#101B38]">
                {role.value}%
              </span>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
