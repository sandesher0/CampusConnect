// Ref: workflow.md §4 Architecture Patterns | Feature: Community Types
import type { components } from "./api.generated";
import type { PagedResult } from "./pagination";

export type CommunityType = components["schemas"]["CommunityType"];
export type CommunityStatusType = components["schemas"]["CommunityStatusType"];
export type MemberType = components["schemas"]["MemberType"];
export type CommunityMemberStatus = "None" | "PendingApproval" | "Active" | "Rejected";

export const MemberTypeLabels: Record<MemberType, string> = {
  None: "None",
  ClubOfficer: "Club Officer",
  Student: "Student",
  ClubMember: "Club Member",
  StudentAffairsStaff: "Student Affairs Staff",
};

export type Community = components["schemas"]["Community"] & { id: string };
export type CommunityUserResponse = components["schemas"]["CommunityUserResponse"];

export type CommunityMemberResponse = Omit<components["schemas"]["CommunityMemberResponse"], "memberType"> & {
  memberType: MemberType;
  status: CommunityMemberStatus;
};

export interface CommunityDetailResponse {
  communityId: string;
  communityName: string;
  maximumMembers: number;
  communityType: CommunityType;
  createdBy: string;
  currentUserIsMember: boolean;
  currentUserHasPendingJoinRequest: boolean;
  canCurrentUserJoinDirectly: boolean;
  requiresInviteToJoin: boolean;
  communityMembers: PagedResult<CommunityMemberResponse>;
}

export type CommunityPostAuthorResponse = components["schemas"]["CommunityPostAuthorResponse"];
export type CommunityPostResponse = components["schemas"]["CommunityPostResponse"];

export type CreateCommunityRequest = components["schemas"]["CreateCommunityRequest"];

export interface PrivateCommunityInviteResponse {
  communityId: string;
  inviteToken: string;
  invitePath: string;
  createdAt: string;
  expiresAt: string;
}
