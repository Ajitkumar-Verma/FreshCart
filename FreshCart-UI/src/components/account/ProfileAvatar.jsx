import { useState } from "react";
import { useProfilePicture } from "../../hooks/useProfilePicture";
import { translate } from "../../translations";

export function ProfileAvatar({ profile, small = false, large = false, preview }) {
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
      className={"profile-avatar" + (small ? " profile-avatar--small" : "") + (large ? " profile-avatar--large" : "")}
    >
      {source && failed !== source ? (
        <img
          src={source}
          alt={translate("acct.avatar.alt", { name: profile?.displayName || translate("acct.avatar.you") })}
          onError={() => setFailed(source)}
        />
      ) : (
        <span aria-label={translate("acct.avatar.initials")}>{initials}</span>
      )}
    </span>
  );
}
