
import { useCallback, useEffect, useMemo, useState } from "react";
import {
  ChevronLeft,
  ChevronRight,
  RefreshCw,
  Search,
  X,
  ShieldCheck,
  Clock,
  CheckCircle2,
  XCircle,
  Ban,
  Eye,
} from "lucide-react";

import { adminService } from "../services/adminService";
import type { AdminPermission } from "../types/admin";

const PAGE_SIZE = 10;

function formatDate(value: string | null) {
  if (!value) return "Not provided";

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "Unknown date";
  }

  return date.toLocaleString("en", {
    year: "numeric",
    month: "short",
    day: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  });
}

function getInitials(name: string) {
  return (
    name
      .trim()
      .split(/\s+/)
      .slice(0, 2)
      .map((part) => part.charAt(0))
      .join("")
      .toUpperCase() || "NA"
  );
}

function getStatusStyle(status: string) {
  switch (status.toLowerCase()) {
    case "pending":
      return "bg-amber-50 text-amber-700";

    case "approved":
      return "bg-emerald-50 text-emerald-700";

    case "rejected":
      return "bg-red-50 text-red-700";

    case "revoked":
      return "bg-slate-100 text-slate-700";

    case "expired":
      return "bg-orange-50 text-orange-700";

    default:
      return "bg-blue-50 text-blue-700";
  }
}

function getStatusIcon(status: string) {
  switch (status.toLowerCase()) {
    case "pending":
      return <Clock size={14} />;

    case "approved":
      return <CheckCircle2 size={14} />;

    case "rejected":
      return <XCircle size={14} />;

    case "revoked":
      return <Ban size={14} />;

    case "expired":
      return <Clock size={14} />;

    default:
      return <ShieldCheck size={14} />;
  }
}

function getValue(value: string | null) {
  return value?.trim() || "Not provided";
}

