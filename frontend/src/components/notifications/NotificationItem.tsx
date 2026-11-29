"use client";
// Ref: workflow.md §4 Architecture Patterns | Feature: Notification UI
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { getApiErrorMessage } from "@/lib/apiError";
import { notificationService } from "@/services/notificationService";
import { queryKeys } from "@/services/queryKeys";
import type { Notification } from "@/types/notification";
import { formatNotificationTime, getNotificationHref } from "@/utils/notifications";
import NotificationIcon from "./NotificationIcon";

interface NotificationItemProps {
  notification: Notification;
  compact?: boolean;
  onAction?: (message: string, type: "success" | "error") => void;
}

export default function NotificationItem({
  notification,
  compact = false,
  onAction,
}: NotificationItemProps) {
  const router = useRouter();
  const queryClient = useQueryClient();
  const href = getNotificationHref(notification);

  const invalidateNotifications = async () => {
    await Promise.all([
      queryClient.invalidateQueries({ queryKey: queryKeys.notifications.all() }),
    ]);
  };

  const markReadMutation = useMutation({
    mutationFn: (id: string) => notificationService.markAsRead(id),
    onSuccess: () => void invalidateNotifications(),
    onError: (error) =>
      onAction?.(getApiErrorMessage(error, "Failed to mark notification as read."), "error"),
  });

  const deleteMutation = useMutation({
    mutationFn: (id: string) => notificationService.deleteNotification(id),
    onSuccess: () => void invalidateNotifications(),
    onError: (error) =>
      onAction?.(getApiErrorMessage(error, "Failed to delete notification."), "error"),
  });

  const handleOpen = () => {
    if (!notification.isRead) markReadMutation.mutate(notification.id);
    if (href) router.push(href);
  };

  return (
    <div
      className={`group relative flex gap-3 rounded-[16px] px-3 py-3 transition-colors ${
        notification.isRead ? "hover:bg-primary-soft-tint/40" : "bg-primary-soft-tint/60 hover:bg-primary-tint/60"
      }`}
    >
      {!notification.isRead && (
        <span
          className="absolute left-0 top-1/2 h-6 w-1 -translate-y-1/2 rounded-r-full bg-primary"
          aria-hidden="true"
        />
      )}

      <NotificationIcon type={notification.type} />

      <div className="min-w-0 flex-1">
        <button
          type="button"
          onClick={handleOpen}
          className="w-full text-left focus-visible:outline-none"
        >
          <div className="flex flex-wrap items-center gap-x-2 gap-y-1">
            <span className={`text-sm font-extrabold text-ink ${compact ? "truncate" : ""}`}>
              {notification.title}
            </span>
            {!notification.isRead && (
              <span className="rounded-full bg-primary px-2 py-0.5 text-[10px] font-bold text-white">
                New
              </span>
            )}
          </div>
          <p className={`mt-1 text-xs leading-relaxed text-muted ${compact ? "line-clamp-2" : ""}`}>
            {notification.message}
          </p>
          <p className="mt-1.5 text-[11px] font-semibold text-muted/80">
            {formatNotificationTime(notification.createdAt)}
          </p>
        </button>

        <div className="mt-2 flex flex-wrap items-center gap-2">
          {!notification.isRead && (
            <button
              type="button"
              onClick={() => markReadMutation.mutate(notification.id)}
              disabled={markReadMutation.isPending}
              className="text-[11px] font-bold text-primary hover:underline disabled:opacity-50"
            >
              Mark read
            </button>
          )}
          {href && (
            <Link
              href={href}
              onClick={() => {
                if (!notification.isRead) markReadMutation.mutate(notification.id);
              }}
              className="text-[11px] font-bold text-nav hover:text-primary"
            >
              View details
            </Link>
          )}
          <button
            type="button"
            onClick={() => deleteMutation.mutate(notification.id)}
            disabled={deleteMutation.isPending}
            className="text-[11px] font-bold text-status-warning-text hover:underline disabled:opacity-50"
          >
            {deleteMutation.isPending ? "Deleting..." : "Delete"}
          </button>
        </div>
      </div>
    </div>
  );
}
