import { useEffect, useState } from "react";
import { loadProfilePicture } from "../utils/profilePictureCache";
import { profileEvents } from "../utils/profileEvents";

export function useProfilePicture(profile) {
  const [picture, setPicture] = useState(null);
  const [revision, setRevision] = useState(0);
  const userId = profile?.id;
  const hasPicture = Boolean(profile?.hasProfilePicture);
  useEffect(() => profileEvents.subscribe(() => setRevision((value) => value + 1)), []);
  useEffect(() => {
    let active = true;
    if (!userId || !hasPicture) {
      setPicture(null);
      return undefined;
    }
    loadProfilePicture(userId).then((url) => {
      if (active) setPicture(url);
    });
    return () => {
      active = false;
    };
  }, [userId, hasPicture, revision]);
  return picture;
}
