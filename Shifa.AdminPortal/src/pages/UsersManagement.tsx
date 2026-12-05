
import { useEffect, useState } from "react";
import {
  RefreshCw,
  Search,
  UserCheck,
  UserX,
} from "lucide-react";

import { adminService } from "../services/adminService";
import type { AdminUser } from "../types/admin";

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

export default function UsersManagement() {
  const [users, setUsers] = useState<AdminUser[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [processingId, setProcessingId] = useState<number | null>(null);
  const [searchTerm, setSearchTerm] = useState("");
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(10);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [hasPreviousPage, setHasPreviousPage] = useState(false);
  const [hasNextPage, setHasNextPage] = useState(false);
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    let isMounted = true;

    async function loadUsers() {
      try {
        const response = await adminService.getUsers(
          pageNumber,
          pageSize,
        );

        if (isMounted) {
          setUsers(response.items);
          setTotalCount(response.totalCount);
          setTotalPages(response.totalPages);
          setHasPreviousPage(response.hasPreviousPage);
          setHasNextPage(response.hasNextPage);
        }
      } catch {
        if (isMounted) {
          setError("Unable to load users.");
        }
      } finally {
        if (isMounted) {
          setLoading(false);
        }
      }
    }

    void loadUsers();

    return () => {
      isMounted = false;
    };
  }, [pageNumber, pageSize, reloadKey]);

  const handleStatusChange = async (user: AdminUser) => {
    try {
      setProcessingId(user.userId);
      setError(null);

      await adminService.updateUserStatus(
        user.userId,
        !user.isActive,
      );

      setUsers((previous) =>
        previous.map((item) =>
          item.userId === user.userId
            ? { ...item, isActive: !item.isActive }
            : item,
        ),
      );
    } catch {
      setError("Unable to update the user's status.");
    } finally {
      setProcessingId(null);
    }
  };

  const handleRefresh = () => {
    setLoading(true);
    setError(null);
    setReloadKey((previous) => previous + 1);
  };

  const filteredUsers = users.filter((user) => {
    const fullName = `${user.firstName} ${user.lastName}`.toLowerCase();

    return (
      fullName.includes(searchTerm.toLowerCase()) ||
      user.email.toLowerCase().includes(searchTerm.toLowerCase()) ||
      user.role.toLowerCase().includes(searchTerm.toLowerCase())
    );
  });

  return (
    <section className="min-w-0 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-5 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h3 className="text-base font-bold text-[#101B38]">
            Users Management
          </h3>
          <p className="mt-1 text-xs text-slate-500">
            View users and manage their account status.
          </p>
        </div>

        <button
          onClick={handleRefresh}
          disabled={loading}
          aria-label="Refresh users"
          className="self-end rounded-lg p-2 text-slate-500 transition-colors hover:bg-slate-100 hover:text-blue-600 disabled:opacity-50 sm:self-auto"
        >
          <RefreshCw
            size={17}
            className={loading ? "animate-spin" : ""}
          />
        </button>
      </div>

      <div className="mb-5 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div className="relative w-full sm:max-w-sm">
          <Search
            size={17}
            className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
          />
          <input
            type="text"
            value={searchTerm}
            onChange={(event) => setSearchTerm(event.target.value)}
            placeholder="Search name, email or role..."
            className="w-full rounded-lg border border-slate-200 py-2.5 pl-10 pr-3 text-sm outline-none transition focus:border-blue-400 focus:ring-2 focus:ring-blue-100"
          />
        </div>

        <p className="text-xs text-slate-500">
          Total users: <span className="font-semibold text-slate-700">{totalCount}</span>
        </p>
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
          Loading users...
        </p>
      ) : filteredUsers.length === 0 ? (
        <p className="py-8 text-center text-sm text-slate-500">
          No users found.
        </p>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full min-w-[760px] text-left text-xs">
            <thead>
              <tr className="bg-blue-50 text-slate-700">
                <th className="px-3 py-3 font-semibold">User</th>
                <th className="px-3 py-3 font-semibold">Role</th>
                <th className="px-3 py-3 font-semibold">Joined</th>
                <th className="px-3 py-3 font-semibold">Status</th>
                <th className="px-3 py-3 font-semibold">Actions</th>
              </tr>
            </thead>

            <tbody>
              {filteredUsers.map((user) => {
                const isProcessing = processingId === user.userId;

                return (
                  <tr
                    key={user.userId}
                    className="border-b border-slate-100 transition-colors hover:bg-slate-50/70"
                  >
                    <td className="px-3 py-3">
                      <div className="flex items-center gap-2.5">
                        <div className="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-blue-100 text-[10px] font-bold text-blue-700">
                          {getInitials(user.firstName, user.lastName)}
                        </div>

                        <div>
                          <p className="whitespace-nowrap font-semibold text-slate-800">
                            {user.firstName} {user.lastName}
                          </p>
                          <p className="text-slate-500">{user.email}</p>
                        </div>
                      </div>
                    </td>

                    <td className="px-3 py-3">
                      <span className="rounded-full bg-blue-50 px-2.5 py-1 font-medium text-blue-700">
                        {user.role}
                      </span>
                    </td>

                    <td className="whitespace-nowrap px-3 py-3 text-slate-600">
                      {formatDate(user.createdAt)}
                    </td>

                    <td className="px-3 py-3">
                      <span
                        className={`rounded-full px-2.5 py-1 font-medium ${
                          user.isActive
                            ? "bg-emerald-50 text-emerald-700"
                            : "bg-red-50 text-red-700"
                        }`}
                      >
                        {user.isActive ? "Active" : "Inactive"}
                      </span>
                    </td>

                    <td className="px-3 py-3">
                      <button
                        onClick={() => void handleStatusChange(user)}
                        disabled={processingId !== null}
                        className={`inline-flex items-center gap-1.5 rounded-md px-2.5 py-1.5 font-medium text-white transition-colors disabled:cursor-not-allowed disabled:opacity-50 ${
                          user.isActive
                            ? "bg-red-500 hover:bg-red-600"
                            : "bg-emerald-500 hover:bg-emerald-600"
                        }`}
                      >
                        {user.isActive ? (
                          <UserX size={14} />
                        ) : (
                          <UserCheck size={14} />
                        )}
                        {isProcessing
                          ? "Updating..."
                          : user.isActive
                            ? "Deactivate"
                            : "Activate"}
                      </button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}

      {!loading && totalPages > 1 && (
        <div className="mt-5 flex items-center justify-between border-t border-slate-100 pt-4">
          <p className="text-xs text-slate-500">
            Page {pageNumber} of {totalPages}
          </p>

          <div className="flex gap-2">
            <button
              onClick={() => setPageNumber((page) => page - 1)}
              disabled={!hasPreviousPage}
              className="rounded-lg border border-slate-200 px-3 py-2 text-xs font-medium text-slate-700 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-40"
            >
              Previous
            </button>

            <button
              onClick={() => setPageNumber((page) => page + 1)}
              disabled={!hasNextPage}
              className="rounded-lg border border-slate-200 px-3 py-2 text-xs font-medium text-slate-700 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-40"
            >
              Next
            </button>
          </div>
        </div>
      )}
    </section>
  );
}
