
import { useEffect, useState } from "react";
import { Check, X, RefreshCw } from "lucide-react";

import { adminService } from "../../services/adminService";
import type { AdminDoctor } from "../../types/admin";

function getInitials(firstName: string, lastName: string) {
  return `${firstName.charAt(0)}${lastName.charAt(0)}`.toUpperCase();
}

function formatDate(value: string) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "Unknown date";
  }

  return date.toLocaleDateString("en", {
    year: "numeric",
    month: "short",
    day: "numeric",
  });
}

export default function PendingRequests() {
  const [doctors, setDoctors] = useState<AdminDoctor[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [processingId, setProcessingId] = useState<number | null>(null);
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    let isMounted = true;

    async function loadDoctors() {
      try {
        const response = await adminService.getDoctors(1, 10);

        if (isMounted) {
          setDoctors(
            response.items.filter(
              (doctor) => doctor.applicationStatus === 1,
            ),
          );
        }
      } catch {
        if (isMounted) {
          setError("Unable to load pending doctor applications.");
        }
      } finally {
        if (isMounted) {
          setLoading(false);
        }
      }
    }

    void loadDoctors();

    return () => {
      isMounted = false;
    };
  }, [reloadKey]);

  const handleAction = async (
    doctorId: number,
    status: 2 | 3,
  ) => {
    try {
      setProcessingId(doctorId);
      setError(null);

      await adminService.updateDoctorApplicationStatus(
        doctorId,
        status,
      );

      setDoctors((previous) =>
        previous.filter((doctor) => doctor.doctorId !== doctorId),
      );
    } catch {
      setError("Unable to update the application status.");
    } finally {
      setProcessingId(null);
    }
  };

  const handleRefresh = () => {
    setLoading(true);
    setError(null);
    setReloadKey((previous) => previous + 1);
  };

  return (
    <section className="min-w-0 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-5 flex items-center justify-between">
        <div>
          <h3 className="text-base font-bold text-[#101B38]">
            Pending Doctor Applications
          </h3>
          <p className="mt-1 text-xs text-slate-500">
            Review and manage doctor registration requests.
          </p>
        </div>

        <button
          onClick={handleRefresh}
          disabled={loading}
          aria-label="Refresh doctor applications"
          className="rounded-lg p-2 text-slate-500 transition-colors hover:bg-slate-100 hover:text-blue-600 disabled:opacity-50"
        >
          <RefreshCw
            size={17}
            className={loading ? "animate-spin" : ""}
          />
        </button>
      </div>

      {error && (
        <div
          role="alert"
          className="mb-4 rounded-lg bg-red-50 p-3 text-sm text-red-600"
        >
          {error}
        </div>
      )}

      {loading ? (
        <p className="py-8 text-center text-sm text-slate-500">
          Loading applications...
        </p>
      ) : doctors.length === 0 ? (
        <p className="py-8 text-center text-sm text-slate-500">
          No pending doctor applications.
        </p>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full min-w-[680px] text-left text-xs">
            <thead>
              <tr className="bg-blue-50 text-slate-700">
                <th className="px-3 py-3 font-semibold">Doctor</th>
                <th className="px-3 py-3 font-semibold">Specialization</th>
                <th className="px-3 py-3 font-semibold">License</th>
                <th className="px-3 py-3 font-semibold">Application Date</th>
                <th className="px-3 py-3 font-semibold">Actions</th>
              </tr>
            </thead>

            <tbody>
              {doctors.map((doctor) => {
                const isProcessing = processingId === doctor.doctorId;

                return (
                  <tr
                    key={doctor.doctorId}
                    className="border-b border-slate-100 transition-colors hover:bg-slate-50/70"
                  >
                    <td className="px-3 py-3">
                      <div className="flex items-center gap-2.5">
                        <div className="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-blue-100 text-[10px] font-bold text-blue-700">
                          {getInitials(doctor.firstName, doctor.lastName)}
                        </div>

                        <div>
                          <p className="whitespace-nowrap font-semibold text-slate-800">
                            Dr. {doctor.firstName} {doctor.lastName}
                          </p>
                          <p className="text-slate-500">{doctor.email}</p>
                        </div>
                      </div>
                    </td>

                    <td className="px-3 py-3 text-slate-700">
                      {doctor.specialization}
                    </td>

                    <td className="px-3 py-3 text-slate-600">
                      {doctor.licenseNumber}
                    </td>

                    <td className="whitespace-nowrap px-3 py-3 text-slate-600">
                      {formatDate(doctor.createdAt)}
                    </td>

                    <td className="px-3 py-3">
                      <div className="flex items-center gap-2">
                        <button
                          onClick={() =>
                            void handleAction(doctor.doctorId, 2)
                          }
                          disabled={processingId !== null}
                          aria-label={`Approve Dr. ${doctor.firstName} ${doctor.lastName}`}
                          className="rounded-md bg-emerald-500 p-1.5 text-white transition-colors hover:bg-emerald-600 disabled:cursor-not-allowed disabled:opacity-50"
                        >
                          <Check size={15} />
                        </button>

                        <button
                          onClick={() =>
                            void handleAction(doctor.doctorId, 3)
                          }
                          disabled={processingId !== null}
                          aria-label={`Reject Dr. ${doctor.firstName} ${doctor.lastName}`}
                          className="rounded-md bg-red-500 p-1.5 text-white transition-colors hover:bg-red-600 disabled:cursor-not-allowed disabled:opacity-50"
                        >
                          <X size={15} />
                        </button>

                        {isProcessing && (
                          <span className="text-slate-500">
                            Updating...
                          </span>
                        )}
                      </div>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}
