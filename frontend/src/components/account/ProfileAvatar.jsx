import { useState } from "react";
import { useProfilePicture } from "../../hooks/useProfilePicture";
export function ProfileAvatar({ profile, small = false, preview }) {
  const picture = useProfilePicture(profile);
  const [failed, setFailed] = useState("");
  const source = preview || picture;
  const initials = (profile?.displayName || "FreshCart")
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0])
    .join("")
    .toUpperCase();
  return (
    <span
      className={"profile-avatar" + (small ? " profile-avatar--small" : "")}
    >
      {source && failed !== source ? (
        <img
          src={source}
          alt={(profile?.displayName || "Your") + " profile picture"}
          onError={() => setFailed(source)}
        />
      ) : (
        <span aria-label="Profile initials">{initials}</span>
      )}
    </span>
  );
}
