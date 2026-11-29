import type { Metadata } from "next";
import NotificationsPage from "./NotificationsPage";

export const metadata: Metadata = {
  title: "Notifications",
  description: "View updates from your communities, events, and account activity.",
};

export default function Page() {
  return <NotificationsPage />;
}
