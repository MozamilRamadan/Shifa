
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import {
  Bell,
  ChevronDown,
  LogOut,
  Menu,
  Search,
} from "lucide-react";

import { useAuth } from "../../contexts/useAuth";

type TopbarProps = {
  onMenuClick: () => void;
};

export default function Topbar({ onMenuClick }: TopbarProps) {
  const [isProfileOpen, setIsProfileOpen] = useState(false);

  const { logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    await logout();
    navigate("/login", { replace: true });
  };

  return (
    <header className="sticky top-0 z-30 flex h-[85px] items-center justify-between border-b border-slate-200 bg-white/95 px-4 backdrop-blur sm:px-8">
      <div className="flex min-w-0 items-center gap-3 sm:gap-6">
        <button
          onClick={onMenuClick}
          aria-label="Toggle navigation"
          className="shrink-0 rounded-lg p-2 text-slate-600 hover:bg-slate-100"
        >
          <Menu size={25} />
        </button>

        <div className="flex min-w-0 w-[465px] max-w-full items-center gap-3 rounded-xl border border-slate-200 bg-slate-50 px-3 py-3 sm:px-4">
          <Search size={20} className="shrink-0 text-slate-500" />
          <input
            type="text"
            placeholder="Search users, records, or anything..."
            className="w-full min-w-0 bg-transparent text-sm outline-none placeholder:text-slate-500"
          />
          <span className="hidden whitespace-nowrap rounded border bg-white px-2 py-1 text-[10px] text-slate-500 sm:block">
            Ctrl + K
          </span>
        </div>
      </div>

      <div className="ml-3 flex shrink-0 items-center gap-3 sm:gap-7">
        <button
          aria-label="Notifications"
          className="relative text-slate-600"
        >
          <Bell size={23} />
          <span className="absolute -right-2 -top-2 flex h-5 w-5 items-center justify-center rounded-full bg-red-500 text-[10px] text-white">
            3
          </span>
        </button>

        <div className="relative">
          <button
            onClick={() => setIsProfileOpen((current) => !current)}
            aria-label="Admin profile menu"
            aria-expanded={isProfileOpen}
            className="flex items-center gap-2 sm:gap-3"
          >
            <div className="flex h-10 w-10 items-center justify-center rounded-full bg-[#DCE9E5] font-bold text-[#145C45] sm:h-12 sm:w-12">
              A
            </div>

            <div className="hidden text-left sm:block">
              <p className="text-sm font-semibold text-slate-800">Admin</p>
              <p className="text-[11px] text-slate-500">
                System Administrator
              </p>
            </div>

            <ChevronDown
              size={17}
              className={`hidden text-slate-500 transition-transform sm:block ${
                isProfileOpen ? "rotate-180" : ""
              }`}
            />
          </button>

          {isProfileOpen && (
            <div className="absolute right-0 top-full z-50 mt-3 w-48 overflow-hidden rounded-xl border border-slate-200 bg-white py-2 shadow-lg">
              <button
                onClick={handleLogout}
                className="flex w-full items-center gap-3 px-4 py-3 text-sm font-medium text-red-600 transition-colors hover:bg-red-50"
              >
                <LogOut size={17} />
                Logout
              </button>
            </div>
          )}
        </div>
      </div>
    </header>
  );
}
