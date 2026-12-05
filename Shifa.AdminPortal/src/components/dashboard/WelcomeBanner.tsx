
import bannerImage from "../../assets/medical-banner.png";

export default function WelcomeBanner() {
  return (
    <section className="relative isolate flex min-h-[145px] items-center overflow-hidden rounded-xl bg-gradient-to-r from-white via-blue-50 to-sky-100">
      <img
        src={bannerImage}
        alt="Medical stethoscope"
        className="absolute inset-0 -z-10 h-full w-full object-cover object-center"
      />

      <div className="absolute inset-0 -z-[5] bg-gradient-to-r from-white/95 via-white/75 to-transparent" />

      <div className="relative z-10 px-1 py-6">
        <h2 className="text-[29px] font-bold tracking-tight text-[#101B38]">
          Welcome back, Admin 👋
        </h2>

        <p className="mt-2 text-[15px] text-slate-600">
          Here's what's happening with your Shifa system today.
        </p>
      </div>
    </section>
  );
}
