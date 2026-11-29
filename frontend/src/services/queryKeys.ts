// Ref: workflow.md §6 State Management Strategy | Feature: Query Keys
import type { EventListParams } from "@/types/event";

export const queryKeys = {
  // Auth & Current User
  auth: {
    me: () => ["auth", "me"] as const,
    limits: () => ["user", "limits"] as const,
  },

  // Events
  events: {
    all: () => ["events"] as const,
    list: (params?: EventListParams) =>
      [...queryKeys.events.all(), "list", params ?? {}] as const,
    detail: (id: string) => [...queryKeys.events.all(), "detail", id] as const,
    reservations: (id: string, params?: { page?: number; pageSize?: number }) =>
      [...queryKeys.events.detail(id), "reservations", params ?? {}] as const,
    myReservations: (params?: { page?: number; pageSize?: number }) =>
      [...queryKeys.events.all(), "myReservations", params ?? {}] as const,
  },

  // Notifications
  notifications: {
    all: () => ["notifications"] as const,
    list: (params?: { unreadOnly?: boolean; page?: number; pageSize?: number }) =>
      [...queryKeys.notifications.all(), "list", params ?? {}] as const,
    unreadCount: () => [...queryKeys.notifications.all(), "unreadCount"] as const,
    preferences: () => [...queryKeys.notifications.all(), "preferences"] as const,
  },

  // Communities
  communities: {
    all: () => ["communities"] as const,
    list: (params?: { page?: number; pageSize?: number }) =>
      [...queryKeys.communities.all(), "list", params ?? {}] as const,
    detail: (id: string, params?: { page?: number; pageSize?: number }) =>
      [...queryKeys.communities.all(), "detail", id, params ?? {}] as const,
    mine: (params?: { page?: number; pageSize?: number }) =>
      [...queryKeys.communities.all(), "mine", params ?? {}] as const,
    events: (id: string, params?: { page?: number; pageSize?: number }) =>
      [...queryKeys.communities.all(), "events", id, params ?? {}] as const,
    postsAll: (id: string) => [...queryKeys.communities.all(), "posts", id] as const,
    posts: (id: string, params?: { page?: number; pageSize?: number }) =>
      [...queryKeys.communities.postsAll(id), params ?? {}] as const,
    search: (name: string, params?: { page?: number; pageSize?: number }) =>
      [...queryKeys.communities.all(), "search", name, params ?? {}] as const,
  },
};
