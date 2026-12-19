import { useProfile } from "../../hooks/useProfile";
import { ProfileAvatar } from "./ProfileAvatar";
export function HeaderAccountAvatar() {
  const { profile } = useProfile();
  return <ProfileAvatar profile={profile} small />;
}
