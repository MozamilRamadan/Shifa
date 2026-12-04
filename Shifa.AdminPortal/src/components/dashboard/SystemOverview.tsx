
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

const data = [
  { date: "Oct 25", users: 620, records: 220, appointments: 100 },
  { date: "Oct 27", users: 700, records: 350, appointments: 160 },
  { date: "Oct 29", users: 790, records: 500, appointments: 240 },
  { date: "Nov 01", users: 780, records: 480, appointments: 310 },
  { date: "Nov 04", users: 1000, records: 610, appointments: 250 },
  { date: "Nov 06", users: 950, records: 520, appointments: 180 },
  { date: "Nov 08", users: 1140, records: 610, appointments: 150 },
  { date: "Nov 11", users: 1220, records: 690, appointments: 150 },
  { date: "Nov 13", users: 1240, records: 760, appointments: 150 },
  { date: "Nov 15", users: 1210, records: 720, appointments: 160 },
  { date: "Nov 18", users: 1300, records: 820, appointments: 170 },
  { date: "Nov 21", users: 1250, records: 870, appointments: 180 },
  { date: "Nov 24", users: 1360, records: 760, appointments: 160 },
];

export default function SystemOverview() {
  return (
    <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
        <h3 className="text-lg font-bold text-[#101B38]">
          System Overview
        </h3>

        <select className="rounded-lg border border-slate-200 bg-white px-3 py-2 text-sm text-slate-700 outline-none">
          <option>Last 30 Days</option>
          <option>Last 7 Days</option>
          <option>Last 90 Days</option>
        </select>
      </div>

      <div className="h-[245px] w-full">
        <ResponsiveContainer width="100%" height="100%">
          <LineChart data={data} margin={{ top: 5, right: 10, left: -15, bottom: 0 }}>
            <CartesianGrid stroke="#E9EEF5" vertical={true} />
            <XAxis
              dataKey="date"
              tick={{ fontSize: 11, fill: "#64748B" }}
              axisLine={false}
              tickLine={false}
              interval={2}
            />
            <YAxis
              domain={[0, 1500]}
              ticks={[0, 500, 1000, 1500]}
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
              dot={{ r: 3 }}
              activeDot={{ r: 5 }}
            />
            <Line
              type="monotone"
              dataKey="records"
              name="Records"
              stroke="#18A77B"
              strokeWidth={3}
              dot={{ r: 3 }}
            />
            <Line
              type="monotone"
              dataKey="appointments"
              name="Appointments"
              stroke="#9563DD"
              strokeWidth={3}
              dot={{ r: 3 }}
            />
          </LineChart>
        </ResponsiveContainer>
      </div>
    </section>
  );
}
