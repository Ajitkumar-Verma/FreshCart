import { ProfilePage } from "./ProfilePage";

/** Older routes (email verification, active sign-ins): the profile page on its security tab. */
export function ProfileSecurityPage({ onNavigate }) {
  return <ProfilePage onNavigate={onNavigate} initial={{ tab: "security" }} />;
}
