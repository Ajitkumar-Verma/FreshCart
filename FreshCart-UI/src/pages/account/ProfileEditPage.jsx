import { ProfilePage } from "./ProfilePage";

/** Older route: the profile page with the edit modal open. */
export function ProfileEditPage({ onNavigate }) {
  return <ProfilePage onNavigate={onNavigate} initial={{ tab: "details", modal: "edit" }} />;
}
