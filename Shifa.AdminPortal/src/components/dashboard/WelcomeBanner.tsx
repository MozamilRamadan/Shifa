
import { HeartPulse, Plus } from "lucide-react";

export default function WelcomeBanner() {
  return (
    <section className="relative flex min-h-[115px] items-center justify-between overflow-hidden rounded-xl px-1">
      <div className="relative z-10">
        <h2 className="text-[29px] font-bold tracking-tight text-[#101B38]">
          Welcome back, Admin 👋
        </h2>
        <p className="mt-2 text-[15px] text-slate-600">
          Here's what's happening with your Shifa system today.
        </p>
      </div>

      <div className="pointer-events-none absolute right-8 top-1/2 flex -translate-y-1/2 items-center gap-5 text-sky-300/30">
        <Plus size={65} />
        <HeartPulse size={85} />
      </div>
    </section>
  );
}
