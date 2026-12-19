import { ProfilePage } from "./ProfilePage";

/** Older route: the profile page with the change-password modal open. */
export function ProfilePasswordPage({ onNavigate, onSignedOut }) {
  return <ProfilePage onNavigate={onNavigate} onSignedOut={onSignedOut} initial={{ tab: "security", modal: "password" }} />;
}
