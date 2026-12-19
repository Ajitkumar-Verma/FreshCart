import { ProfilePage } from "./ProfilePage";

/** Older routes: the profile page with the picture modal (or the remove confirmation) open. */
export function ProfilePicturePage({ onNavigate, removing = false }) {
  return <ProfilePage onNavigate={onNavigate} initial={{ tab: "details", modal: removing ? "pictureRemove" : "picture" }} />;
}
