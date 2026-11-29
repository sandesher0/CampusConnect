"use client";

import { useEffect } from "react";
import { usePathname, useRouter } from "next/navigation";
import { needsOnboarding } from "@/lib/onboarding";
import { userService } from "@/services/userService";
import { useAuthStore } from "@/stores/authStore";

const EXCLUDED_PATHS = ["/login", "/register", "/onboarding", "/privacy", "/terms"];

export default function OnboardingGuard() {
  const pathname = usePathname();
  const router = useRouter();
  const { user, setUser } = useAuthStore();

  useEffect(() => {
    if (EXCLUDED_PATHS.some((path) => pathname === path || pathname.startsWith(`${path}/`))) {
      return;
    }

    if (!user) return;

    if (user.user.onboardingCompletedAt === undefined) {
      void userService.getCurrentUser().then(setUser).catch(() => undefined);
      return;
    }

    if (needsOnboarding(user)) {
      router.replace(`/onboarding?redirect=${encodeURIComponent(pathname)}`);
    }
  }, [pathname, router, setUser, user]);

  return null;
}
