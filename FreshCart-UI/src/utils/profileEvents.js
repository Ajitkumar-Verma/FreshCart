const changed = "freshcart:profile-changed";
export const profileEvents = {
  changed() {
    window.dispatchEvent(new Event(changed));
  },
  subscribe(listener) {
    window.addEventListener(changed, listener);
    return () => window.removeEventListener(changed, listener);
  },
};
