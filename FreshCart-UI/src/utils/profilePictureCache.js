import { authStorage } from "../api/httpClient";
import { profileApi } from "../api/profileApi";
import { fileObjectUrl } from "./fileContent";
import { profileEvents } from "./profileEvents";

// One object URL per user, so every avatar on the page (header, profile page) shares a single download.
const pictures = new Map();
const revokeDelay = 10000;

/** Returns the object URL of a user's profile picture, downloading it once; resolves null when there is none. */
export function loadProfilePicture(userId) {
  if (!pictures.has(userId))
    pictures.set(
      userId,
      profileApi
        .picture()
        .then((result) => fileObjectUrl(result.data))
        .catch(() => {
          pictures.delete(userId);
          return null;
        }),
    );
  return pictures.get(userId);
}

/** Forgets the cached pictures (after the picture or the signed-in user changed) and releases their object URLs. */
export function clearProfilePictures() {
  const released = [...pictures.values()];
  pictures.clear();
  window.setTimeout(() => released.forEach((entry) => entry.then((url) => url && URL.revokeObjectURL(url))), revokeDelay);
}

profileEvents.subscribe(clearProfilePictures);
authStorage.subscribe(clearProfilePictures);
