// Ref: workflow.md §4 Architecture Patterns | Feature: Notification Helpers
import type { Notification } from "@/types/notification";

export function getNotificationHref(notification: Notification): string | null {
  if (notification.eventId) return `/events/${notification.eventId}`;
  if (notification.communityId) return `/community/${notification.communityId}`;
  return null;
}

export function formatNotificationTime(isoDate: string): string {
  const date = new Date(isoDate);
  if (isNaN(date.getTime())) return "";

  const diffMs = Date.now() - date.getTime();
  const minutes = Math.floor(diffMs / 60_000);

  if (minutes < 1) return "Just now";
  if (minutes < 60) return `${minutes}m ago`;

  const hours = Math.floor(minutes / 60);
  if (hours < 24) return `${hours}h ago`;

  const days = Math.floor(hours / 24);
  if (days < 7) return `${days}d ago`;

  return date.toLocaleDateString("en-US", {
    month: "short",
    day: "numeric",
    year: date.getFullYear() === new Date().getFullYear() ? undefined : "numeric",
  });
}
