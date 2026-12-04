
import Sidebar from "../components/layout/Sidebar";
import Topbar from "../components/layout/Topbar";
import WelcomeBanner from "../components/dashboard/WelcomeBanner";
import StatsCards from "../components/dashboard/StatsCards";
import SystemOverview from "../components/dashboard/SystemOverview";
import RoleDistribution from "../components/dashboard/RoleDistribution";
import RecentActivities from "../components/dashboard/RecentActivities";
import PendingRequests from "../components/dashboard/PendingRequests";

export default function Dashboard() {
  return (
    <div className="min-h-screen bg-[#F2F5FA]">
      <Sidebar />

      <div className="ml-[258px] min-h-screen">
        <Topbar />

        <main className="space-y-6 p-8">
          <WelcomeBanner />

          <StatsCards />

            <div className="grid grid-cols-1 gap-5 xl:grid-cols-5">
            <div className="xl:col-span-3">
                <SystemOverview />
            </div>

            <div className="xl:col-span-2">
                <RoleDistribution />
            </div>
            </div>

          <div className="grid grid-cols-1 gap-5 xl:grid-cols-5">
            <div className="xl:col-span-2">
                <RecentActivities />
            </div>

            <div className="min-w-0 xl:col-span-3">
                <PendingRequests />
            </div>
            </div>
        </main>
      </div>
    </div>
  );
}
