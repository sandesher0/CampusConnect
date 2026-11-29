"use client";

import { Suspense, useEffect, useState } from "react";
import { useForm, useWatch } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter, useSearchParams } from "next/navigation";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import Card from "@/components/common/Card";
import Button from "@/components/common/Button";
import Field from "@/components/common/Field";
import Input from "@/components/common/Input";
import Textarea from "@/components/common/Textarea";
import Skeleton from "@/components/common/Skeleton";
import EmptyState from "@/components/common/EmptyState";
import Toast from "@/components/common/Toast";
import { onboardingSchema, type OnboardingValues } from "@/validations/profile";
import { needsOnboarding } from "@/lib/onboarding";
import { getApiErrorMessage } from "@/lib/apiError";
import { queryKeys } from "@/services/queryKeys";
import { userService } from "@/services/userService";
import { useAuthStore } from "@/stores/authStore";

const INTEREST_SUGGESTIONS = [
  "Sports",
  "Music",
  "Dance",
  "Debate",
  "Volunteering",
  "Research",
  "Gaming",
  "Photography",
  "Business",
  "Technology",
  "Arts",
  "Culture",
];

export default function OnboardingPage() {
  return (
    <Suspense
      fallback={
        <div className="mx-auto max-w-3xl px-6 py-12 sm:px-8 space-y-6">
          <Skeleton className="h-10 w-64" />
          <Skeleton className="h-8 w-full rounded-full" />
          <Skeleton className="h-96 w-full rounded-[24px]" />
        </div>
      }
    >
      <OnboardingContent />
    </Suspense>
  );
}

function OnboardingContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const queryClient = useQueryClient();
  const { user, setUser } = useAuthStore();
  const [step, setStep] = useState(0);
  const [customInterest, setCustomInterest] = useState("");
  const [toast, setToast] = useState<{ message: string; type: "success" | "error" } | null>(null);

  const redirectParam = searchParams.get("redirect") || "/";
  const safeRedirect =
    redirectParam.startsWith("/") && !redirectParam.startsWith("//")
      ? redirectParam
      : "/";

  const {
    register,
    handleSubmit,
    control,
    setValue,
    reset,
    trigger,
    formState: { errors, isSubmitting },
  } = useForm<OnboardingValues>({
    resolver: zodResolver(onboardingSchema),
    defaultValues: {
      firstName: user?.user.firstName ?? "",
      lastName: user?.user.lastName ?? "",
      major: user?.user.major ?? "",
      bio: user?.user.bio ?? "",
      interests: user?.user.interests ?? [],
    },
  });

  useEffect(() => {
    if (!user) return;
    reset({
      firstName: user.user.firstName,
      lastName: user.user.lastName,
      major: user.user.major ?? "",
      bio: user.user.bio ?? "",
      interests: user.user.interests ?? [],
    });
  }, [user, reset]);

  useEffect(() => {
    if (user?.user.onboardingCompletedAt === undefined) {
      void userService.getCurrentUser().then(setUser).catch(() => undefined);
    }
  }, [user?.user.onboardingCompletedAt, setUser]);

  useEffect(() => {
    if (user && !needsOnboarding(user)) {
      router.replace(safeRedirect);
    }
  }, [user, router, safeRedirect]);

  const completeMutation = useMutation({
    mutationFn: (values: OnboardingValues) =>
      userService.updateProfile({
        firstName: values.firstName.trim(),
        lastName: values.lastName.trim(),
        major: values.major.trim(),
        bio: values.bio.trim(),
        interests: values.interests,
        completeOnboarding: true,
      }),
    onSuccess: async () => {
      const updated = await userService.getCurrentUser();
      setUser(updated);
      await queryClient.invalidateQueries({ queryKey: queryKeys.auth.me() });
      setToast({ message: "Your profile setup is complete.", type: "success" });
      router.push(safeRedirect);
    },
    onError: (error) => {
      setToast({
        message: getApiErrorMessage(error, "Unable to save your profile. Please try again."),
        type: "error",
      });
    },
  });

  const selectedInterests = useWatch({ control, name: "interests" }) ?? [];
  const isBusy = isSubmitting || completeMutation.isPending;

  const toggleInterest = (interest: string) => {
    const next = selectedInterests.includes(interest)
      ? selectedInterests.filter((item) => item !== interest)
      : [...selectedInterests, interest];
    setValue("interests", next, { shouldValidate: true });
  };

  const addCustomInterest = () => {
    const value = customInterest.trim();
    if (!value || selectedInterests.includes(value) || selectedInterests.length >= 10) return;
    setValue("interests", [...selectedInterests, value], { shouldValidate: true });
    setCustomInterest("");
  };

  const handleContinue = async () => {
    const valid = await trigger(["firstName", "lastName", "major", "bio"]);
    if (valid) setStep(1);
  };

  const onSubmit = (values: OnboardingValues) => {
    completeMutation.mutate(values);
  };

  if (!user) {
    return (
      <div className="mx-auto max-w-3xl px-6 py-16 sm:px-8">
        <EmptyState
          title="Sign in to finish setup"
          description="Log in to complete your CampusConnect profile before continuing."
          action={
            <Button href={`/login?redirect=${encodeURIComponent(safeRedirect)}`} variant="primary">
              Go to login
            </Button>
          }
        />
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-3xl px-6 py-12 sm:px-8 space-y-6">
      {toast && (
        <Toast message={toast.message} type={toast.type} onDismiss={() => setToast(null)} />
      )}

      <div>
        <p className="text-xs font-extrabold uppercase tracking-[0.08em] text-primary mb-1">
          Welcome to CampusConnect
        </p>
        <h1 className="text-3xl sm:text-4xl font-[800] tracking-[-0.035em] text-ink">
          Complete your profile
        </h1>
        <p className="mt-2 text-base text-muted max-w-2xl leading-relaxed">
          Help classmates and clubs find you by adding a few details about your academic life and interests.
        </p>
      </div>

      <div className="flex items-center gap-3">
        <div className={`h-2 flex-1 rounded-full ${step === 0 ? "bg-primary" : "bg-status-good-bg"}`} />
        <div className={`h-2 flex-1 rounded-full ${step === 1 ? "bg-primary" : "bg-primary-soft-tint"}`} />
        <span className="text-xs font-bold uppercase tracking-wider text-muted">
          Step {step + 1} of 2
        </span>
      </div>

      <Card className="p-6 sm:p-8" hoverEffect={false}>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
          {step === 0 ? (
            <>
              <div className="grid grid-cols-1 gap-5 sm:grid-cols-2">
                <Field id="firstName" label="First name" required error={errors.firstName?.message}>
                  <Input
                    id="firstName"
                    placeholder="Alex"
                    hasError={Boolean(errors.firstName)}
                    {...register("firstName")}
                  />
                </Field>

                <Field id="lastName" label="Last name" required error={errors.lastName?.message}>
                  <Input
                    id="lastName"
                    placeholder="Rivera"
                    hasError={Boolean(errors.lastName)}
                    {...register("lastName")}
                  />
                </Field>
              </div>

              <Field
                id="major"
                label="Major"
                required
                hint="What are you studying?"
                error={errors.major?.message}
              >
                <Input
                  id="major"
                  placeholder="Computer Science"
                  hasError={Boolean(errors.major)}
                  {...register("major")}
                />
              </Field>

              <Field
                id="bio"
                label="Bio"
                required
                hint="A short introduction for other students."
                error={errors.bio?.message}
              >
                <Textarea
                  id="bio"
                  rows={4}
                  maxLength={1000}
                  placeholder="I'm interested in campus events, robotics, and meeting new people."
                  hasError={Boolean(errors.bio)}
                  {...register("bio")}
                />
              </Field>

              <div className="flex justify-end">
                <Button type="button" variant="primary" onClick={() => void handleContinue()}>
                  Continue
                </Button>
              </div>
            </>
          ) : (
            <>
              <div>
                <h2 className="text-lg font-[800] text-ink">Pick your interests</h2>
                <p className="mt-1 text-sm text-muted">
                  Choose at least one. You can update these later in your profile.
                </p>
              </div>

              <div className="flex flex-wrap gap-2">
                {INTEREST_SUGGESTIONS.map((interest) => {
                  const isSelected = selectedInterests.includes(interest);
                  return (
                    <button
                      key={interest}
                      type="button"
                      aria-pressed={isSelected}
                      onClick={() => toggleInterest(interest)}
                      className={`rounded-full border px-4 py-2 text-sm font-bold transition-colors ${
                        isSelected
                          ? "border-primary bg-primary text-white"
                          : "border-border-btn bg-surface text-muted hover:border-primary hover:text-primary"
                      }`}
                    >
                      {interest}
                    </button>
                  );
                })}
              </div>

              <Field
                id="customInterest"
                label="Add your own"
                hint={`${selectedInterests.length}/10 interests selected`}
              >
                <div className="flex flex-col gap-3 sm:flex-row">
                  <Input
                    id="customInterest"
                    value={customInterest}
                    maxLength={50}
                    placeholder="e.g. Chess"
                    onChange={(event) => setCustomInterest(event.target.value)}
                    onKeyDown={(event) => {
                      if (event.key === "Enter") {
                        event.preventDefault();
                        addCustomInterest();
                      }
                    }}
                  />
                  <Button
                    type="button"
                    variant="outline"
                    onClick={addCustomInterest}
                    disabled={!customInterest.trim() || selectedInterests.length >= 10}
                  >
                    Add
                  </Button>
                </div>
              </Field>

              {errors.interests?.message && (
                <p className="text-xs font-semibold text-status-warning-text" role="alert">
                  {errors.interests.message}
                </p>
              )}

              <div className="flex flex-wrap items-center justify-between gap-3 border-t border-border-divider pt-5">
                <Button type="button" variant="ghost" onClick={() => setStep(0)} disabled={isBusy}>
                  Back
                </Button>
                <Button type="submit" variant="primary" loading={isBusy} disabled={isBusy}>
                  Finish setup
                </Button>
              </div>
            </>
          )}
        </form>
      </Card>

      <p className="text-center text-xs text-muted">
        You can always update these details later from your profile settings.
      </p>
    </div>
  );
}
