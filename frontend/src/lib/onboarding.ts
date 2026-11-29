import type { AccountInfo } from "@/types/user";

export function needsOnboarding(user: AccountInfo | null | undefined): boolean {
  if (!user) return false;
  return user.user.onboardingCompletedAt === null;
}
