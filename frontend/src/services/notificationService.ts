// Ref: workflow.md §4 Architecture Patterns | Feature: API Layer
import apiClient from "@/config/apiClient";
import type { PagedResult } from "@/types/pagination";
import type {
  Notification,
  NotificationPreference,
  UnreadNotificationCount,
  UpdateNotificationPreferencesRequest,
} from "@/types/notification";

export const notificationService = {
  // GET api/notifications
  getNotifications: async (params?: {
    unreadOnly?: boolean;
    page?: number;
    pageSize?: number;
  }): Promise<PagedResult<Notification>> => {
    const res = await apiClient.get<PagedResult<Notification>>("/notifications", { params });
    return res.data;
  },

  // GET api/notifications/unread-count
  getUnreadCount: async (): Promise<UnreadNotificationCount> => {
    const res = await apiClient.get<UnreadNotificationCount>("/notifications/unread-count");
    return res.data;
  },

  // POST api/notifications/{id}/read
  markAsRead: async (id: string): Promise<void> => {
    await apiClient.post(`/notifications/${id}/read`);
  },

  // POST api/notifications/read-all
  markAllAsRead: async (): Promise<void> => {
    await apiClient.post("/notifications/read-all");
  },

  // DELETE api/notifications/{id}
  deleteNotification: async (id: string): Promise<void> => {
    await apiClient.delete(`/notifications/${id}`);
  },

  // GET api/notifications/preferences
  getPreferences: async (): Promise<NotificationPreference[]> => {
    const res = await apiClient.get<NotificationPreference[]>("/notifications/preferences");
    return res.data;
  },

  // PUT api/notifications/preferences
  updatePreferences: async (payload: UpdateNotificationPreferencesRequest): Promise<void> => {
    await apiClient.put("/notifications/preferences", payload);
  },
};
