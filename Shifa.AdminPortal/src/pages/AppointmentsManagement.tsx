
import { useCallback, useEffect, useMemo, useState } from "react";
import {
  CalendarDays,
  ChevronLeft,
  ChevronRight,
  Clock3,
  RefreshCw,
  Search,
  Stethoscope,
  Users,
  X,
} from "lucide-react";

import { adminService } from "../services/adminService";
import type { AdminAppointment } from "../types/admin";

const PAGE_SIZE = 10;

function formatDate(value: string) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return "Unknown date";

  return date.toLocaleDateString("en", {
    year: "numeric",
    month: "short",
    day: "numeric",
  });
}

function formatTime(value: string) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return "Unknown time";

  return date.toLocaleTimeString("en", {
    hour: "2-digit",
    minute: "2-digit",
  });
}

function getStatusStyle(status: string) {
  switch (status.toLowerCase()) {
    case "pending":
      return "bg-amber-50 text-amber-700";
    case "confirmed":
    case "approved":
      return "bg-blue-50 text-blue-700";
    case "completed":
      return "bg-emerald-50 text-emerald-700";
    case "cancelled":
    case "canceled":
    case "rejected":
      return "bg-red-50 text-red-700";
    default:
      return "bg-slate-100 text-slate-700";
  }
}

function getInitials(name: string) {
  return name
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map((part) => part.charAt(0))
    .join("")
    .toUpperCase();
}

function getValue(value: string | null) {
  return value?.trim() || "Not provided";
}

