// Ref: workflow.md §4 Architecture Patterns | Feature: Community Detail
"use client";

import { useParams, useRouter, useSearchParams } from "next/navigation";
import { Suspense, useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import Link from "next/link";
import { communityService } from "@/services/communityService";
import { eventService } from "@/services/eventService";
import { queryKeys } from "@/services/queryKeys";
import { useAuthStore } from "@/stores/authStore";
import { getApiErrorMessage } from "@/lib/apiError";
import Card from "@/components/common/Card";
import Button from "@/components/common/Button";
import Avatar from "@/components/common/Avatar";
import Skeleton from "@/components/common/Skeleton";
import ErrorState from "@/components/common/ErrorState";
import Pagination from "@/components/common/Pagination";
import Toast from "@/components/common/Toast";
import Textarea from "@/components/common/Textarea";
import { MemberTypeLabels, type CommunityMemberResponse, type PrivateCommunityInviteResponse } from "@/types/community";
import type { EventSummaryResponse } from "@/types/event";
import { PAGE_SIZE } from "@/types/pagination";

type CommunityTab = "announcements" | "events" | "members";

const TABS: { id: CommunityTab; label: string }[] = [
  { id: "announcements", label: "Announcements" },
  { id: "events", label: "Upcoming Events" },
  { id: "members", label: "Community Members" },
];

const isValidTab = (value: string | null): value is CommunityTab =>
  TABS.some((tab) => tab.id === value);

export default function CommunityDetailPage() {
  return (
    <Suspense
      fallback={
        <div className="mx-auto max-w-4xl px-6 py-12 sm:px-8 space-y-6">
          <Skeleton className="h-6 w-32" />
          <Skeleton className="h-44 w-full rounded-[24px]" />
          <Skeleton className="h-72 w-full rounded-[24px]" />
        </div>
      }
    >
      <CommunityDetailContent />
    </Suspense>
  );
}

function CommunityDetailContent() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const searchParams = useSearchParams();
  const fromMine = searchParams.get("from") === "mine";
  const tabParam = searchParams.get("tab");
  const activeTab: CommunityTab = isValidTab(tabParam) ? tabParam : "announcements";
  const { user } = useAuthStore();
  const queryClient = useQueryClient();

  const [membersPage, setMembersPage] = useState(1);
  const [eventsPage, setEventsPage] = useState(1);
  const [postsPage, setPostsPage] = useState(1);
  const [postContent, setPostContent] = useState("");
  const [toast, setToast] = useState<{ message: string; type: "success" | "error" } | null>(null);
  const [inviteResponse, setInviteResponse] = useState<PrivateCommunityInviteResponse | null>(null);

  const selectTab = (tab: CommunityTab) => {
    const params = new URLSearchParams(searchParams.toString());
    if (tab === "announcements") {
      params.delete("tab");
    } else {
      params.set("tab", tab);
    }
    const query = params.toString();
    router.replace(query ? `/community/${id}?${query}` : `/community/${id}`, { scroll: false });
  };

  const { data: community, status, isFetching, error, refetch } = useQuery({
    queryKey: queryKeys.communities.detail(id, { page: membersPage, pageSize: PAGE_SIZE }),
    queryFn: () => communityService.getCommunityById(id, { page: membersPage, pageSize: PAGE_SIZE }),
    enabled: !!id,
  });

  const canViewCommunityEvents = Boolean(
    community && (community.communityType === "Public" || community.currentUserIsMember)
  );

  const {
    data: communityEvents,
    status: eventsStatus,
    isFetching: isFetchingEvents,
  } = useQuery({
    queryKey: queryKeys.communities.events(id, { page: eventsPage, pageSize: PAGE_SIZE }),
    queryFn: () => eventService.getCommunityEvents(id, { page: eventsPage, pageSize: PAGE_SIZE }),
    enabled: Boolean(id) && canViewCommunityEvents,
  });

  const canViewCommunityPosts = Boolean(community?.currentUserIsMember);

  const {
    data: communityPosts,
    status: postsStatus,
    isFetching: isFetchingPosts,
    refetch: refetchPosts,
  } = useQuery({
    queryKey: queryKeys.communities.posts(id, { page: postsPage, pageSize: PAGE_SIZE }),
    queryFn: () => communityService.getCommunityPosts(id, { page: postsPage, pageSize: PAGE_SIZE }),
    enabled: Boolean(id) && canViewCommunityPosts,
  });

  const createPostMutation = useMutation({
    mutationFn: (content: string) => communityService.createCommunityPost(id, content),
    onSuccess: async () => {
      setPostContent("");
      setPostsPage(1);
      setToast({ message: "Announcement posted.", type: "success" });
      await queryClient.invalidateQueries({ queryKey: queryKeys.communities.postsAll(id) });
    },
    onError: (err) => {
      setToast({ message: getApiErrorMessage(err, "Failed to post announcement."), type: "error" });
    },
  });

  const joinMutation = useMutation({
    mutationFn: () => communityService.joinCommunity(id),
    onSuccess: async () => {
      setToast({ message: "You have joined this community!", type: "success" });
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: queryKeys.communities.all() }),
        queryClient.invalidateQueries({ queryKey: queryKeys.communities.mine() }),
        queryClient.invalidateQueries({ queryKey: queryKeys.communities.detail(id) }),
      ]);
    },
    onError: (err) => {
      setToast({ message: getApiErrorMessage(err, "Failed to join community."), type: "error" });
    },
  });

  const createInviteMutation = useMutation({
    mutationFn: () => communityService.createPrivateInvite(id),
    onSuccess: (data) => {
      setInviteResponse(data);
      setToast({ message: "Invite link created for this private community.", type: "success" });
    },
    onError: (err) => {
      setToast({ message: getApiErrorMessage(err, "Failed to create invite link."), type: "error" });
    },
  });

  const approveMemberMutation = useMutation({
    mutationFn: (memberId: string) => communityService.approvePrivateMember(id, memberId),
    onSuccess: async () => {
      setToast({ message: "Member approved successfully.", type: "success" });
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: queryKeys.communities.detail(id) }),
        queryClient.invalidateQueries({ queryKey: queryKeys.communities.mine() }),
      ]);
    },
    onError: (err) => {
      setToast({ message: getApiErrorMessage(err, "Failed to approve member."), type: "error" });
    },
  });

  if (status === "pending") {
    return (
      <div className="mx-auto max-w-4xl px-6 py-12 sm:px-8 space-y-6">
        <Skeleton className="h-6 w-32" />
        <Skeleton className="h-44 w-full rounded-[24px]" />
        <Skeleton className="h-72 w-full rounded-[24px]" />
      </div>
    );
  }

  if (status === "error" || !community) {
    return (
      <div className="mx-auto max-w-4xl px-6 py-16 sm:px-8">
        <ErrorState
          error={error}
          onRetry={() => void refetch()}
          fallbackMessage="The requested community could not be found."
        />
      </div>
    );
  }

  const members = community.communityMembers?.items ?? [];
  const totalPages = community.communityMembers?.totalPages ?? 1;
  const activeMembers = members.filter((member) => member.status === "Active");
  const pendingMembers = members.filter((member) => member.status === "PendingApproval");
  const isMember = community.currentUserIsMember;
  const isPendingMember = community.currentUserHasPendingJoinRequest;
  const currentUserId = user?.userId ?? user?.id ?? null;
  const isAdmin = Boolean(
    currentUserId &&
      (community.createdBy === currentUserId ||
        members.some(
          (member) =>
            member.userId === currentUserId &&
            member.status === "Active" &&
            member.memberType === "ClubOfficer"
        ))
  );
  const inviteUrl =
    inviteResponse && typeof window !== "undefined"
      ? `${window.location.origin}${inviteResponse.invitePath}`
      : inviteResponse?.invitePath;

  const handleCopyInvite = async () => {
    if (!inviteUrl) return;
    try {
      await navigator.clipboard.writeText(inviteUrl);
      setToast({ message: "Invite link copied to clipboard.", type: "success" });
    } catch {
      setToast({ message: "Could not copy the invite link. You can copy it manually.", type: "error" });
    }
  };

  return (
    <div className="mx-auto max-w-4xl px-6 py-12 sm:px-8 space-y-8">
      {toast && (
        <Toast
          message={toast.message}
          type={toast.type}
          onDismiss={() => setToast(null)}
        />
      )}

      {/* Breadcrumb */}
      <div className="flex items-center gap-2 text-sm font-semibold text-muted">
        <Link
          href={fromMine ? "/community/mine" : "/community"}
          className="hover:text-primary transition-colors"
        >
          {fromMine ? "My Communities" : "Communities"}
        </Link>
        <span>/</span>
        <span className="text-ink truncate max-w-sm">{community.communityName}</span>
      </div>

      {/* Header Info Card */}
      <Card className="p-6 sm:p-10" hoverEffect={false}>
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-6">
          <div>
            <div className="flex items-center gap-3">
              <h1 className="text-2xl sm:text-3xl font-[800] text-ink">
                {community.communityName}
              </h1>
              <span className="text-xs px-3 py-1 rounded-full bg-primary-tint text-primary-on-tint font-bold">
                {community.communityType}
              </span>
            </div>
            <p className="mt-2 text-xs font-semibold text-muted">
              Official student organization on CampusConnect
            </p>
            <p className="mt-3 text-sm font-semibold text-muted">
              Members: <span className="text-ink">{community.communityMembers?.totalCount ?? 0}</span>
              {" / "}
              <span className="text-ink">{community.maximumMembers}</span>
            </p>
            {community.requiresInviteToJoin && !isMember && !isPendingMember && (
              <p className="mt-3 text-sm font-medium text-muted">
                Private community. New members can only join with an invite link and must be approved by an admin.
              </p>
            )}
            {isPendingMember && (
              <p className="mt-3 text-sm font-medium text-primary-on-tint">
                Your join request is pending admin approval.
              </p>
            )}
          </div>

          <div className="space-y-3">
            {user && community.canCurrentUserJoinDirectly && !isMember && !isPendingMember && (
              <Button
                variant="primary"
                onClick={() => joinMutation.mutate()}
                loading={joinMutation.isPending}
                disabled={joinMutation.isPending}
                aria-busy={joinMutation.isPending}
              >
                {joinMutation.isPending ? "Joining..." : "Join Community"}
              </Button>
            )}

            {isMember && (
              <div className="flex items-center gap-2 px-4 py-2 rounded-full bg-status-good-bg border border-border-card text-status-good-text text-xs font-bold">
                <svg className="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="3" strokeLinecap="round" strokeLinejoin="round">
                  <polyline points="20 6 9 17 4 12" />
                </svg>
                <span>You are a member</span>
              </div>
            )}

            {isPendingMember && (
              <div className="flex items-center gap-2 px-4 py-2 rounded-full bg-primary-tint border border-border-card text-primary-on-tint text-xs font-bold">
                <span>Pending admin approval</span>
              </div>
            )}

            {isAdmin && community.communityType === "Private" && (
              <Button
                variant="outline"
                onClick={() => createInviteMutation.mutate()}
                loading={createInviteMutation.isPending}
                disabled={createInviteMutation.isPending}
              >
                {createInviteMutation.isPending ? "Creating Invite..." : "Create Invite Link"}
              </Button>
            )}
          </div>
        </div>
      </Card>

      <div
        role="tablist"
        aria-label="Community sections"
        className="flex w-full gap-1 overflow-x-auto rounded-full border border-border-card bg-surface p-1 sm:w-fit"
      >
        {TABS.map((tab) => {
          const isActive = activeTab === tab.id;
          return (
            <button
              key={tab.id}
              type="button"
              role="tab"
              aria-selected={isActive}
              onClick={() => selectTab(tab.id)}
              className={`shrink-0 whitespace-nowrap rounded-full px-4 py-2 text-sm font-bold transition-colors sm:px-5 ${
                isActive
                  ? "bg-primary text-white shadow-sm"
                  : "text-muted hover:bg-primary-soft-tint hover:text-ink"
              }`}
            >
              {tab.label}
            </button>
          );
        })}
      </div>

      {activeTab === "announcements" && (
        <Card className="p-6 sm:p-8" hoverEffect={false}>
          <div className="mb-6 flex flex-wrap items-center justify-between gap-3">
            <div>
              <h2 className="text-xl font-[800] text-ink">Announcements</h2>
              <p className="mt-1 text-sm text-muted">Updates from this community&apos;s officers.</p>
            </div>
            <span className="rounded-full bg-page px-3 py-1 text-xs font-bold text-muted">
              {communityPosts?.totalCount ?? 0} posts
            </span>
          </div>

          {!isMember ? (
            <p className="py-4 text-sm text-muted">
              Join this community to read and post announcements.
            </p>
          ) : (
            <>
              {isAdmin && (
                <form
              className="mb-6 space-y-3"
              onSubmit={(event) => {
                event.preventDefault();
                const content = postContent.trim();
                if (!content) return;
                createPostMutation.mutate(content);
              }}
            >
              <Textarea
                value={postContent}
                onChange={(event) => setPostContent(event.target.value)}
                placeholder="Share an update with community members..."
                maxLength={2000}
                rows={3}
                aria-label="Announcement content"
              />
              <div className="flex items-center justify-between gap-4">
                <span className="text-xs font-medium text-muted">{postContent.length}/2000</span>
                <Button
                  type="submit"
                  variant="primary"
                  size="sm"
                  loading={createPostMutation.isPending}
                  disabled={!postContent.trim() || createPostMutation.isPending}
                >
                  Post Announcement
                </Button>
              </div>
            </form>
          )}

          {postsStatus === "pending" ? (
            <div className="space-y-3">
              {[1, 2].map((item) => (
                <Skeleton key={item} className="h-24 w-full rounded-[16px]" />
              ))}
            </div>
          ) : postsStatus === "error" ? (
            <div className="py-4 text-sm text-muted">
              Unable to load announcements.{" "}
              <Button variant="ghost" size="sm" onClick={() => void refetchPosts()}>
                Try again
              </Button>
            </div>
          ) : (communityPosts?.items.length ?? 0) === 0 ? (
            <p className="py-4 text-sm text-muted">No announcements have been posted yet.</p>
          ) : (
            <div className="space-y-4">
              {communityPosts!.items.map((post) => (
                <Card key={post.id} className="bg-page p-4" hoverEffect={false}>
                  <div className="flex items-start gap-3">
                    <Avatar name={`${post.author.firstName} ${post.author.lastName}`} size="sm" />
                    <div className="min-w-0 flex-1">
                      <div className="flex flex-wrap items-center gap-x-2 gap-y-1">
                        <p className="text-sm font-bold text-ink">
                          {post.author.firstName} {post.author.lastName}
                        </p>
                        <span className="text-xs font-medium text-muted">
                          {new Date(post.createdAt).toLocaleString()}
                        </span>
                      </div>
                      <p className="mt-2 whitespace-pre-wrap break-words text-sm leading-relaxed text-ink">
                        {post.content}
                      </p>
                    </div>
                  </div>
                </Card>
              ))}
            </div>
          )}

              {communityPosts && (
                <Pagination
                  page={postsPage}
                  totalPages={communityPosts.totalPages}
                  onPageChange={setPostsPage}
                  isLoading={isFetchingPosts}
                />
              )}
            </>
          )}
        </Card>
      )}

      {activeTab === "events" && (
        <Card className="p-6 sm:p-8" hoverEffect={false}>
          <div className="flex flex-wrap items-center justify-between gap-3 mb-6">
            <div>
              <h2 className="text-xl font-[800] text-ink">Upcoming Events</h2>
              <p className="mt-1 text-sm text-muted">
                Events hosted by this community.
              </p>
            </div>
            {isAdmin && (
              <Button
                href={`/events/create?communityId=${community.communityId}`}
                variant="outline"
                size="sm"
              >
                Create Event
              </Button>
            )}
          </div>

          {!canViewCommunityEvents ? (
            <p className="py-4 text-sm text-muted">
              Join this community to view its upcoming events.
            </p>
          ) : (
            <>
              {eventsStatus === "pending" ? (
            <div className="space-y-3">
              {[1, 2, 3].map((i) => (
                <Skeleton key={i} className="h-16 w-full rounded-[16px]" />
              ))}
            </div>
          ) : eventsStatus === "error" ? (
            <p className="py-4 text-sm text-muted">
              Unable to load this community&apos;s events right now.
            </p>
          ) : (communityEvents?.items.length ?? 0) === 0 ? (
            <p className="py-4 text-sm text-muted">
              No upcoming events for this community yet.
            </p>
          ) : (
            <div className="divide-y divide-border-divider">
              {communityEvents!.items.map((event) => (
                <CommunityEventRow key={event.id} event={event} />
              ))}
            </div>
          )}

              {communityEvents && (
                <Pagination
                  page={eventsPage}
                  totalPages={communityEvents.totalPages}
                  onPageChange={setEventsPage}
                  isLoading={isFetchingEvents}
                />
              )}
            </>
          )}
        </Card>
      )}

      {activeTab === "members" && (
        <>
          {isAdmin && community.communityType === "Private" && inviteResponse && (
            <Card className="p-6 sm:p-8" hoverEffect={false}>
          <div className="flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
            <div>
              <h2 className="text-xl font-[800] text-ink">Latest Invite Link</h2>
              <p className="mt-1 text-sm text-muted">
                Single-use invite. Expires on {new Date(inviteResponse.expiresAt).toLocaleString()}.
              </p>
              <p className="mt-3 rounded-[16px] border border-border-card bg-page px-4 py-3 text-sm font-medium text-ink break-all">
                {inviteUrl}
              </p>
            </div>
            <Button variant="primary" onClick={() => void handleCopyInvite()}>
              Copy Invite Link
            </Button>
          </div>
        </Card>
      )}

      {isAdmin && community.communityType === "Private" && (
        <Card className="p-6 sm:p-8" hoverEffect={false}>
          <h2 className="text-xl font-[800] text-ink">Pending Join Requests</h2>
          <p className="mt-1 text-sm text-muted">
            Approve members after they redeem an invite link.
          </p>

          {pendingMembers.length === 0 ? (
            <p className="pt-6 text-sm text-muted">No pending requests on this page.</p>
          ) : (
            <div className="mt-6 divide-y divide-border-divider">
              {pendingMembers.map((member) => (
                <PendingMemberRow
                  key={member.memberId}
                  member={member}
                  isApproving={approveMemberMutation.isPending}
                  onApprove={() => approveMemberMutation.mutate(member.memberId)}
                />
              ))}
            </div>
          )}
        </Card>
      )}

      {/* Members List Card */}
      <Card className="p-6 sm:p-10" hoverEffect={false}>
        <h2 className="text-xl font-[800] text-ink mb-6">
          Community Members ({community.communityMembers?.totalCount ?? 0})
        </h2>

        {activeMembers.length === 0 ? (
          <p className="text-sm text-muted py-4">No members listed yet.</p>
        ) : (
          <div className="divide-y divide-border-divider">
            {activeMembers.map((member) => (
              <div key={member.memberId} className="py-4 flex items-center justify-between">
                <div className="flex items-center gap-3.5">
                  <Avatar name={member.user.firstName || member.user.email} size="md" />
                  <div>
                    <p className="text-sm font-bold text-ink">
                      {member.user.firstName} {member.user.lastName}
                    </p>
                    <p className="text-xs text-muted font-medium">{member.user.email}</p>
                  </div>
                </div>

                <span className="text-xs font-bold px-3 py-1 rounded-full bg-page border border-border-card text-muted">
                  {MemberTypeLabels[member.memberType] ?? "Member"}
                </span>
              </div>
            ))}
          </div>
        )}

          <Pagination
            page={membersPage}
            totalPages={totalPages}
            onPageChange={setMembersPage}
            isLoading={isFetching}
          />
        </Card>
        </>
      )}
    </div>
  );
}

