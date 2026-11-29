import type { Metadata } from "next";
import OnboardingPage from "./OnboardingPage";

export const metadata: Metadata = {
  title: "Complete Your Profile",
  description: "Tell CampusConnect about your major, interests, and background.",
};

export default function Page() {
  return <OnboardingPage />;
}