export default function AppointmentsManagement() {
  const [appointments, setAppointments] = useState<AdminAppointment[]>([]);
  const [pageNumber, setPageNumber] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);

  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

  const [selectedAppointment, setSelectedAppointment] =
    useState<AdminAppointment | null>(null);

  useEffect(() => {
    if (!selectedAppointment) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setSelectedAppointment(null);
      }
    };

    window.addEventListener("keydown", handleKeyDown);

    return () => {
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, [selectedAppointment]);

  useEffect(() => {
    let mounted = true;

    const loadAppointments = async () => {
      try {
        const response = await adminService.getAppointments(
          pageNumber,
          PAGE_SIZE,
        );

        if (!mounted) return;

        setAppointments(response.items);
        setTotalPages(response.totalPages);
        setTotalCount(response.totalCount);
        setError("");
      } catch {
        if (mounted) {
          setError("Failed to load appointments. Please try again.");
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    };

    void loadAppointments();

    return () => {
      mounted = false;
    };
  }, [pageNumber, reloadKey]);

  const filteredAppointments = useMemo(() => {
    const normalizedSearch = search.trim().toLowerCase();

    return appointments.filter((appointment) => {
      const matchesSearch =
        !normalizedSearch ||
        [
          appointment.appointmentId.toString(),
          appointment.patientName,
          appointment.patientEmail,
          appointment.doctorName,
          appointment.doctorEmail,
          appointment.reason ?? "",
          appointment.status,
        ]
          .join(" ")
          .toLowerCase()
          .includes(normalizedSearch);

      const matchesStatus =
        statusFilter === "all" ||
        appointment.status.toLowerCase() === statusFilter;

      return matchesSearch && matchesStatus;
    });
  }, [appointments, search, statusFilter]);

  const pendingCount = appointments.filter(
    (appointment) => appointment.status.toLowerCase() === "pending",
  ).length;

  const completedCount = appointments.filter(
    (appointment) => appointment.status.toLowerCase() === "completed",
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
            Appointments Management
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            View and monitor appointments between patients and doctors.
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
            <p className="text-sm text-slate-500">Total Appointments</p>
            <div className="rounded-lg bg-blue-50 p-2 text-blue-600">
              <CalendarDays size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-[#101B38]">
            {totalCount}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Pending on This Page</p>
            <div className="rounded-lg bg-amber-50 p-2 text-amber-600">
              <Clock3 size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-amber-600">
            {pendingCount}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Completed on This Page</p>
            <div className="rounded-lg bg-emerald-50 p-2 text-emerald-600">
              <Stethoscope size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-emerald-600">
            {completedCount}
          </p>
        </div>
      </div>

      <div className="rounded-xl border border-slate-200 bg-white shadow-sm">
        <div className="flex flex-col gap-4 border-b border-slate-100 p-5 md:flex-row md:items-center md:justify-between">
          <div>
            <h2 className="font-semibold text-[#101B38]">
              All Appointments
            </h2>
            <p className="mt-1 text-sm text-slate-500">
              Search appointments and filter by status.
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
                placeholder="Search appointments..."
                className="w-full rounded-lg border border-slate-200 py-2.5 pl-10 pr-4 text-sm outline-none transition focus:border-[#287C83] sm:w-64"
              />
            </div>

            <select
              value={statusFilter}
              onChange={(event) => setStatusFilter(event.target.value)}
              className="rounded-lg border border-slate-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none focus:border-[#287C83]"
            >
              <option value="all">All Statuses</option>
              <option value="pending">Pending</option>
              <option value="confirmed">Confirmed</option>
              <option value="completed">Completed</option>
              <option value="cancelled">Cancelled</option>
              <option value="rejected">Rejected</option>
            </select>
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
          <table className="w-full min-w-[1000px] text-left text-sm">
            <thead className="bg-slate-50 text-xs uppercase tracking-wider text-slate-500">
              <tr>
                <th className="px-5 py-4 font-semibold">Appointment</th>
                <th className="px-5 py-4 font-semibold">Patient</th>
                <th className="px-5 py-4 font-semibold">Doctor</th>
                <th className="px-5 py-4 font-semibold">Date & Time</th>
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
                    colSpan={6}
                    className="px-5 py-12 text-center text-slate-500"
                  >
                    Loading appointments...
                  </td>
                </tr>
              ) : filteredAppointments.length === 0 ? (
                <tr>
                  <td
                    colSpan={6}
                    className="px-5 py-12 text-center text-slate-500"
                  >
                    No appointments found.
                  </td>
                </tr>
              ) : (
                filteredAppointments.map((appointment) => (
                  <tr
                    key={appointment.appointmentId}
                    className="transition hover:bg-slate-50/70"
                  >
                    <td className="px-5 py-4">
                      <p className="font-semibold text-[#101B38]">
                        #{appointment.appointmentId}
                      </p>
                      <p className="mt-1 max-w-[180px] truncate text-xs text-slate-500">
                        {getValue(appointment.reason)}
                      </p>
                    </td>

                    <td className="px-5 py-4">
                      <div className="flex items-center gap-3">
                        <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-blue-50 text-xs font-bold text-blue-700">
                          {getInitials(appointment.patientName)}
                        </div>
                        <div>
                          <p className="font-semibold text-[#101B38]">
                            {appointment.patientName}
                          </p>
                          <p className="mt-1 text-xs text-slate-500">
                            {appointment.patientEmail}
                          </p>
                        </div>
                      </div>
                    </td>

                    <td className="px-5 py-4">
                      <div className="flex items-center gap-3">
                        <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-teal-50 text-xs font-bold text-teal-700">
                          {getInitials(appointment.doctorName)}
                        </div>
                        <div>
                          <p className="font-semibold text-[#101B38]">
                            Dr. {appointment.doctorName}
                          </p>
                          <p className="mt-1 text-xs text-slate-500">
                            {appointment.doctorEmail}
                          </p>
                        </div>
                      </div>
                    </td>

                    <td className="px-5 py-4 whitespace-nowrap">
                      <p className="font-medium text-slate-700">
                        {formatDate(appointment.startAt)}
                      </p>
                      <p className="mt-1 text-xs text-slate-500">
                        {formatTime(appointment.startAt)} –{" "}
                        {formatTime(appointment.endAt)}
                      </p>
                    </td>

                    <td className="px-5 py-4">
                      <span
                        className={`inline-flex rounded-full px-3 py-1 text-xs font-semibold ${getStatusStyle(
                          appointment.status,
                        )}`}
                      >
                        {appointment.status}
                      </span>
                    </td>

                    <td className="px-5 py-4 text-right">
                      <button
                        onClick={() => setSelectedAppointment(appointment)}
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
            Page {pageNumber} of {totalPages} · {totalCount} appointments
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

      {selectedAppointment && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-[#101B38]/50 p-4"
          onClick={() => setSelectedAppointment(null)}
        >
          <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="appointment-details-title"
            className="max-h-[90vh] w-full max-w-xl overflow-y-auto rounded-2xl bg-white p-6 shadow-xl"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="flex items-start justify-between">
              <div>
                <h2
                  id="appointment-details-title"
                  className="text-xl font-bold text-[#101B38]"
                >
                  Appointment Details
                </h2>
                <p className="mt-1 text-sm text-slate-500">
                  Appointment #{selectedAppointment.appointmentId}
                </p>
              </div>

              <button
                onClick={() => setSelectedAppointment(null)}
                className="rounded-lg p-2 text-slate-400 transition hover:bg-slate-100 hover:text-slate-700"
                aria-label="Close details"
              >
                <X size={20} />
              </button>
            </div>

            <div className="mt-5 rounded-xl bg-slate-50 p-4">
              <div className="flex items-center justify-between gap-3">
                <span className="text-sm font-medium text-slate-600">
                  Appointment Status
                </span>
                <span
                  className={`rounded-full px-3 py-1 text-xs font-semibold ${getStatusStyle(
                    selectedAppointment.status,
                  )}`}
                >
                  {selectedAppointment.status}
                </span>
              </div>

              <div className="mt-4 flex items-center gap-3">
                <CalendarDays size={18} className="text-[#287C83]" />
                <span className="text-sm font-medium text-slate-700">
                  {formatDate(selectedAppointment.startAt)}
                </span>
              </div>

              <div className="mt-3 flex items-center gap-3">
                <Clock3 size={18} className="text-[#287C83]" />
                <span className="text-sm font-medium text-slate-700">
                  {formatTime(selectedAppointment.startAt)} –{" "}
                  {formatTime(selectedAppointment.endAt)}
                </span>
              </div>
            </div>

            <div className="mt-6 grid grid-cols-1 gap-5 sm:grid-cols-2">
              <div>
                <p className="text-xs font-semibold uppercase tracking-wide text-slate-400">
                  Patient
                </p>
                <div className="mt-2 flex items-center gap-3">
                  <div className="flex h-10 w-10 items-center justify-center rounded-full bg-blue-50 text-xs font-bold text-blue-700">
                    {getInitials(selectedAppointment.patientName)}
                  </div>
                  <div className="min-w-0">
                    <p className="font-semibold text-[#101B38]">
                      {selectedAppointment.patientName}
                    </p>
                    <p className="break-all text-xs text-slate-500">
                      {selectedAppointment.patientEmail}
                    </p>
                  </div>
                </div>
                <p className="mt-2 text-xs text-slate-500">
                  Patient ID: {selectedAppointment.patientId}
                </p>
              </div>

              <div>
                <p className="text-xs font-semibold uppercase tracking-wide text-slate-400">
                  Doctor
                </p>
                <div className="mt-2 flex items-center gap-3">
                  <div className="flex h-10 w-10 items-center justify-center rounded-full bg-teal-50 text-xs font-bold text-teal-700">
                    {getInitials(selectedAppointment.doctorName)}
                  </div>
                  <div className="min-w-0">
                    <p className="font-semibold text-[#101B38]">
                      Dr. {selectedAppointment.doctorName}
                    </p>
                    <p className="break-all text-xs text-slate-500">
                      {selectedAppointment.doctorEmail}
                    </p>
                  </div>
                </div>
                <p className="mt-2 text-xs text-slate-500">
                  Doctor ID: {selectedAppointment.doctorId}
                </p>
              </div>

              <div className="sm:col-span-2">
                <p className="text-xs font-semibold uppercase tracking-wide text-slate-400">
                  Reason
                </p>
                <p className="mt-2 text-sm text-slate-700">
                  {getValue(selectedAppointment.reason)}
                </p>
              </div>

              <div className="sm:col-span-2">
                <p className="text-xs font-semibold uppercase tracking-wide text-slate-400">
                  Notes
                </p>
                <p className="mt-2 whitespace-pre-wrap text-sm text-slate-700">
                  {getValue(selectedAppointment.notes)}
                </p>
              </div>

              <div className="sm:col-span-2">
                <p className="text-xs font-semibold uppercase tracking-wide text-slate-400">
                  Created At
                </p>
                <p className="mt-2 text-sm text-slate-700">
                  {formatDate(selectedAppointment.createdAt)} ·{" "}
                  {formatTime(selectedAppointment.createdAt)}
                </p>
              </div>
            </div>

            <button
              onClick={() => setSelectedAppointment(null)}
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
