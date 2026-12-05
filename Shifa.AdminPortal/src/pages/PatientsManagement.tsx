
import { useCallback, useEffect, useMemo, useState } from "react";
import {
  ChevronLeft,
  ChevronRight,
  RefreshCw,
  Search,
  X,
  Users,
  UserCheck,
  UserX,
} from "lucide-react";

import { adminService } from "../services/adminService";
import type { AdminPatient } from "../types/admin";

const PAGE_SIZE = 10;

function formatDate(value: string | null) {
  if (!value) return "Not provided";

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

function getInitials(firstName: string, lastName: string) {
  return `${firstName.charAt(0)}${lastName.charAt(0)}`.toUpperCase();
}

function getValue(value: string | null) {
  return value?.trim() || "Not provided";
}

export default function PatientsManagement() {
  const [patients, setPatients] = useState<AdminPatient[]>([]);
  const [pageNumber, setPageNumber] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);

  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

  const [selectedPatient, setSelectedPatient] =
    useState<AdminPatient | null>(null);

  useEffect(() => {
    if (!selectedPatient) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setSelectedPatient(null);
      }
    };

    window.addEventListener("keydown", handleKeyDown);

    return () => {
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, [selectedPatient]);

  useEffect(() => {
    let mounted = true;

    const loadPatients = async () => {
      try {
        const response = await adminService.getPatients(
          pageNumber,
          PAGE_SIZE,
        );

        if (!mounted) return;

        setPatients(response.items);
        setTotalPages(response.totalPages);
        setTotalCount(response.totalCount);
        setError("");
      } catch {
        if (mounted) {
          setError("Failed to load patients. Please try again.");
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    };

    void loadPatients();

    return () => {
      mounted = false;
    };
  }, [pageNumber, reloadKey]);

  const filteredPatients = useMemo(() => {
    const normalizedSearch = search.trim().toLowerCase();

    if (!normalizedSearch) return patients;

    return patients.filter((patient) => {
      const searchableValues = [
        patient.firstName,
        patient.lastName,
        patient.email,
        patient.userId.toString(),
        patient.patientId.toString(),
      ];

      return searchableValues
        .join(" ")
        .toLowerCase()
        .includes(normalizedSearch);
    });
  }, [patients, search]);

  const activeCount = patients.filter(
    (patient) => patient.isActive,
  ).length;

  const inactiveCount = patients.filter(
    (patient) => !patient.isActive,
  ).length;

  const handleRefresh = useCallback(() => {
    setLoading(true);
    setError("");
    setReloadKey((current) => current + 1);
  }, []);

  const handlePageChange = (nextPage: number) => {
    if (nextPage < 1 || nextPage > totalPages) return;

    setLoading(true);
    setPageNumber(nextPage);
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">
        <div>
          <h1 className="text-2xl font-bold text-[#101B38]">
            Patients Management
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            View registered patients and review their information.
          </p>
        </div>

        <button
          onClick={handleRefresh}
          disabled={loading}
          className="inline-flex items-center justify-center gap-2 rounded-lg border border-slate-200 bg-white px-4 py-2.5 text-sm font-medium text-slate-700 transition hover:bg-slate-50 disabled:opacity-50"
        >
          <RefreshCw
            size={16}
            className={loading ? "animate-spin" : ""}
          />
          Refresh
        </button>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Total Patients</p>
            <div className="rounded-lg bg-blue-50 p-2 text-blue-600">
              <Users size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-[#101B38]">
            {totalCount}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Active on This Page</p>
            <div className="rounded-lg bg-emerald-50 p-2 text-emerald-600">
              <UserCheck size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-emerald-600">
            {activeCount}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Inactive on This Page</p>
            <div className="rounded-lg bg-red-50 p-2 text-red-600">
              <UserX size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-red-600">
            {inactiveCount}
          </p>
        </div>
      </div>

      <div className="rounded-xl border border-slate-200 bg-white shadow-sm">
        <div className="flex flex-col gap-4 border-b border-slate-100 p-5 md:flex-row md:items-center md:justify-between">
          <div>
            <h2 className="font-semibold text-[#101B38]">
              Registered Patients
            </h2>
            <p className="mt-1 text-sm text-slate-500">
              Search and review patient information.
            </p>
          </div>

          <div className="relative">
            <Search
              size={17}
              className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
            />
            <input
              type="text"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
              placeholder="Search patients..."
              className="w-full rounded-lg border border-slate-200 py-2.5 pl-10 pr-4 text-sm outline-none transition focus:border-[#287C83] sm:w-72"
            />
          </div>
        </div>

        {error && (
          <div
            role="alert"
            className="m-5 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
          >
            {error}
          </div>
        )}

        <div className="overflow-x-auto">
          <table className="w-full min-w-[850px] text-left text-sm">
            <thead className="bg-slate-50 text-xs uppercase tracking-wider text-slate-500">
              <tr>
                <th className="px-5 py-4 font-semibold">Patient</th>
                <th className="px-5 py-4 font-semibold">Patient ID</th>
                <th className="px-5 py-4 font-semibold">Gender</th>
                <th className="px-5 py-4 font-semibold">Blood Type</th>
                <th className="px-5 py-4 font-semibold">Joined Date</th>
                <th className="px-5 py-4 font-semibold">Status</th>
                <th className="px-5 py-4 text-right font-semibold">
                  Actions
                </th>
              </tr>
            </thead>

            <tbody className="divide-y divide-slate-100">
              {loading ? (
                <tr>
                  <td
                    colSpan={7}
                    className="px-5 py-12 text-center text-slate-500"
                  >
                    Loading patients...
                  </td>
                </tr>
              ) : filteredPatients.length === 0 ? (
                <tr>
                  <td
                    colSpan={7}
                    className="px-5 py-12 text-center text-slate-500"
                  >
                    No patients found.
                  </td>
                </tr>
              ) : (
                filteredPatients.map((patient) => (
                  <tr
                    key={patient.patientId}
                    className="transition hover:bg-slate-50/70"
                  >
                    <td className="px-5 py-4">
                      <button
                        onClick={() => setSelectedPatient(patient)}
                        className="flex items-center gap-3 text-left"
                      >
                        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-blue-50 text-xs font-bold text-blue-700">
                          {getInitials(
                            patient.firstName,
                            patient.lastName,
                          )}
                        </div>

                        <div>
                          <p className="font-semibold text-[#101B38] transition hover:text-[#287C83]">
                            {patient.firstName} {patient.lastName}
                          </p>
                          <p className="mt-1 text-xs text-slate-500">
                            {patient.email}
                          </p>
                        </div>
                      </button>
                    </td>

                    <td className="px-5 py-4 text-slate-600">
                      #{patient.patientId}
                    </td>

                    <td className="px-5 py-4 text-slate-600">
                      {getValue(patient.gender)}
                    </td>

                    <td className="px-5 py-4 text-slate-600">
                      {getValue(patient.bloodType)}
                    </td>

                    <td className="px-5 py-4 whitespace-nowrap text-slate-600">
                      {formatDate(patient.createdAt)}
                    </td>

                    <td className="px-5 py-4">
                      <span
                        className={`inline-flex rounded-full px-3 py-1 text-xs font-semibold ${
                          patient.isActive
                            ? "bg-emerald-50 text-emerald-700"
                            : "bg-red-50 text-red-700"
                        }`}
                      >
                        {patient.isActive ? "Active" : "Inactive"}
                      </span>
                    </td>

                    <td className="px-5 py-4 text-right">
                      <button
                        onClick={() => setSelectedPatient(patient)}
                        className="rounded-lg bg-slate-100 px-3 py-2 text-xs font-semibold text-[#101B38] transition hover:bg-slate-200"
                      >
                        View Details
                      </button>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>

        <div className="flex flex-col gap-3 border-t border-slate-100 px-5 py-4 sm:flex-row sm:items-center sm:justify-between">
          <p className="text-sm text-slate-500">
            Page {pageNumber} of {totalPages} · {totalCount} patients
          </p>

          <div className="flex items-center justify-end gap-2">
            <button
              onClick={() => handlePageChange(pageNumber - 1)}
              disabled={pageNumber <= 1 || loading}
              className="rounded-lg border border-slate-200 p-2 text-slate-600 transition hover:bg-slate-50 disabled:opacity-40"
              aria-label="Previous page"
            >
              <ChevronLeft size={18} />
            </button>

            <button
              onClick={() => handlePageChange(pageNumber + 1)}
              disabled={pageNumber >= totalPages || loading}
              className="rounded-lg border border-slate-200 p-2 text-slate-600 transition hover:bg-slate-50 disabled:opacity-40"
              aria-label="Next page"
            >
              <ChevronRight size={18} />
            </button>
          </div>
        </div>
      </div>

      {selectedPatient && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-[#101B38]/50 p-4"
          onClick={() => setSelectedPatient(null)}
        >
          <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="patient-details-title"
            className="max-h-[90vh] w-full max-w-lg overflow-y-auto rounded-2xl bg-white p-6 shadow-xl"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="flex items-start justify-between">
              <div>
                <h2
                  id="patient-details-title"
                  className="text-xl font-bold text-[#101B38]"
                >
                  Patient Details
                </h2>
                <p className="mt-1 text-sm text-slate-500">
                  Registered patient information
                </p>
              </div>

              <button
                onClick={() => setSelectedPatient(null)}
                className="rounded-lg p-2 text-slate-400 transition hover:bg-slate-100 hover:text-slate-700"
                aria-label="Close details"
              >
                <X size={20} />
              </button>
            </div>

            <div className="mt-6 flex items-center gap-4 rounded-xl bg-slate-50 p-4">
              <div className="flex h-14 w-14 items-center justify-center rounded-full bg-blue-100 text-lg font-bold text-blue-700">
                {getInitials(
                  selectedPatient.firstName,
                  selectedPatient.lastName,
                )}
              </div>

              <div>
                <h3 className="font-bold text-[#101B38]">
                  {selectedPatient.firstName} {selectedPatient.lastName}
                </h3>
                <p className="mt-1 text-sm text-slate-500">
                  {selectedPatient.email}
                </p>
              </div>
            </div>

            <div className="mt-6 grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div>
                <p className="text-xs text-slate-500">Patient ID</p>
                <p className="mt-1 font-semibold text-slate-700">
                  {selectedPatient.patientId}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">User ID</p>
                <p className="mt-1 font-semibold text-slate-700">
                  {selectedPatient.userId}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">Date of Birth</p>
                <p className="mt-1 font-medium text-slate-700">
                  {formatDate(selectedPatient.dateOfBirth)}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">Gender</p>
                <p className="mt-1 font-medium text-slate-700">
                  {getValue(selectedPatient.gender)}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">Blood Type</p>
                <p className="mt-1 font-medium text-slate-700">
                  {getValue(selectedPatient.bloodType)}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">Registration Date</p>
                <p className="mt-1 font-medium text-slate-700">
                  {formatDate(selectedPatient.createdAt)}
                </p>
              </div>

              <div className="sm:col-span-2">
                <p className="text-xs text-slate-500">Address</p>
                <p className="mt-1 font-medium text-slate-700">
                  {getValue(selectedPatient.address)}
                </p>
              </div>

              <div className="sm:col-span-2">
                <p className="text-xs text-slate-500">Account Status</p>
                <span
                  className={`mt-2 inline-flex rounded-full px-3 py-1 text-xs font-semibold ${
                    selectedPatient.isActive
                      ? "bg-emerald-50 text-emerald-700"
                      : "bg-red-50 text-red-700"
                  }`}
                >
                  {selectedPatient.isActive ? "Active" : "Inactive"}
                </span>
              </div>
            </div>

            <button
              onClick={() => setSelectedPatient(null)}
              className="mt-6 w-full rounded-lg bg-[#101B38] px-4 py-3 text-sm font-semibold text-white transition hover:bg-[#1B2B50]"
            >
              Close
            </button>
          </div>
        </div>
      )}
    </div>
  );
}
