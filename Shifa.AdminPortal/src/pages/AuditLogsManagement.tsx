
import { useCallback, useEffect, useMemo, useState } from "react";
import {
  ChevronLeft,
  ChevronRight,
  RefreshCw,
  Search,
  X,
  Activity,
  ShieldCheck,
  Users,
  Eye,
} from "lucide-react";

import { adminService } from "../services/adminService";
import type { AuditLog } from "../types/admin";

const PAGE_SIZE = 10;

function formatDate(value: string) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return "Unknown date";

  return date.toLocaleString("en", {
    year: "numeric",
    month: "short",
    day: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  });
}

function getValue(value: string | null) {
  return value?.trim() || "Not provided";
}

function getActionStyle(action: string) {
  const value = action.toLowerCase();

  if (value.includes("delete") || value.includes("reject")) {
    return "bg-red-50 text-red-700";
  }

  if (value.includes("create") || value.includes("add")) {
    return "bg-emerald-50 text-emerald-700";
  }

  if (value.includes("update") || value.includes("change")) {
    return "bg-blue-50 text-blue-700";
  }

  return "bg-slate-100 text-slate-700";
}

export default function AuditLogsManagement() {
  const [logs, setLogs] = useState<AuditLog[]>([]);
  const [pageNumber, setPageNumber] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);

  const [search, setSearch] = useState("");
  const [actionFilter, setActionFilter] = useState("All");
  const [entityFilter, setEntityFilter] = useState("All");

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

  const [selectedLog, setSelectedLog] = useState<AuditLog | null>(null);

  useEffect(() => {
    if (!selectedLog) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") setSelectedLog(null);
    };

    window.addEventListener("keydown", handleKeyDown);
    return () => window.removeEventListener("keydown", handleKeyDown);
  }, [selectedLog]);

  useEffect(() => {
    let mounted = true;

    const loadLogs = async () => {
      try {
        const response = await adminService.getAuditLogs(
          pageNumber,
          PAGE_SIZE,
        );

        if (!mounted) return;

        setLogs(response.items);
        setTotalPages(response.totalPages);
        setTotalCount(response.totalCount);
        setError("");
      } catch {
        if (mounted) {
          setError("Failed to load audit logs. Please try again.");
        }
      } finally {
        if (mounted) setLoading(false);
      }
    };

    void loadLogs();

    return () => {
      mounted = false;
    };
  }, [pageNumber, reloadKey]);

  const actionOptions = useMemo(
    () => [...new Set(logs.map((log) => log.action).filter(Boolean))],
    [logs],
  );

  const entityOptions = useMemo(
    () => [...new Set(logs.map((log) => log.entityName).filter(Boolean))],
    [logs],
  );

  const filteredLogs = useMemo(() => {
    const normalizedSearch = search.trim().toLowerCase();

    return logs.filter((log) => {
      const matchesSearch =
        !normalizedSearch ||
        [
          log.id,
          log.userId,
          log.action,
          log.entityName,
          log.entityId,
          log.details,
          log.ipAddress,
        ]
          .join(" ")
          .toLowerCase()
          .includes(normalizedSearch);

      const matchesAction =
        actionFilter === "All" || log.action === actionFilter;

      const matchesEntity =
        entityFilter === "All" || log.entityName === entityFilter;

      return matchesSearch && matchesAction && matchesEntity;
    });
  }, [logs, search, actionFilter, entityFilter]);

  const uniqueUsers = new Set(
    logs.map((log) => log.userId).filter((id) => id !== null),
  ).size;

  const uniqueActions = new Set(logs.map((log) => log.action)).size;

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
            Audit Logs
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            Monitor administrative activities and review system events.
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
            <p className="text-sm text-slate-500">Total Log Entries</p>
            <div className="rounded-lg bg-blue-50 p-2 text-blue-600">
              <Activity size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-[#101B38]">
            {totalCount}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Actions on This Page</p>
            <div className="rounded-lg bg-emerald-50 p-2 text-emerald-600">
              <ShieldCheck size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-emerald-600">
            {uniqueActions}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Users on This Page</p>
            <div className="rounded-lg bg-purple-50 p-2 text-purple-600">
              <Users size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-purple-600">
            {uniqueUsers}
          </p>
        </div>
      </div>

      <div className="rounded-xl border border-slate-200 bg-white shadow-sm">
        <div className="flex flex-col gap-4 border-b border-slate-100 p-5">
          <div>
            <h2 className="font-semibold text-[#101B38]">
              System Activity History
            </h2>
            <p className="mt-1 text-sm text-slate-500">
              Search and filter recorded administrative activities.
            </p>
          </div>

          <div className="flex flex-col gap-3 lg:flex-row">
            <div className="relative flex-1">
              <Search
                size={17}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                type="text"
                value={search}
                onChange={(event) => setSearch(event.target.value)}
                placeholder="Search actions, users, entities, IP..."
                className="w-full rounded-lg border border-slate-200 py-2.5 pl-10 pr-4 text-sm outline-none transition focus:border-[#287C83]"
              />
            </div>

            <select
              value={actionFilter}
              onChange={(event) => setActionFilter(event.target.value)}
              className="rounded-lg border border-slate-200 bg-white px-3 py-2.5 text-sm text-slate-600 outline-none focus:border-[#287C83]"
            >
              <option value="All">All Actions</option>
              {actionOptions.map((action) => (
                <option key={action} value={action}>
                  {action}
                </option>
              ))}
            </select>

            <select
              value={entityFilter}
              onChange={(event) => setEntityFilter(event.target.value)}
              className="rounded-lg border border-slate-200 bg-white px-3 py-2.5 text-sm text-slate-600 outline-none focus:border-[#287C83]"
            >
              <option value="All">All Entities</option>
              {entityOptions.map((entity) => (
                <option key={entity} value={entity}>
                  {entity}
                </option>
              ))}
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
          <table className="w-full min-w-[950px] text-left text-sm">
            <thead className="bg-slate-50 text-xs uppercase tracking-wider text-slate-500">
              <tr>
                <th className="px-5 py-4 font-semibold">Action</th>
                <th className="px-5 py-4 font-semibold">User ID</th>
                <th className="px-5 py-4 font-semibold">Entity</th>
                <th className="px-5 py-4 font-semibold">Entity ID</th>
                <th className="px-5 py-4 font-semibold">Date & Time</th>
                <th className="px-5 py-4 text-right font-semibold">
                  Details
                </th>
              </tr>
            </thead>

            <tbody className="divide-y divide-slate-100">
              {loading ? (
                <tr>
                  <td colSpan={6} className="px-5 py-12 text-center text-slate-500">
                    Loading audit logs...
                  </td>
                </tr>
              ) : filteredLogs.length === 0 ? (
                <tr>
                  <td colSpan={6} className="px-5 py-12 text-center text-slate-500">
                    No audit logs found.
                  </td>
                </tr>
              ) : (
                filteredLogs.map((log) => (
                  <tr key={log.id} className="transition hover:bg-slate-50/70">
                    <td className="px-5 py-4">
                      <span className={`inline-flex rounded-full px-3 py-1 text-xs font-semibold ${getActionStyle(log.action)}`}>
                        {log.action}
                      </span>
                    </td>

                    <td className="px-5 py-4 text-slate-600">
                      {log.userId === null ? "System" : `#${log.userId}`}
                    </td>

                    <td className="px-5 py-4 text-slate-600">
                      {getValue(log.entityName)}
                    </td>

                    <td className="px-5 py-4 text-slate-600">
                      {getValue(log.entityId)}
                    </td>

                    <td className="whitespace-nowrap px-5 py-4 text-slate-600">
                      {formatDate(log.timestamp)}
                    </td>

                    <td className="px-5 py-4 text-right">
                      <button
                        onClick={() => setSelectedLog(log)}
                        className="inline-flex items-center gap-2 rounded-lg bg-slate-100 px-3 py-2 text-xs font-semibold text-[#101B38] transition hover:bg-slate-200"
                      >
                        <Eye size={14} />
                        View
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
            Page {pageNumber} of {totalPages} · {totalCount} log entries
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

      {selectedLog && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-[#101B38]/50 p-4"
          onClick={() => setSelectedLog(null)}
        >
          <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="audit-log-title"
            className="max-h-[90vh] w-full max-w-xl overflow-y-auto rounded-2xl bg-white p-6 shadow-xl"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="flex items-start justify-between">
              <div>
                <h2 id="audit-log-title" className="text-xl font-bold text-[#101B38]">
                  Audit Log Details
                </h2>
                <p className="mt-1 text-sm text-slate-500">
                  Log entry #{selectedLog.id}
                </p>
              </div>

              <button
                onClick={() => setSelectedLog(null)}
                className="rounded-lg p-2 text-slate-400 transition hover:bg-slate-100 hover:text-slate-700"
                aria-label="Close details"
              >
                <X size={20} />
              </button>
            </div>

            <div className="mt-6 rounded-xl bg-slate-50 p-4">
              <p className="text-xs text-slate-500">Action</p>
              <span className={`mt-2 inline-flex rounded-full px-3 py-1 text-xs font-semibold ${getActionStyle(selectedLog.action)}`}>
                {selectedLog.action}
              </span>
            </div>

            <div className="mt-6 grid grid-cols-1 gap-5 sm:grid-cols-2">
              <div>
                <p className="text-xs text-slate-500">User ID</p>
                <p className="mt-1 font-semibold text-slate-700">
                  {selectedLog.userId ?? "System"}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">Entity</p>
                <p className="mt-1 font-semibold text-slate-700">
                  {getValue(selectedLog.entityName)}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">Entity ID</p>
                <p className="mt-1 font-semibold text-slate-700">
                  {getValue(selectedLog.entityId)}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">IP Address</p>
                <p className="mt-1 font-semibold text-slate-700">
                  {getValue(selectedLog.ipAddress)}
                </p>
              </div>

              <div className="sm:col-span-2">
                <p className="text-xs text-slate-500">Date & Time</p>
                <p className="mt-1 font-semibold text-slate-700">
                  {formatDate(selectedLog.timestamp)}
                </p>
              </div>

              <div className="sm:col-span-2">
                <p className="text-xs text-slate-500">Details</p>
                <p className="mt-1 whitespace-pre-wrap break-words rounded-lg bg-slate-50 p-3 text-sm text-slate-700">
                  {getValue(selectedLog.details)}
                </p>
              </div>
            </div>

            <div className="mt-6 rounded-lg border border-blue-100 bg-blue-50 p-3 text-xs text-blue-800">
              Audit logs are read-only records. They cannot be modified or deleted from this page.
            </div>

            <button
              onClick={() => setSelectedLog(null)}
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
