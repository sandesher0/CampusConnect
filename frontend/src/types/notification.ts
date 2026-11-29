// Ref: workflow.md §4 Architecture Patterns | Feature: Notification Types
import type { PagedResult } from "./pagination";

export type NotificationType =
  | "CommunityJoinRequested"
  | "CommunityMemberApproved"
  | "CommunityMemberJoined"
  | "CommunityMemberLimitReached"
  | "NewCommunityEvent"
  | "EventReservationReceived"
  | "EventReservationCancelled"
  | "EventCapacityReached"
  | "EventStartingSoon"
  | "PasswordChanged";

export interface Notification {
  id: string;
  type: NotificationType;
  actorUserId?: string | null;
  communityId?: string | null;
  eventId?: string | null;
  title: string;
  message: string;
  isRead: boolean;
  readAt?: string | null;
  createdAt: string;
}

export type NotificationPage = PagedResult<Notification>;

export interface UnreadNotificationCount {
  count: number;
}

export interface NotificationPreference {
  type: NotificationType;
  isEnabled: boolean;
  isDefault: boolean;
  canDisable: boolean;
}

export interface NotificationPreferenceUpdate {
  type: NotificationType;
  isEnabled: boolean;
}

export interface UpdateNotificationPreferencesRequest {
  preferences: NotificationPreferenceUpdate[];
}

export const NotificationTypeLabels: Record<NotificationType, string> = {
  CommunityJoinRequested: "Join requests",
  CommunityMemberApproved: "Join request approved",
  CommunityMemberJoined: "New members",
  CommunityMemberLimitReached: "Member limit reached",
  NewCommunityEvent: "New community events",
  EventReservationReceived: "New reservations",
  EventReservationCancelled: "Cancelled reservations",
  EventCapacityReached: "Event capacity",
  EventStartingSoon: "Event reminders",
  PasswordChanged: "Security alerts",
};

export const NotificationTypeDescriptions: Record<NotificationType, string> = {
  CommunityJoinRequested: "When someone asks to join a community you manage.",
  CommunityMemberApproved: "When your request to join a community is approved.",
  CommunityMemberJoined: "When a new member joins a community you manage.",
  CommunityMemberLimitReached: "When a community you manage reaches its member limit.",
  NewCommunityEvent: "When an event is created in a community you belong to.",
  EventReservationReceived: "When someone reserves a spot at an event you organize.",
  EventReservationCancelled: "When someone cancels their reservation for your event.",
  EventCapacityReached: "When an event you organize reaches full capacity.",
  EventStartingSoon: "A reminder before an event you reserved starts.",
  PasswordChanged: "When your password changes. This alert cannot be disabled.",
};
