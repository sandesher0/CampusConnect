"use client";
// Ref: workflow.md §4 Architecture Patterns | Feature: Notification Preferences
import { useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { notificationService } from "@/services/notificationService";
import { queryKeys } from "@/services/queryKeys";
import { getApiErrorMessage } from "@/lib/apiError";
import Card from "@/components/common/Card";
import Skeleton from "@/components/common/Skeleton";
import ErrorState from "@/components/common/ErrorState";
import {
  NotificationTypeDescriptions,
  NotificationTypeLabels,
  type NotificationPreference,
  type NotificationType,
} from "@/types/notification";

interface NotificationPreferencesCardProps {
  onToast: (message: string, type: "success" | "error") => void;
}

const PREFERENCE_GROUPS: { title: string; types: NotificationType[] }[] = [
  {
    title: "Community",
    types: [
      "CommunityJoinRequested",
      "CommunityMemberJoined",
      "CommunityMemberApproved",
      "CommunityMemberLimitReached",
    ],
  },
  {
    title: "Events",
    types: [
      "NewCommunityEvent",
      "EventReservationReceived",
      "EventReservationCancelled",
      "EventCapacityReached",
      "EventStartingSoon",
    ],
  },
  {
    title: "Account",
    types: ["PasswordChanged"],
  },
];

const GRID_COLUMNS =
  "grid grid-cols-[minmax(0,1fr)_74px] gap-3 sm:grid-cols-[minmax(0,1fr)_110px] sm:gap-4";

export default function NotificationPreferencesCard({ onToast }: NotificationPreferencesCardProps) {
  const queryClient = useQueryClient();
  const [overrides, setOverrides] = useState<Record<string, boolean>>({});

  const preferencesQuery = useQuery({
    queryKey: queryKeys.notifications.preferences(),
    queryFn: notificationService.getPreferences,
  });

  const updateMutation = useMutation({
    mutationFn: ({
      preferences,
      overrides,
    }: {
      preferences: NotificationPreference[];
      overrides: Record<string, boolean>;
    }) =>
      notificationService.updatePreferences({
        preferences: preferences.map((preference) => ({
          type: preference.type,
          isEnabled: overrides[preference.type] ?? preference.isEnabled,
        })),
      }),
    onSuccess: async () => {
      setOverrides({});
      onToast("Notification preferences updated.", "success");
      await queryClient.invalidateQueries({ queryKey: queryKeys.notifications.preferences() });
    },
    onError: (error) => {
      onToast(getApiErrorMessage(error, "Failed to update notification preferences."), "error");
    },
  });

  const handleToggle = (type: NotificationType, enabled: boolean) => {
    const nextOverrides = { ...overrides, [type]: enabled };
    setOverrides(nextOverrides);
    if (preferencesQuery.data) {
      updateMutation.mutate({ preferences: preferencesQuery.data, overrides: nextOverrides });
    }
  };

  const isBusy = updateMutation.isPending;

  return (
    <Card className="p-6 sm:p-8 space-y-4" hoverEffect={false}>
      <div className="border-b border-border-divider pb-3">
        <h3 className="text-lg font-[800] text-ink">Notification Preferences</h3>
        <p className="mt-1 text-xs text-muted font-medium leading-relaxed">
          Choose which updates you want to receive. Security alerts are always on.
        </p>
      </div>

      {preferencesQuery.isPending && (
        <div className="space-y-3">
          <div className={`${GRID_COLUMNS} border-b border-border-divider pb-2`}>
            <Skeleton className="h-3 w-28" />
            <Skeleton className="mx-auto h-3 w-12" />
          </div>
          {[1, 2, 3, 4].map((i) => (
            <div key={i} className={GRID_COLUMNS}>
              <div className="space-y-2">
                <Skeleton className="h-3 w-40" />
                <Skeleton className="h-3 w-64 max-w-full" />
              </div>
              <Skeleton className="mx-auto h-6 w-11 rounded-full" />
            </div>
          ))}
        </div>
      )}

      {preferencesQuery.isError && (
        <ErrorState
          error={preferencesQuery.error}
          onRetry={() => void preferencesQuery.refetch()}
          fallbackMessage="Unable to load your notification preferences."
        />
      )}

      {preferencesQuery.isSuccess && (
        <div className="space-y-5">
          <div className={`${GRID_COLUMNS} border-b border-border-divider pb-2`}>
            <span className="text-[10px] font-extrabold uppercase tracking-wider text-muted">Notification</span>
            <span className="text-center text-[10px] font-extrabold uppercase tracking-wider text-muted">In-App</span>
          </div>

          {PREFERENCE_GROUPS.map((group, groupIndex) => {
            const groupPreferences = preferencesQuery.data.filter((preference) =>
              group.types.includes(preference.type)
            );

            if (groupPreferences.length === 0) return null;

            return (
              <section key={group.title} className={groupIndex === 0 ? "" : "pt-1"}>
                <h4 className="mb-2 text-sm font-extrabold uppercase tracking-wider text-ink">
                  {group.title}
                </h4>
                <div className="divide-y divide-border-divider">
                  {groupPreferences.map((preference) => {
                    const isEnabled = overrides[preference.type] ?? preference.isEnabled;
                    const canToggle = preference.canDisable && !isBusy;
                    const label = NotificationTypeLabels[preference.type];

                    return (
                      <div key={preference.type} className={`${GRID_COLUMNS} items-center py-3.5`}>
                        <div className="min-w-0">
                          <p className="text-sm font-bold text-ink">{label}</p>
                          <p className="mt-0.5 text-xs leading-relaxed text-muted">
                            {NotificationTypeDescriptions[preference.type]}
                          </p>
                          {preference.isDefault && (
                            <span className="mt-1 inline-block text-[10px] font-bold uppercase tracking-wide text-primary">
                              Default: on
                            </span>
                          )}
                        </div>

                        <div className="flex justify-center">
                          <PreferenceToggle
                            isEnabled={isEnabled}
                            canToggle={canToggle}
                            label={label}
                            onToggle={(enabled) => handleToggle(preference.type, enabled)}
                          />
                        </div>
                      </div>
                    );
                  })}
                </div>
              </section>
            );
          })}
        </div>
      )}
    </Card>
  );
}

function PreferenceToggle({
  isEnabled,
  canToggle,
  label,
  onToggle,
}: {
  isEnabled: boolean;
  canToggle: boolean;
  label: string;
  onToggle: (enabled: boolean) => void;
}) {
  return (
    <button
      type="button"
      role="switch"
      aria-checked={isEnabled}
      aria-label={`${isEnabled ? "Disable" : "Enable"} ${label} notifications`}
      disabled={!canToggle}
      onClick={() => onToggle(!isEnabled)}
      className={`relative h-6 w-11 shrink-0 rounded-full transition-colors focus-visible:outline-none disabled:cursor-not-allowed disabled:opacity-60 ${
        isEnabled ? "bg-primary" : "bg-border-btn"
      }`}
    >
      <span
        className={`absolute top-1 h-4 w-4 rounded-full bg-white shadow-sm transition-transform ${
          isEnabled ? "translate-x-6" : "translate-x-1"
        }`}
      />
    </button>
  );
}
