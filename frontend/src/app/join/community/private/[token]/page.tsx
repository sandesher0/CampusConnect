import type { Metadata } from "next";
import PrivateCommunityInvitePage from "./PrivateCommunityInvitePage";

export const metadata: Metadata = {
  title: "Join Private Community | CampusConnect",
  description: "Redeem a private community invite and request access.",
};

export default function Page() {
  return <PrivateCommunityInvitePage />;
}
