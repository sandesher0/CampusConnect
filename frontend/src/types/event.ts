// Ref: workflow.md §4 Architecture Patterns | Feature: Event Types
import type { components } from "./api.generated";

export type EventVisibility = components["schemas"]["EventVisibility"];
export type EventCategory = components["schemas"]["EventCategory"];

export const EVENT_CATEGORY_VALUES = [
  "Academic",
  "Social",
  "Sports",
  "Cultural",
  "Career",
  "Volunteering",
  "Other",
] as const satisfies readonly EventCategory[];

export const EVENT_CATEGORIES = EVENT_CATEGORY_VALUES.map((value) => ({
  value,
  label: value,
}));

export type EventSummaryResponse = components["schemas"]["EventSummaryResponse"];
export type EventOrganizerUserResponse = components["schemas"]["EventOrganizerUserResponse"];
export type EventOrganizerCommunityResponse = components["schemas"]["EventOrganizerCommunityResponse"];
export type EventDetailResponse = components["schemas"]["EventDetailResponse"] & {
  currentUserIsCommunityMember: boolean;
  currentUserHasPendingCommunityJoinRequest: boolean;
  canCurrentUserJoinCommunityDirectly: boolean;
  communityJoinRequirementMessage?: string | null;
};
export type EventReservationSummaryResponse = components["schemas"]["EventReservationSummaryResponse"];
export type MyEventReservationResponse = components["schemas"]["MyEventReservationResponse"];
export type EventRequest = components["schemas"]["EventRequest"];

// Backward-compatibility alias
export type CreateEventRequest = EventRequest;

export type EventListParams = {
  page?: number;
  pageSize?: number;
  category?: EventCategory | "";
  fromDate?: string;
  toDate?: string;
};