export default function PermissionsManagement() {
  const [permissions, setPermissions] = useState<AdminPermission[]>([]);
  const [pageNumber, setPageNumber] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);

  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("All");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

  const [selectedPermission, setSelectedPermission] =
    useState<AdminPermission | null>(null);

  useEffect(() => {
    if (!selectedPermission) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setSelectedPermission(null);
      }
    };

    window.addEventListener("keydown", handleKeyDown);

    return () => {
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, [selectedPermission]);

  useEffect(() => {
    let mounted = true;

    const loadPermissions = async () => {
      try {
        const response = await adminService.getPermissions(
          pageNumber,
          PAGE_SIZE,
        );

        if (!mounted) return;

        setPermissions(response.items);
        setTotalPages(Math.max(response.totalPages, 1));
        setTotalCount(response.totalCount);
        setError("");
      } catch {
        if (mounted) {
          setError("Failed to load permission requests. Please try again.");
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    };

    void loadPermissions();

    return () => {
      mounted = false;
    };
  }, [pageNumber, reloadKey]);

  const filteredPermissions = useMemo(() => {
    const normalizedSearch = search.trim().toLowerCase();

    return permissions.filter((permission) => {
      const matchesSearch =
        !normalizedSearch ||
        [
          permission.permissionId.toString(),
          permission.doctorName,
          permission.doctorEmail,
          permission.patientName,
          permission.patientEmail,
          permission.reason ?? "",
          permission.status,
        ]
          .join(" ")
          .toLowerCase()
          .includes(normalizedSearch);

      const matchesStatus =
        statusFilter === "All" ||
        permission.status.toLowerCase() === statusFilter.toLowerCase();

      return matchesSearch && matchesStatus;
    });
  }, [permissions, search, statusFilter]);

  const statusCounts = useMemo(
    () => ({
      pending: permissions.filter(
        (item) => item.status.toLowerCase() === "pending",
      ).length,
      approved: permissions.filter(
        (item) => item.status.toLowerCase() === "approved",
      ).length,
      rejected: permissions.filter(
        (item) => item.status.toLowerCase() === "rejected",
      ).length,
      other: permissions.filter(
        (item) =>
          !["pending", "approved", "rejected"].includes(
            item.status.toLowerCase(),
          ),
      ).length,
    }),
    [permissions],
  );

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
            Permissions Management
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            View and monitor permission requests between doctors and patients.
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

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Total Requests</p>
            <div className="rounded-lg bg-blue-50 p-2 text-blue-600">
              <ShieldCheck size={19} />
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
              <Clock size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-amber-600">
            {statusCounts.pending}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Approved on This Page</p>
            <div className="rounded-lg bg-emerald-50 p-2 text-emerald-600">
              <CheckCircle2 size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-emerald-600">
            {statusCounts.approved}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Other Statuses on This Page</p>
            <div className="rounded-lg bg-slate-100 p-2 text-slate-600">
              <Ban size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-slate-600">
            {statusCounts.rejected + statusCounts.other}
          </p>
        </div>
      </div>

      <div className="rounded-xl border border-slate-200 bg-white shadow-sm">
        <div className="flex flex-col gap-4 border-b border-slate-100 p-5 xl:flex-row xl:items-center xl:justify-between">
          <div>
            <h2 className="font-semibold text-[#101B38]">
              Permission Requests
            </h2>
            <p className="mt-1 text-sm text-slate-500">
              Review request details and their current status.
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
                placeholder="Search requests..."
                className="w-full rounded-lg border border-slate-200 py-2.5 pl-10 pr-4 text-sm outline-none transition focus:border-[#287C83] sm:w-64"
              />
            </div>

            <select
              value={statusFilter}
              onChange={(event) => setStatusFilter(event.target.value)}
              className="rounded-lg border border-slate-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none transition focus:border-[#287C83]"
              aria-label="Filter by status"
            >
              <option value="All">All Statuses</option>
              <option value="Pending">Pending</option>
              <option value="Approved">Approved</option>
              <option value="Rejected">Rejected</option>
              <option value="Revoked">Revoked</option>
              <option value="Expired">Expired</option>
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
                <th className="px-5 py-4 font-semibold">Doctor</th>
                <th className="px-5 py-4 font-semibold">Patient</th>
                <th className="px-5 py-4 font-semibold">Request ID</th>
                <th className="px-5 py-4 font-semibold">Created Date</th>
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
                    Loading permission requests...
                  </td>
                </tr>
              ) : filteredPermissions.length === 0 ? (
                <tr>
                  <td
                    colSpan={6}
                    className="px-5 py-12 text-center text-slate-500"
                  >
                    No permission requests found.
                  </td>
                </tr>
              ) : (
                filteredPermissions.map((permission) => (
                  <tr
                    key={permission.permissionId}
                    className="transition hover:bg-slate-50/70"
                  >
                    <td className="px-5 py-4">
                      <div className="flex items-center gap-3">
                        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-purple-50 text-xs font-bold text-purple-700">
                          {getInitials(permission.doctorName)}
                        </div>
                        <div>
                          <p className="font-semibold text-[#101B38]">
                            {permission.doctorName}
                          </p>
                          <p className="mt-1 text-xs text-slate-500">
                            {permission.doctorEmail}
                          </p>
                        </div>
                      </div>
                    </td>

                    <td className="px-5 py-4">
                      <div className="flex items-center gap-3">
                        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-blue-50 text-xs font-bold text-blue-700">
                          {getInitials(permission.patientName)}
                        </div>
                        <div>
                          <p className="font-semibold text-[#101B38]">
                            {permission.patientName}
                          </p>
                          <p className="mt-1 text-xs text-slate-500">
                            {permission.patientEmail}
                          </p>
                        </div>
                      </div>
                    </td>

                    <td className="px-5 py-4 font-medium text-slate-600">
                      #{permission.permissionId}
                    </td>

                    <td className="whitespace-nowrap px-5 py-4 text-slate-600">
                      {formatDate(permission.createdAt)}
                    </td>

                    <td className="px-5 py-4">
                      <span
                        className={`inline-flex items-center gap-1.5 rounded-full px-3 py-1 text-xs font-semibold ${getStatusStyle(
                          permission.status,
                        )}`}
                      >
                        {getStatusIcon(permission.status)}
                        {permission.status}
                      </span>
                    </td>

                    <td className="px-5 py-4 text-right">
                      <button
                        onClick={() => setSelectedPermission(permission)}
                        className="inline-flex items-center gap-1.5 rounded-lg bg-slate-100 px-3 py-2 text-xs font-semibold text-[#101B38] transition hover:bg-slate-200"
                      >
                        <Eye size={14} />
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
            Page {pageNumber} of {totalPages} · {totalCount} requests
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

      {selectedPermission && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-[#101B38]/50 p-4"
          onClick={() => setSelectedPermission(null)}
        >
          <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="permission-details-title"
            className="max-h-[90vh] w-full max-w-xl overflow-y-auto rounded-2xl bg-white p-6 shadow-xl"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="flex items-start justify-between">
              <div>
                <h2
                  id="permission-details-title"
                  className="text-xl font-bold text-[#101B38]"
                >
                  Permission Request Details
                </h2>
                <p className="mt-1 text-sm text-slate-500">
                  Request #{selectedPermission.permissionId}
                </p>
              </div>

              <button
                onClick={() => setSelectedPermission(null)}
                className="rounded-lg p-2 text-slate-400 transition hover:bg-slate-100 hover:text-slate-700"
                aria-label="Close details"
              >
                <X size={20} />
              </button>
            </div>

            <div className="mt-5">
              <span
                className={`inline-flex items-center gap-1.5 rounded-full px-3 py-1.5 text-xs font-semibold ${getStatusStyle(
                  selectedPermission.status,
                )}`}
              >
                {getStatusIcon(selectedPermission.status)}
                {selectedPermission.status}
              </span>
            </div>

            <div className="mt-5 grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div className="rounded-xl bg-purple-50 p-4">
                <p className="text-xs font-medium text-purple-600">
                  Requesting Doctor
                </p>
                <p className="mt-2 font-bold text-[#101B38]">
                  {selectedPermission.doctorName}
                </p>
                <p className="mt-1 break-all text-xs text-slate-500">
                  {selectedPermission.doctorEmail}
                </p>
                <p className="mt-2 text-xs text-slate-500">
                  Doctor ID: #{selectedPermission.doctorId}
                </p>
              </div>

              <div className="rounded-xl bg-blue-50 p-4">
                <p className="text-xs font-medium text-blue-600">
                  Patient
                </p>
                <p className="mt-2 font-bold text-[#101B38]">
                  {selectedPermission.patientName}
                </p>
                <p className="mt-1 break-all text-xs text-slate-500">
                  {selectedPermission.patientEmail}
                </p>
                <p className="mt-2 text-xs text-slate-500">
                  Patient ID: #{selectedPermission.patientId}
                </p>
              </div>
            </div>

            <div className="mt-6 space-y-4">
              <div>
                <p className="text-xs text-slate-500">Reason for Request</p>
                <p className="mt-1 rounded-lg bg-slate-50 p-3 text-sm text-slate-700">
                  {getValue(selectedPermission.reason)}
                </p>
              </div>

              <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                <div>
                  <p className="text-xs text-slate-500">Created Date</p>
                  <p className="mt-1 text-sm font-medium text-slate-700">
                    {formatDate(selectedPermission.createdAt)}
                  </p>
                </div>

                <div>
                  <p className="text-xs text-slate-500">Responded Date</p>
                  <p className="mt-1 text-sm font-medium text-slate-700">
                    {formatDate(selectedPermission.respondedAt)}
                  </p>
                </div>

                <div className="sm:col-span-2">
                  <p className="text-xs text-slate-500">Expiration Date</p>
                  <p className="mt-1 text-sm font-medium text-slate-700">
                    {formatDate(selectedPermission.expiresAt)}
                  </p>
                </div>
              </div>
            </div>

            <div className="mt-6 rounded-lg border border-blue-100 bg-blue-50 px-4 py-3 text-xs leading-5 text-blue-700">
              This page is for monitoring only. Permission decisions remain
              under the patient's control.
            </div>

            <button
              onClick={() => setSelectedPermission(null)}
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
