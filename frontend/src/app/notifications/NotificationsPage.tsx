"use client";
// Ref: workflow.md §4 Architecture Patterns | Feature: Notifications Page
import { Suspense, useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { notificationService } from "@/services/notificationService";
import { queryKeys } from "@/services/queryKeys";
import { usePaginatedQuery } from "@/hooks/usePaginatedQuery";
import { useAuthStore } from "@/stores/authStore";
import { getApiErrorMessage } from "@/lib/apiError";
import PageHeader from "@/components/common/PageHeader";
import Card from "@/components/common/Card";
import Skeleton from "@/components/common/Skeleton";
import EmptyState from "@/components/common/EmptyState";
import ErrorState from "@/components/common/ErrorState";
import Pagination from "@/components/common/Pagination";
import Button from "@/components/common/Button";
import Toast from "@/components/common/Toast";
import NotificationItem from "@/components/notifications/NotificationItem";
import { PAGE_SIZE } from "@/types/pagination";

export default function NotificationsPage() {
  return (
    <Suspense
      fallback={
        <div className="mx-auto max-w-3xl px-6 py-12 sm:px-8 space-y-6">
          <Skeleton className="h-10 w-56" />
          <Skeleton className="h-16 w-full" />
          {[1, 2, 3].map((i) => (
            <Skeleton key={i} className="h-24 w-full" />
          ))}
        </div>
      }
    >
      <NotificationsContent />
    </Suspense>
  );
}

function NotificationsContent() {
  const { user } = useAuthStore();
  const queryClient = useQueryClient();
  const [unreadOnly, setUnreadOnly] = useState(false);
  const [toast, setToast] = useState<{ message: string; type: "success" | "error" } | null>(null);

  const enabled = Boolean(user);

  const unreadCountQuery = useQuery({
    queryKey: queryKeys.notifications.unreadCount(),
    queryFn: notificationService.getUnreadCount,
    enabled,
  });

  const {
    items: notifications,
    totalPages,
    page,
    setPage,
    status,
    isFetching,
    error,
    refetch,
  } = usePaginatedQuery({
    queryKeyPrefix: queryKeys.notifications.list({ unreadOnly }),
    queryFn: ({ page, pageSize }) =>
      notificationService.getNotifications({ unreadOnly, page, pageSize }),
    defaultPageSize: PAGE_SIZE,
    enabled,
  });

  const invalidateNotifications = async () => {
    await queryClient.invalidateQueries({ queryKey: queryKeys.notifications.all() });
  };

  const markAllMutation = useMutation({
    mutationFn: notificationService.markAllAsRead,
    onSuccess: async () => {
      setToast({ message: "All notifications marked as read.", type: "success" });
      await invalidateNotifications();
    },
    onError: (err) =>
      setToast({ message: getApiErrorMessage(err, "Failed to mark notifications as read."), type: "error" }),
  });

  if (!user) {
    return (
      <div className="mx-auto max-w-[1200px] px-6 py-16 sm:px-8">
        <EmptyState
          title="Sign in to view your notifications"
          description="Keep track of join requests, event reservations, and community updates in one place."
          action={
            <Button href="/login?redirect=/notifications" variant="primary">
              Log in to your account
            </Button>
          }
        />
      </div>
    );
  }

  const unreadCount = unreadCountQuery.data?.count ?? 0;

  return (
    <div className="mx-auto max-w-3xl px-6 py-12 sm:px-8">
      {toast && <Toast message={toast.message} type={toast.type} onDismiss={() => setToast(null)} />}

      <PageHeader
        eyebrow="Inbox"
        title="Notifications"
        description="Updates from your communities, events, and account activity."
        action={
          <div className="flex flex-wrap items-center gap-2">
            <Button
              variant="outline"
              onClick={() => markAllMutation.mutate()}
              disabled={unreadCount === 0 || markAllMutation.isPending}
              loading={markAllMutation.isPending}
            >
              {markAllMutation.isPending ? "Marking..." : "Mark all as read"}
            </Button>
            <Button
              variant="outline"
              href="/profile?tab=notifications"
              leftIcon={
                <svg className="h-4 w-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                  <circle cx="12" cy="12" r="3" />
                  <path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 1 1-4 0v-.09a1.65 1.65 0 0 0-1.08-1.51 1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 1 1 0-4h.09a1.65 1.65 0 0 0 1.51-1.08 1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 1 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 1 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1Z" />
                </svg>
              }
            >
              Settings
            </Button>
          </div>
        }
      />

      <Card className="p-4 sm:p-5" hoverEffect={false}>
        <div className="mb-4 flex flex-wrap items-center justify-between gap-3 border-b border-border-divider pb-3">
          <div className="flex items-center gap-2">
            <button
              type="button"
              onClick={() => {
                setUnreadOnly(false);
                setPage(1);
              }}
              className={`rounded-full px-4 py-1.5 text-xs font-bold transition-colors ${
                !unreadOnly
                  ? "bg-primary-tint text-primary-on-tint"
                  : "text-nav hover:bg-primary-soft-tint"
              }`}
            >
              All
            </button>
            <button
              type="button"
              onClick={() => {
                setUnreadOnly(true);
                setPage(1);
              }}
              className={`rounded-full px-4 py-1.5 text-xs font-bold transition-colors ${
                unreadOnly
                  ? "bg-primary-tint text-primary-on-tint"
                  : "text-nav hover:bg-primary-soft-tint"
              }`}
            >
              Unread {unreadCount > 0 ? `(${unreadCount > 9 ? "9+" : unreadCount})` : ""}
            </button>
          </div>
          <p className="text-xs font-semibold text-muted">
            Notifications are kept for 30 days.
          </p>
        </div>

        {status === "pending" && (
          <div className="space-y-3">
            {[1, 2, 3, 4].map((i) => (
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

        {status === "error" && (
          <ErrorState
            error={error}
            onRetry={() => void refetch()}
            fallbackMessage="Unable to load your notifications. Please try again."
          />
        )}

        {status === "success" && notifications.length === 0 && (
          <EmptyState
            title={unreadOnly ? "No unread notifications" : "No notifications yet"}
            description={
              unreadOnly
                ? "You've read everything. New updates will show up here."
                : "Community and event updates will appear here as soon as there's something new."
            }
          />
        )}

        {status === "success" && notifications.length > 0 && (
          <div className="space-y-2">
            {notifications.map((notification) => (
              <NotificationItem
                key={notification.id}
                notification={notification}
                onAction={(message, type) => setToast({ message, type })}
              />
            ))}
            <Pagination page={page} totalPages={totalPages} onPageChange={setPage} isLoading={isFetching} />
          </div>
        )}
      </Card>
    </div>
  );
}
