
import {
  Activity,
  CalendarDays,
  ClipboardList,
  HeartPulse,
  Home,
  LogOut,
  Settings,
  ShieldCheck,
  Stethoscope,
  UserRound,
  Users,
  X,
} from "lucide-react";
import { NavLink } from "react-router-dom";

type SidebarProps = {
  isOpen: boolean;
  onClose: () => void;
};

const navigation = [
  { label: "Dashboard", icon: Home, path: "/" },
  { label: "Users Management", icon: Users, path: "/users" },
  { label: "Doctors", icon: Stethoscope, path: "/doctors" },
  { label: "Patients", icon: UserRound, path: "/patients" },
  { label: "Permissions", icon: ShieldCheck, path: "/permissions" },
  { label: "Medical Records", icon: ClipboardList, path: "/medical-records"  },
  { label: "Appointments", icon: CalendarDays, path: "/appointments"  },
  { label: "System Logs", icon: Activity, path: "/audit-logs"  },
  { label: "Settings", icon: Settings },
];

export default function Sidebar({ isOpen, onClose }: SidebarProps) {
  return (
    <aside
      className={`fixed inset-y-0 left-0 z-50 flex w-[258px] flex-col bg-[#10213B] text-white transition-transform duration-300 xl:translate-x-0 ${
        isOpen ? "translate-x-0" : "-translate-x-full"
      }`}
    >
      <div className="flex h-[105px] items-center justify-between border-b border-white/10 px-8">
        <div className="flex items-center gap-3">
          <HeartPulse size={43} className="text-sky-400" />
          <div>
            <h1 className="text-[27px] font-bold tracking-tight">Shifa</h1>
            <p className="text-[11px] text-slate-300">Smart Healthcare</p>
          </div>
        </div>

        <button
          onClick={onClose}
          aria-label="Close sidebar"
          className="text-slate-300 hover:text-white xl:hidden"
        >
          <X size={22} />
        </button>
      </div>

      <nav className="flex-1 space-y-1 overflow-y-auto pt-8">
        {navigation.map(({ label, icon: Icon, path }) => {
          const className = ({ isActive }: { isActive: boolean }) =>
            `relative flex h-[57px] w-full items-center gap-5 px-8 text-left text-sm transition-colors ${
              isActive
                ? "bg-[#173C68] text-white"
                : "text-slate-300 hover:bg-white/5 hover:text-white"
            }`;

          if (path) {
            return (
              <NavLink
                key={label}
                to={path}
                end={path === "/"}
                onClick={onClose}
                className={className}
              >
                {({ isActive }) => (
                  <>
                    {isActive && (
                      <span className="absolute inset-y-0 left-0 w-[4px] rounded-r bg-cyan-400" />
                    )}
                    <Icon size={22} strokeWidth={2} />
                    <span>{label}</span>
                  </>
                )}
              </NavLink>
            );
          }

          return (
            <button
              key={label}
              onClick={onClose}
              className={className({ isActive: false })}
            >
              <Icon size={22} strokeWidth={2} />
              <span>{label}</span>
            </button>
          );
        })}
      </nav>

      <div className="mx-6 border-t border-white/15 py-5">
        <button
          onClick={onClose}
          className="flex h-12 items-center gap-5 px-3 text-sm text-slate-300 hover:text-white"
        >
          <LogOut size={22} />
          Logout
        </button>
      </div>

      <div className="m-4 rounded-xl border border-blue-300/15 bg-[#1A3153] p-4">
        <div className="flex items-center gap-3">
          <ShieldCheck size={30} className="text-sky-300" />
          <div>
            <p className="text-xs font-medium">Shifa v1.0.0</p>
            <p className="mt-1 text-[10px] text-slate-400">
              Secure · Reliable · Smart
            </p>
          </div>
        </div>
      </div>
    </aside>
  );
}
