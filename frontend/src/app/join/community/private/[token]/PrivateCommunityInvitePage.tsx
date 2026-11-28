"use client";

import { Suspense, useState } from "react";
import { useMutation } from "@tanstack/react-query";
import { useParams } from "next/navigation";
import Link from "next/link";
import Button from "@/components/common/Button";
import Card from "@/components/common/Card";
import Toast from "@/components/common/Toast";
import { communityService } from "@/services/communityService";
import { useAuthStore } from "@/stores/authStore";
import { getApiErrorMessage } from "@/lib/apiError";

export default function PrivateCommunityInvitePage() {
  return (
    <Suspense fallback={null}>
      <PrivateCommunityInviteContent />
    </Suspense>
  );
}

function PrivateCommunityInviteContent() {
  const { token } = useParams<{ token: string }>();
  const { user } = useAuthStore();
  const [toast, setToast] = useState<{ message: string; type: "success" | "error" } | null>(null);
  const [joined, setJoined] = useState(false);

  const joinInviteMutation = useMutation({
    mutationFn: () => communityService.joinPrivateCommunityByInvite(token),
    onSuccess: () => {
      setJoined(true);
      setToast({ message: "Join request submitted. Waiting for admin approval.", type: "success" });
    },
    onError: (err) => {
      setToast({ message: getApiErrorMessage(err, "Failed to redeem invite link."), type: "error" });
    },
  });

  return (
    <div className="mx-auto max-w-3xl px-6 py-12 sm:px-8">
      {toast && (
        <Toast message={toast.message} type={toast.type} onDismiss={() => setToast(null)} />
      )}

      <Card className="p-8 sm:p-10" hoverEffect={false}>
        <p className="text-xs font-extrabold uppercase tracking-wider text-primary">Private Community</p>
        <h1 className="mt-2 text-3xl font-[800] text-ink">Redeem Invite Link</h1>
        <p className="mt-3 text-sm text-muted">
          Private communities can only be joined through an invite link. Redeeming this link creates a pending request that must be approved by the community admin.
        </p>

        {!user ? (
          <div className="mt-8 space-y-3">
            <Button href={`/login?redirect=/join/community/private/${token}`} variant="primary" className="w-full sm:w-auto">
              Sign in to Continue
            </Button>
            <p className="text-xs text-muted">
              You need an account before you can redeem a private community invite.
            </p>
          </div>
        ) : joined ? (
          <div className="mt-8 space-y-4">
            <div className="rounded-[18px] border border-border-card bg-status-good-bg p-4 text-sm font-semibold text-status-good-text">
              Your request has been submitted. You can join community events after an admin approves you.
            </div>
            <Button href="/community/mine" variant="primary">
              Go to My Communities
            </Button>
          </div>
        ) : (
          <div className="mt-8 space-y-4">
            <Button
              variant="primary"
              className="w-full sm:w-auto"
              onClick={() => joinInviteMutation.mutate()}
              loading={joinInviteMutation.isPending}
              disabled={joinInviteMutation.isPending}
            >
              {joinInviteMutation.isPending ? "Submitting Request..." : "Join Private Community"}
            </Button>
            <p className="text-xs text-muted">
              This invite link can only be used once. If it has already been used or expired, the request will be rejected.
            </p>
          </div>
        )}

        <div className="mt-8 text-sm">
          <Link href="/community" className="font-bold text-primary hover:underline">
            Back to communities
          </Link>
        </div>
      </Card>
    </div>
  );
}
