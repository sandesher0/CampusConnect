"use client";
// Ref: workflow.md §4 Architecture Patterns | Feature: Notification UI
import Link from "next/link";
import { useEffect, useRef, useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { notificationService } from "@/services/notificationService";
import { queryKeys } from "@/services/queryKeys";
import { useAuthStore } from "@/stores/authStore";
import { getApiErrorMessage } from "@/lib/apiError";
import type { Notification } from "@/types/notification";
import NotificationItem from "./NotificationItem";

const DROPDOWN_SIZE = 6;

export default function NotificationBell() {
  const { user } = useAuthStore();
  const queryClient = useQueryClient();
  const [open, setOpen] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const containerRef = useRef<HTMLDivElement>(null);
  const bellRef = useRef<HTMLButtonElement>(null);

  const enabled = Boolean(user);

  const unreadCountQuery = useQuery({
    queryKey: queryKeys.notifications.unreadCount(),
    queryFn: notificationService.getUnreadCount,
    enabled,
    refetchInterval: enabled ? 60_000 : false,
  });

  const listQuery = useQuery({
    queryKey: queryKeys.notifications.list({ unreadOnly: false, page: 1, pageSize: DROPDOWN_SIZE }),
    queryFn: () =>
      notificationService.getNotifications({ unreadOnly: false, page: 1, pageSize: DROPDOWN_SIZE }),
    enabled: enabled && open,
  });

  const invalidateNotifications = async () => {
    await queryClient.invalidateQueries({ queryKey: queryKeys.notifications.all() });
  };

  const markAllMutation = useMutation({
    mutationFn: notificationService.markAllAsRead,
    onSuccess: () => void invalidateNotifications(),
    onError: (err) => setError(getApiErrorMessage(err, "Failed to mark all notifications as read.")),
  });

  const unreadCount = unreadCountQuery.data?.count ?? 0;
  const notifications: Notification[] = listQuery.data?.items ?? [];

  useEffect(() => {
    function handleKeyDown(e: KeyboardEvent) {
      if (e.key === "Escape" && open) {
        setOpen(false);
        bellRef.current?.focus();
      }
    }

    function handleClickOutside(e: MouseEvent) {
      if (containerRef.current && !containerRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    }

    if (open) {
      document.addEventListener("keydown", handleKeyDown);
      document.addEventListener("mousedown", handleClickOutside);
    }
    return () => {
      document.removeEventListener("keydown", handleKeyDown);
      document.removeEventListener("mousedown", handleClickOutside);
    };
  }, [open]);

  if (!enabled) return null;

  return (
    <div className="relative" ref={containerRef}>
      <button
        ref={bellRef}
        type="button"
        onClick={() => {
          setError(null);
          setOpen((prev) => !prev);
        }}
        aria-haspopup="dialog"
        aria-expanded={open}
        aria-label={unreadCount > 0 ? `Notifications, ${unreadCount} unread` : "Notifications"}
        className="relative flex h-10 w-10 items-center justify-center rounded-full border border-border-btn bg-surface text-nav shadow-sm transition-all hover:bg-primary-tint hover:text-primary-on-tint hover:border-border-card-hover"
      >
        <svg className="h-5 w-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
          <path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9" />
          <path d="M13.73 21a2 2 0 0 1-3.46 0" />
        </svg>
        {unreadCount > 0 && (
          <span className="absolute -right-1 -top-1 flex min-w-[18px] items-center justify-center rounded-full bg-coral px-1 text-[10px] font-extrabold text-white shadow-sm">
            {unreadCount > 9 ? "9+" : unreadCount}
          </span>
        )}
      </button>

      {open && (
        <div
          role="dialog"
          aria-label="Notifications"
          className="absolute right-0 mt-2 w-[min(380px,calc(100vw-2rem))] overflow-hidden rounded-[22px] border border-border-card bg-surface shadow-[0_18px_40px_rgba(77,52,200,0.16)] animate-rise"
        >
          <div className="flex items-center justify-between border-b border-border-divider px-4 py-3">
            <div>
              <p className="text-sm font-extrabold text-ink">Notifications</p>
              <p className="text-[11px] font-semibold text-muted">
                {unreadCount > 0 ? `${unreadCount} unread` : "You're all caught up"}
              </p>
            </div>
            <div className="flex items-center gap-1">
              <Link
                href="/profile?tab=notifications"
                onClick={() => setOpen(false)}
                aria-label="Notification settings"
                title="Notification settings"
                className="rounded-full p-1.5 text-muted transition-colors hover:bg-primary-tint hover:text-primary"
              >
                <svg className="h-4 w-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                  <circle cx="12" cy="12" r="3" />
                  <path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 1 1-4 0v-.09a1.65 1.65 0 0 0-1.08-1.51 1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 1 1 0-4h.09a1.65 1.65 0 0 0 1.51-1.08 1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 1 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 1 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1Z" />
                </svg>
              </Link>
              <button
                type="button"
                onClick={() => markAllMutation.mutate()}
                disabled={unreadCount === 0 || markAllMutation.isPending}
                className="rounded-full px-3 py-1.5 text-xs font-bold text-primary hover:bg-primary-tint disabled:opacity-40 disabled:cursor-not-allowed"
              >
                {markAllMutation.isPending ? "Marking..." : "Mark all read"}
              </button>
            </div>
          </div>

          {error && (
            <div className="mx-3 mt-3 rounded-[12px] bg-coral-tint px-3 py-2 text-xs font-semibold text-status-warning-text" role="alert">
              {error}
            </div>
          )}

          <div className="max-h-[340px] overflow-y-auto p-2">
            {listQuery.isPending && (
              <div className="space-y-2 p-2">
                {[1, 2, 3].map((i) => (
                  <div key={i} className="flex gap-3 rounded-[16px] bg-primary-soft-tint/40 p-3">
                    <div className="h-9 w-9 shrink-0 animate-pulse rounded-[12px] bg-primary-soft-tint" />
                    <div className="flex-1 space-y-2">
                      <div className="h-3 w-2/3 animate-pulse rounded bg-primary-soft-tint" />
                      <div className="h-3 w-full animate-pulse rounded bg-primary-soft-tint" />
                    </div>
                  </div>
                ))}
              </div>
            )}

            {listQuery.isError && (
              <div className="p-4 text-center text-xs font-semibold text-status-warning-text">
                {getApiErrorMessage(listQuery.error, "Unable to load notifications.")}
              </div>
            )}

            {listQuery.isSuccess && notifications.length === 0 && (
              <div className="px-4 py-8 text-center">
                <p className="text-sm font-bold text-ink">Nothing here yet</p>
                <p className="mt-1 text-xs text-muted">Updates from your communities and events will appear here.</p>
              </div>
            )}

            {listQuery.isSuccess &&
              notifications.map((notification) => (
                <NotificationItem
                  key={notification.id}
                  notification={notification}
                  compact
                  onAction={(message, type) => {
                    if (type === "error") setError(message);
                  }}
                />
              ))}
          </div>

          <div className="border-t border-border-divider px-4 py-3 text-center">
            <Link
              href="/notifications"
              onClick={() => setOpen(false)}
              className="text-xs font-extrabold text-primary hover:underline"
            >
              View all notifications
            </Link>
          </div>
        </div>
      )}
    </div>
  );
}