function PendingMemberRow({
  member,
  isApproving,
  onApprove,
}: {
  member: CommunityMemberResponse;
  isApproving: boolean;
  onApprove: () => void;
}) {
  return (
    <div className="py-4 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
      <div className="flex items-center gap-3.5">
        <Avatar name={member.user.firstName || member.user.email} size="md" />
        <div>
          <p className="text-sm font-bold text-ink">
            {member.user.firstName} {member.user.lastName}
          </p>
          <p className="text-xs text-muted font-medium">{member.user.email}</p>
        </div>
      </div>

      <div className="flex items-center gap-3">
        <span className="text-xs font-bold px-3 py-1 rounded-full bg-primary-tint text-primary-on-tint">
          Pending Approval
        </span>
        <Button variant="primary" size="sm" onClick={onApprove} disabled={isApproving} loading={isApproving}>
          Approve
        </Button>
      </div>
    </div>
  );
}

function CommunityEventRow({ event }: { event: EventSummaryResponse }) {
  const eventDate = new Date(event.eventDate);
  const dateLabel = eventDate.toLocaleDateString("en-US", {
    weekday: "short",
    month: "short",
    day: "numeric",
  });
  const timeLabel = eventDate.toLocaleTimeString("en-US", {
    hour: "numeric",
    minute: "2-digit",
  });

  return (
    <Link
      href={`/events/${event.id}`}
      className="group flex flex-col gap-2 py-4 sm:flex-row sm:items-center sm:justify-between"
    >
      <div className="min-w-0">
        <p className="truncate text-sm font-bold text-ink transition-colors group-hover:text-primary">
          {event.title}
        </p>
        <p className="mt-1 text-xs font-medium text-muted">{event.location}</p>
      </div>
      <div className="flex flex-wrap items-center gap-3 text-xs font-semibold text-muted">
        <span className="rounded-full bg-primary-tint px-3 py-1 text-primary-on-tint">
          {event.category}
        </span>
        <span>
          {dateLabel} · {timeLabel}
        </span>
      </div>
    </Link>
  );
}
