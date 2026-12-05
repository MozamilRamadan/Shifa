
import { useCallback, useEffect, useMemo, useState } from "react";
import {
  Check,
  ChevronLeft,
  ChevronRight,
  RefreshCw,
  Search,
  X,
} from "lucide-react";

import { adminService } from "../services/adminService";
import type { AdminDoctor } from "../types/admin";

const PAGE_SIZE = 10;

type StatusFilter = "all" | "1" | "2" | "3";
type ApplicationStatus = 2 | 3;

function getStatusLabel(status: number) {
  switch (status) {
    case 1:
      return "Pending";
    case 2:
      return "Approved";
    case 3:
      return "Rejected";
    default:
      return "Unknown";
  }
}

function getStatusStyle(status: number) {
  switch (status) {
    case 1:
      return "bg-amber-50 text-amber-700";
    case 2:
      return "bg-emerald-50 text-emerald-700";
    case 3:
      return "bg-red-50 text-red-700";
    default:
      return "bg-slate-100 text-slate-600";
  }
}

function formatDate(date: string) {
  return new Date(date).toLocaleDateString("en", {
    year: "numeric",
    month: "short",
    day: "numeric",
  });
}

export default function DoctorsManagement() {
  const [doctors, setDoctors] = useState<AdminDoctor[]>([]);
  const [pageNumber, setPageNumber] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);

  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState<StatusFilter>("all");

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [processingId, setProcessingId] = useState<number | null>(null);
  const [reloadKey, setReloadKey] = useState(0);
  const [selectedDoctor, setSelectedDoctor] =
  useState<AdminDoctor | null>(null);

  useEffect(() => {
  if (!selectedDoctor) return;

  const handleKeyDown = (event: KeyboardEvent) => {
    if (event.key === "Escape") {
      setSelectedDoctor(null);
    }
  };

  window.addEventListener("keydown", handleKeyDown);

  return () => {
    window.removeEventListener("keydown", handleKeyDown);
  };
}, [selectedDoctor]);

  useEffect(() => {
    let mounted = true;

    const loadDoctors = async () => {
      try {
        const response = await adminService.getDoctors(
          pageNumber,
          PAGE_SIZE,
        );

        if (!mounted) return;

        setDoctors(response.items);
        setTotalPages(response.totalPages);
        setTotalCount(response.totalCount);
        setError("");
      } catch {
        if (mounted) {
          setError("Failed to load doctors. Please try again.");
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    };

    void loadDoctors();

    return () => {
      mounted = false;
    };
  }, [pageNumber, reloadKey]);

  const filteredDoctors = useMemo(() => {
    const normalizedSearch = search.trim().toLowerCase();

    return doctors.filter((doctor) => {
      const matchesSearch = [
        doctor.firstName,
        doctor.lastName,
        doctor.email,
        doctor.specialization,
        doctor.licenseNumber,
      ]
        .join(" ")
        .toLowerCase()
        .includes(normalizedSearch);

      const matchesStatus =
        statusFilter === "all" ||
        doctor.applicationStatus.toString() === statusFilter;

      return matchesSearch && matchesStatus;
    });
  }, [doctors, search, statusFilter]);

  const handleRefresh = useCallback(() => {
    setLoading(true);
    setReloadKey((current) => current + 1);
  }, []);

  const handlePageChange = (nextPage: number) => {
    if (nextPage < 1 || nextPage > totalPages) return;

    setLoading(true);
    setPageNumber(nextPage);
  };

  const handleApplicationAction = async (
    doctorId: number,
    status: ApplicationStatus,
  ) => {
    setProcessingId(doctorId);
    setError("");

    try {
      await adminService.updateDoctorApplicationStatus(
        doctorId,
        status,
      );

      setDoctors((current) =>
        current.map((doctor) =>
          doctor.doctorId === doctorId
            ? { ...doctor, applicationStatus: status }
            : doctor,
        ),
      );
    } catch {
      setError("Failed to update the doctor's application status.");
    } finally {
      setProcessingId(null);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">
        <div>
          <h1 className="text-2xl font-bold text-[#101B38]">
            Doctors Management
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            Review doctor applications and manage registered doctors.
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
          <p className="text-sm text-slate-500">Total Doctors</p>
          <p className="mt-2 text-2xl font-bold text-[#101B38]">
            {totalCount}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <p className="text-sm text-slate-500">Pending on This Page</p>
          <p className="mt-2 text-2xl font-bold text-amber-600">
            {doctors.filter((doctor) => doctor.applicationStatus === 1).length}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <p className="text-sm text-slate-500">Approved on This Page</p>
          <p className="mt-2 text-2xl font-bold text-emerald-600">
            {doctors.filter((doctor) => doctor.applicationStatus === 2).length}
          </p>
        </div>
      </div>

      <div className="rounded-xl border border-slate-200 bg-white shadow-sm">
        <div className="flex flex-col gap-4 border-b border-slate-100 p-5 md:flex-row md:items-center md:justify-between">
          <div>
            <h2 className="font-semibold text-[#101B38]">
              Registered Doctors
            </h2>
            <p className="mt-1 text-sm text-slate-500">
              Search and review doctor information.
            </p>
          </div>

          <div className="flex flex-col gap-3 sm:flex-row">
            <div className="relative">
              <Search
                size={17}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                type="text"
                value={search}
                onChange={(event) => setSearch(event.target.value)}
                placeholder="Search doctors..."
                className="w-full rounded-lg border border-slate-200 py-2.5 pl-10 pr-4 text-sm outline-none transition focus:border-[#287C83] sm:w-64"
              />
            </div>

            <select
              value={statusFilter}
              onChange={(event) =>
                setStatusFilter(event.target.value as StatusFilter)
              }
              className="rounded-lg border border-slate-200 px-3 py-2.5 text-sm text-slate-700 outline-none focus:border-[#287C83]"
            >
              <option value="all">All Statuses</option>
              <option value="1">Pending</option>
              <option value="2">Approved</option>
              <option value="3">Rejected</option>
            </select>
          </div>
        </div>

        {error && (
          <div className="m-5 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
            {error}
          </div>
        )}

        <div className="overflow-x-auto">
          <table className="w-full min-w-[900px] text-left text-sm">
            <thead className="bg-slate-50 text-xs uppercase tracking-wider text-slate-500">
              <tr>
                <th className="px-5 py-4 font-semibold">Doctor</th>
                <th className="px-5 py-4 font-semibold">Specialization</th>
                <th className="px-5 py-4 font-semibold">License Number</th>
                <th className="px-5 py-4 font-semibold">Joined Date</th>
                <th className="px-5 py-4 font-semibold">Status</th>
                <th className="px-5 py-4 text-right font-semibold">
                <button
                    onClick={() => setSelectedDoctor(doctor)}
                    className="rounded-lg bg-slate-100 px-3 py-2 text-xs font-semibold text-[#101B38] transition hover:bg-slate-200"
                    >
                    View Details
                    </button>
                  Actions
                </th>
              </tr>
            </thead>

            <tbody className="divide-y divide-slate-100">
              {loading ? (
                <tr>
                  <td
                    colSpan={6}
                    className="px-5 py-12 text-center text-slate-500"
                  >
                    Loading doctors...
                  </td>
                </tr>
              ) : filteredDoctors.length === 0 ? (
                <tr>
                  <td
                    colSpan={6}
                    className="px-5 py-12 text-center text-slate-500"
                  >
                    No doctors found.
                  </td>
                </tr>
              ) : (
                filteredDoctors.map((doctor) => (
                  <tr
                    key={doctor.doctorId}
                    className="transition hover:bg-slate-50/70"
                  >
                    <td className="px-5 py-4">
                        <button
                            onClick={() => setSelectedDoctor(doctor)}
                            className="text-left"
                        >
                            <p className="font-semibold text-[#101B38] transition hover:text-[#287C83]">
                            {doctor.firstName} {doctor.lastName}
                            </p>
                            <p className="mt-1 text-xs text-slate-500">
                            {doctor.email}
                            </p>
                        </button>
                    </td>

                    <td className="px-5 py-4 text-slate-600">
                      {doctor.specialization}
                    </td>

                    <td className="px-5 py-4 text-slate-600">
                      {doctor.licenseNumber}
                    </td>

                    <td className="px-5 py-4 text-slate-600">
                      {formatDate(doctor.createdAt)}
                    </td>

                    <td className="px-5 py-4">
                      <span
                        className={`inline-flex rounded-full px-3 py-1 text-xs font-semibold ${getStatusStyle(
                          doctor.applicationStatus,
                        )}`}
                      >
                        {getStatusLabel(doctor.applicationStatus)}
                      </span>
                    </td>

                    <td className="px-5 py-4">
                      {doctor.applicationStatus === 1 ? (
                        <div className="flex justify-end gap-2">
                          <button
                            onClick={() =>
                              void handleApplicationAction(
                                doctor.doctorId,
                                2,
                              )
                            }
                            disabled={processingId !== null}
                            title="Approve application"
                            className="rounded-lg bg-emerald-50 p-2 text-emerald-700 transition hover:bg-emerald-100 disabled:opacity-50"
                          >
                            <Check size={17} />
                          </button>

                          <button
                            onClick={() =>
                              void handleApplicationAction(
                                doctor.doctorId,
                                3,
                              )
                            }
                            disabled={processingId !== null}
                            title="Reject application"
                            className="rounded-lg bg-red-50 p-2 text-red-700 transition hover:bg-red-100 disabled:opacity-50"
                          >
                            <X size={17} />
                          </button>
                        </div>
                      ) : (
                        <p className="text-right text-xs text-slate-400">
                          No actions
                        </p>
                      )}
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>

        <div className="flex flex-col gap-3 border-t border-slate-100 px-5 py-4 sm:flex-row sm:items-center sm:justify-between">
          <p className="text-sm text-slate-500">
            Page {pageNumber} of {totalPages} · {totalCount} doctors
          </p>

          <div className="flex items-center justify-end gap-2">
            <button
              onClick={() => handlePageChange(pageNumber - 1)}
              disabled={!doctors.length || pageNumber <= 1 || loading}
              className="rounded-lg border border-slate-200 p-2 text-slate-600 transition hover:bg-slate-50 disabled:opacity-40"
              aria-label="Previous page"
            >
              <ChevronLeft size={18} />
            </button>

            <button
              onClick={() => handlePageChange(pageNumber + 1)}
              disabled={
                !doctors.length || pageNumber >= totalPages || loading
              }
              className="rounded-lg border border-slate-200 p-2 text-slate-600 transition hover:bg-slate-50 disabled:opacity-40"
              aria-label="Next page"
            >
              <ChevronRight size={18} />
            </button>
          </div>
        </div>
      </div>
      {selectedDoctor && (
        <div
            className="fixed inset-0 z-50 flex items-center justify-center bg-[#101B38]/50 p-4"
            onClick={() => setSelectedDoctor(null)}>
            <div
            className="w-full max-w-lg rounded-2xl bg-white p-6 shadow-xl"
            onClick={(event) => event.stopPropagation()}
            >
            <div className="flex items-start justify-between">
                <div>
                <h2 className="text-xl font-bold text-[#101B38]">
                    Doctor Details
                </h2>
                <p className="mt-1 text-sm text-slate-500">
                    Registered doctor information
                </p>
                </div>

                <button
                onClick={() => setSelectedDoctor(null)}
                className="rounded-lg p-2 text-slate-400 transition hover:bg-slate-100 hover:text-slate-700"
                aria-label="Close details"
                >
                <X size={20} />
                </button>
            </div>

            <div className="mt-6 space-y-4">
                <div>
                <p className="text-xs text-slate-500">Full Name</p>
                <p className="mt-1 font-semibold text-[#101B38]">
                    {selectedDoctor.firstName} {selectedDoctor.lastName}
                </p>
                </div>

                <div>
                <p className="text-xs text-slate-500">Email</p>
                <p className="mt-1 font-medium text-slate-700">
                    {selectedDoctor.email}
                </p>
                </div>

                <div>
                <p className="text-xs text-slate-500">Specialization</p>
                <p className="mt-1 font-medium text-slate-700">
                    {selectedDoctor.specialization}
                </p>
                </div>

                <div>
                <p className="text-xs text-slate-500">License Number</p>
                <p className="mt-1 font-medium text-slate-700">
                    {selectedDoctor.licenseNumber}
                </p>
                </div>

                <div>
                <p className="text-xs text-slate-500">Doctor ID / User ID</p>
                <p className="mt-1 font-medium text-slate-700">
                    {selectedDoctor.doctorId} / {selectedDoctor.userId}
                </p>
                </div>

                <div>
                <p className="text-xs text-slate-500">Registration Date</p>
                <p className="mt-1 font-medium text-slate-700">
                    {formatDate(selectedDoctor.createdAt)}
                </p>
                </div>

                <div>
                <p className="text-xs text-slate-500">Application Status</p>
                <span
                    className={`mt-2 inline-flex rounded-full px-3 py-1 text-xs font-semibold ${getStatusStyle(
                    selectedDoctor.applicationStatus,
                    )}`}
                >
                    {getStatusLabel(selectedDoctor.applicationStatus)}
                </span>
                </div>
            </div>

            <button
                onClick={() => setSelectedDoctor(null)}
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
