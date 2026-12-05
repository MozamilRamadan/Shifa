
import { Check, X } from "lucide-react";

type Request = {
  id: number;
  patient: string;
  patientInitials: string;
  doctor: string;
  doctorInitials: string;
  date: string;
};

const requests: Request[] = [
  {
    id: 1,
    patient: "Fatima Osman",
    patientInitials: "FO",
    doctor: "Dr. Kareem Ali",
    doctorInitials: "KA",
    date: "Nov 24, 2025 10:45 AM",
  },
  {
    id: 2,
    patient: "Mohamed Salah",
    patientInitials: "MS",
    doctor: "Dr. Dina Mostafa",
    doctorInitials: "DM",
    date: "Nov 24, 2025 09:30 AM",
  },
  {
    id: 3,
    patient: "Amina Hassan",
    patientInitials: "AH",
    doctor: "Dr. Ahmed Tarek",
    doctorInitials: "AT",
    date: "Nov 24, 2025 08:20 AM",
  },
];

function Avatar({
  initials,
  variant,
}: {
  initials: string;
  variant: "patient" | "doctor";
}) {
  return (
    <div
      className={`flex h-8 w-8 shrink-0 items-center justify-center rounded-full text-[10px] font-bold ${
        variant === "patient"
          ? "bg-blue-100 text-blue-700"
          : "bg-emerald-100 text-emerald-700"
      }`}
    >
      {initials}
    </div>
  );
}

export default function PendingRequests() {
  const handleAction = (
    id: number,
    action: "approve" | "reject",
  ) => {
    console.log(`Request ${id}: ${action}`);
  };

  return (
    <section className="min-w-0 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-5 flex items-center justify-between">
        <h3 className="text-base font-bold text-[#101B38]">
          Pending Requests
        </h3>

        <button className="text-xs font-semibold text-blue-600 hover:text-blue-800">
          View All →
        </button>
      </div>

      <div className="overflow-x-auto">
        <table className="w-full min-w-[680px] text-left text-xs">
          <thead>
            <tr className="bg-blue-50 text-slate-700">
              <th className="px-3 py-3 font-semibold">Patient</th>
              <th className="px-3 py-3 font-semibold">Doctor</th>
              <th className="px-3 py-3 font-semibold">Request Date</th>
              <th className="px-3 py-3 font-semibold">Status</th>
              <th className="px-3 py-3 font-semibold">Actions</th>
            </tr>
          </thead>

          <tbody>
            {requests.map((request) => (
              <tr
                key={request.id}
                className="border-b border-slate-100 transition-colors hover:bg-slate-50/70"
              >
                <td className="px-3 py-3">
                  <div className="flex items-center gap-2.5 whitespace-nowrap">
                    <Avatar
                      initials={request.patientInitials}
                      variant="patient"
                    />
                    <span className="font-semibold text-slate-800">
                      {request.patient}
                    </span>
                  </div>
                </td>

                <td className="px-3 py-3">
                  <div className="flex items-center gap-2.5 whitespace-nowrap">
                    <Avatar
                      initials={request.doctorInitials}
                      variant="doctor"
                    />
                    <span className="text-slate-700">
                      {request.doctor}
                    </span>
                  </div>
                </td>

                <td className="whitespace-nowrap px-3 py-3 text-slate-600">
                  {request.date}
                </td>

                <td className="px-3 py-3">
                  <span className="rounded-full bg-orange-100 px-3 py-1 font-semibold text-orange-600">
                    Pending
                  </span>
                </td>

                <td className="px-3 py-3">
                  <div className="flex items-center gap-2">
                    <button
                      onClick={() =>
                        handleAction(request.id, "approve")
                      }
                      aria-label={`Approve request ${request.id}`}
                      className="rounded-md bg-emerald-500 p-1.5 text-white transition-colors hover:bg-emerald-600"
                    >
                      <Check size={15} />
                    </button>

                    <button
                      onClick={() =>
                        handleAction(request.id, "reject")
                      }
                      aria-label={`Reject request ${request.id}`}
                      className="rounded-md bg-red-500 p-1.5 text-white transition-colors hover:bg-red-600"
                    >
                      <X size={15} />
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  );
}
