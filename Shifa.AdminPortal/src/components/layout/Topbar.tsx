
import { Bell, ChevronDown, Menu, Search } from "lucide-react";

export default function Topbar() {
  return (
    <header className="flex h-[85px] items-center justify-between border-b border-slate-200 bg-white/90 px-8">
      <div className="flex items-center gap-6">
        <button className="rounded-lg p-2 text-slate-600 hover:bg-slate-100">
          <Menu size={25} />
        </button>

        <div className="flex w-[465px] items-center gap-3 rounded-xl border border-slate-200 bg-slate-50 px-4 py-3">
          <Search size={20} className="text-slate-500" />
          <input
            type="text"
            placeholder="Search users, records, or anything..."
            className="w-full bg-transparent text-sm outline-none placeholder:text-slate-500"
          />
          <span className="whitespace-nowrap rounded border bg-white px-2 py-1 text-[10px] text-slate-500">
            Ctrl + K
          </span>
        </div>
      </div>

      <div className="flex items-center gap-7">
        <button className="relative text-slate-600">
          <Bell size={23} />
          <span className="absolute -right-2 -top-2 flex h-5 w-5 items-center justify-center rounded-full bg-red-500 text-[10px] text-white">
            3
          </span>
        </button>

        <button className="flex items-center gap-3">
          <div className="flex h-12 w-12 items-center justify-center rounded-full bg-[#DCE9E5] font-bold text-[#145C45]">
            A
          </div>
          <div className="text-left">
            <p className="text-sm font-semibold text-slate-800">Admin</p>
            <p className="text-[11px] text-slate-500">System Administrator</p>
          </div>
          <ChevronDown size={17} className="text-slate-500" />
        </button>
      </div>
    </header>
  );
}
