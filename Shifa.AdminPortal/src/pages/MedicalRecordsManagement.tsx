
import { useCallback, useEffect, useMemo, useState } from "react";
import {
  ChevronLeft,
  ChevronRight,
  RefreshCw,
  Search,
  X,
  FileText,
  Stethoscope,
  Paperclip,
  Eye,
  CalendarDays,
  UserRound,
} from "lucide-react";

import { adminService } from "../services/adminService";
import type { AdminMedicalRecord } from "../types/admin";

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

function getValue(value: string | null) {
  return value?.trim() || "Not provided";
}

function getStatusStyle(status: string) {
  switch (status.toLowerCase()) {
    case "published":
      return "bg-emerald-50 text-emerald-700";

    case "draft":
      return "bg-amber-50 text-amber-700";

    case "archived":
      return "bg-slate-100 text-slate-700";

    default:
      return "bg-blue-50 text-blue-700";
  }
}

export default function MedicalRecordsManagement() {
  const [records, setRecords] = useState<AdminMedicalRecord[]>([]);
  const [pageNumber, setPageNumber] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);

  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("All");

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

  const [selectedRecord, setSelectedRecord] =
    useState<AdminMedicalRecord | null>(null);

  useEffect(() => {
    if (!selectedRecord) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setSelectedRecord(null);
      }
    };

    window.addEventListener("keydown", handleKeyDown);

    return () => {
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, [selectedRecord]);

  useEffect(() => {
    let mounted = true;

    const loadRecords = async () => {
      try {
        const response = await adminService.getMedicalRecords(
          pageNumber,
          PAGE_SIZE,
        );

        if (!mounted) return;

        setRecords(response.items);
        setTotalPages(response.totalPages);
        setTotalCount(response.totalCount);
        setError("");
      } catch {
        if (mounted) {
          setError("Failed to load medical records. Please try again.");
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    };

    void loadRecords();

    return () => {
      mounted = false;
    };
  }, [pageNumber, reloadKey]);

  const filteredRecords = useMemo(() => {
    const normalizedSearch = search.trim().toLowerCase();

    return records.filter((record) => {
      const matchesSearch =
        !normalizedSearch ||
        [
          record.recordId.toString(),
          record.patientName,
          record.patientEmail,
          record.doctorName,
          record.doctorEmail,
          record.title,
          record.diagnosis,
        ]
          .join(" ")
          .toLowerCase()
          .includes(normalizedSearch);

      const matchesStatus =
        statusFilter === "All" ||
        record.status.toLowerCase() === statusFilter.toLowerCase();

      return matchesSearch && matchesStatus;
    });
  }, [records, search, statusFilter]);

  const publishedCount = records.filter(
    (record) => record.status.toLowerCase() === "published",
  ).length;

  const totalFiles = records.reduce(
    (total, record) => total + record.filesCount,
    0,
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
            Medical Records Management
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            View and monitor medical records created by doctors.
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
            <p className="text-sm text-slate-500">Total Medical Records</p>
            <div className="rounded-lg bg-blue-50 p-2 text-blue-600">
              <FileText size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-[#101B38]">
            {totalCount}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Published on This Page</p>
            <div className="rounded-lg bg-emerald-50 p-2 text-emerald-600">
              <FileText size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-emerald-600">
            {publishedCount}
          </p>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <p className="text-sm text-slate-500">Attached Files on This Page</p>
            <div className="rounded-lg bg-purple-50 p-2 text-purple-600">
              <Paperclip size={19} />
            </div>
          </div>
          <p className="mt-3 text-2xl font-bold text-purple-600">
            {totalFiles}
          </p>
        </div>
      </div>

      <div className="rounded-xl border border-slate-200 bg-white shadow-sm">
        <div className="flex flex-col gap-4 border-b border-slate-100 p-5 xl:flex-row xl:items-center xl:justify-between">
          <div>
            <h2 className="font-semibold text-[#101B38]">
              Medical Records
            </h2>
            <p className="mt-1 text-sm text-slate-500">
              Search records and review their details.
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
                placeholder="Search records..."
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
              <option value="Published">Published</option>
              <option value="Draft">Draft</option>
              <option value="Archived">Archived</option>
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
          <table className="w-full min-w-[1050px] text-left text-sm">
            <thead className="bg-slate-50 text-xs uppercase tracking-wider text-slate-500">
              <tr>
                <th className="px-5 py-4 font-semibold">Record</th>
                <th className="px-5 py-4 font-semibold">Patient</th>
                <th className="px-5 py-4 font-semibold">Doctor</th>
                <th className="px-5 py-4 font-semibold">Record Date</th>
                <th className="px-5 py-4 font-semibold">Files</th>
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
                    Loading medical records...
                  </td>
                </tr>
              ) : filteredRecords.length === 0 ? (
                <tr>
                  <td
                    colSpan={7}
                    className="px-5 py-12 text-center text-slate-500"
                  >
                    No medical records found.
                  </td>
                </tr>
              ) : (
                filteredRecords.map((record) => (
                  <tr
                    key={record.recordId}
                    className="transition hover:bg-slate-50/70"
                  >
                    <td className="px-5 py-4">
                      <div className="flex items-center gap-3">
                        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                          <FileText size={18} />
                        </div>
                        <div>
                          <p className="font-semibold text-[#101B38]">
                            {record.title}
                          </p>
                          <p className="mt-1 text-xs text-slate-500">
                            Record #{record.recordId}
                          </p>
                        </div>
                      </div>
                    </td>

                    <td className="px-5 py-4">
                      <p className="font-semibold text-[#101B38]">
                        {record.patientName}
                      </p>
                      <p className="mt-1 text-xs text-slate-500">
                        {record.patientEmail}
                      </p>
                    </td>

                    <td className="px-5 py-4">
                      <p className="font-semibold text-[#101B38]">
                        {record.doctorName}
                      </p>
                      <p className="mt-1 text-xs text-slate-500">
                        {record.doctorEmail}
                      </p>
                    </td>

                    <td className="whitespace-nowrap px-5 py-4 text-slate-600">
                      {formatDate(record.recordDate)}
                    </td>

                    <td className="px-5 py-4">
                      <span className="inline-flex items-center gap-1.5 rounded-lg bg-purple-50 px-2.5 py-1.5 text-xs font-semibold text-purple-700">
                        <Paperclip size={13} />
                        {record.filesCount}
                      </span>
                    </td>

                    <td className="px-5 py-4">
                      <span
                        className={`inline-flex rounded-full px-3 py-1 text-xs font-semibold ${getStatusStyle(
                          record.status,
                        )}`}
                      >
                        {record.status}
                      </span>
                    </td>

                    <td className="px-5 py-4 text-right">
                      <button
                        onClick={() => setSelectedRecord(record)}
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
            Page {pageNumber} of {totalPages} · {totalCount} records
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

      {selectedRecord && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-[#101B38]/50 p-4"
          onClick={() => setSelectedRecord(null)}
        >
          <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="record-details-title"
            className="max-h-[90vh] w-full max-w-2xl overflow-y-auto rounded-2xl bg-white p-6 shadow-xl"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="flex items-start justify-between">
              <div>
                <h2
                  id="record-details-title"
                  className="text-xl font-bold text-[#101B38]"
                >
                  Medical Record Details
                </h2>
                <p className="mt-1 text-sm text-slate-500">
                  Record #{selectedRecord.recordId}
                </p>
              </div>

              <button
                onClick={() => setSelectedRecord(null)}
                className="rounded-lg p-2 text-slate-400 transition hover:bg-slate-100 hover:text-slate-700"
                aria-label="Close details"
              >
                <X size={20} />
              </button>
            </div>

            <div className="mt-5 flex flex-wrap items-center justify-between gap-3 rounded-xl bg-slate-50 p-4">
              <div>
                <p className="text-xs text-slate-500">Record Title</p>
                <h3 className="mt-1 font-bold text-[#101B38]">
                  {selectedRecord.title}
                </h3>
              </div>

              <span
                className={`inline-flex rounded-full px-3 py-1 text-xs font-semibold ${getStatusStyle(
                  selectedRecord.status,
                )}`}
              >
                {selectedRecord.status}
              </span>
            </div>

            <div className="mt-5 grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div className="rounded-xl bg-blue-50 p-4">
                <div className="flex items-center gap-2 text-blue-700">
                  <UserRound size={17} />
                  <p className="text-xs font-semibold">Patient Information</p>
                </div>
                <p className="mt-3 font-bold text-[#101B38]">
                  {selectedRecord.patientName}
                </p>
                <p className="mt-1 break-all text-xs text-slate-500">
                  {selectedRecord.patientEmail}
                </p>
                <p className="mt-3 text-xs text-slate-500">
                  Patient ID: #{selectedRecord.patientId}
                </p>
              </div>

              <div className="rounded-xl bg-purple-50 p-4">
                <div className="flex items-center gap-2 text-purple-700">
                  <Stethoscope size={17} />
                  <p className="text-xs font-semibold">Doctor Information</p>
                </div>
                <p className="mt-3 font-bold text-[#101B38]">
                  {selectedRecord.doctorName}
                </p>
                <p className="mt-1 break-all text-xs text-slate-500">
                  {selectedRecord.doctorEmail}
                </p>
                <p className="mt-3 text-xs text-slate-500">
                  Doctor ID: #{selectedRecord.doctorId}
                </p>
              </div>
            </div>

            <div className="mt-6 space-y-4">
              <div>
                <p className="text-xs font-semibold text-slate-500">
                  Diagnosis
                </p>
                <p className="mt-2 rounded-lg bg-slate-50 p-3 text-sm text-slate-700">
                  {getValue(selectedRecord.diagnosis)}
                </p>
              </div>

              <div>
                <p className="text-xs font-semibold text-slate-500">
                  Description
                </p>
                <p className="mt-2 rounded-lg bg-slate-50 p-3 text-sm leading-6 text-slate-700">
                  {getValue(selectedRecord.description)}
                </p>
              </div>

              <div>
                <p className="text-xs font-semibold text-slate-500">
                  Treatment
                </p>
                <p className="mt-2 rounded-lg bg-slate-50 p-3 text-sm leading-6 text-slate-700">
                  {getValue(selectedRecord.treatment)}
                </p>
              </div>

              <div>
                <p className="text-xs font-semibold text-slate-500">
                  Prescription
                </p>
                <p className="mt-2 rounded-lg bg-slate-50 p-3 text-sm leading-6 text-slate-700">
                  {getValue(selectedRecord.prescription)}
                </p>
              </div>

              <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                <div>
                  <div className="flex items-center gap-2 text-slate-500">
                    <CalendarDays size={15} />
                    <p className="text-xs">Record Date</p>
                  </div>
                  <p className="mt-1 text-sm font-medium text-slate-700">
                    {formatDate(selectedRecord.recordDate)}
                  </p>
                </div>

                <div>
                  <div className="flex items-center gap-2 text-slate-500">
                    <CalendarDays size={15} />
                    <p className="text-xs">Created At</p>
                  </div>
                  <p className="mt-1 text-sm font-medium text-slate-700">
                    {formatDate(selectedRecord.createdAt)}
                  </p>
                </div>
              </div>

              <div className="rounded-xl border border-purple-100 bg-purple-50 p-4">
                <div className="flex items-center gap-2 text-purple-700">
                  <Paperclip size={17} />
                  <p className="text-sm font-semibold">Attached Files</p>
                </div>
                <p className="mt-2 text-sm text-purple-800">
                  {selectedRecord.filesCount} file(s) attached to this record.
                </p>
                <p className="mt-1 text-xs text-purple-600">
                  File access is not available from this admin page.
                </p>
              </div>
            </div>

            <div className="mt-6 rounded-lg border border-blue-100 bg-blue-50 px-4 py-3 text-xs leading-5 text-blue-700">
              This page is for administrative review only. Medical records
              cannot be edited or deleted here.
            </div>

            <button
              onClick={() => setSelectedRecord(null)}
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
