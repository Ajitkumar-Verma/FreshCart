import { useEffect, useState } from "react";
import { profileApi } from "../apis/profileApi";

export function useProfilePicture(profile) {
  const [picture, setPicture] = useState(null);
  useEffect(() => {
    let active = true,
      url;
    setPicture(null);
    if (profile?.hasProfilePicture)
      profileApi
        .picture()
        .then((blob) => {
          if (!active) return;
          url = URL.createObjectURL(blob);
          setPicture(url);
        })
        .catch(() => {});
    return () => {
      active = false;
      if (url) URL.revokeObjectURL(url);
    };
  }, [profile]);
  return picture;
}
