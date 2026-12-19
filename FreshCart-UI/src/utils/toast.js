const eventName = "freshcart:toast";
// Error text that an on-screen inline alert already shows; the matching toast would only repeat it.
const inlineErrors = new Map();
const inlineGraceMs = 120;
export const toast = {
  show(message, type = "info") {
    if (message && typeof window !== "undefined")
      window.dispatchEvent(
        new CustomEvent(eventName, { detail: { message, type } }),
      );
  },
  success(message) {
    this.show(message, "success");
  },
  error(message) {
    // Wait a moment: the page that caught the error may be about to show it inline.
    setTimeout(() => {
      if (!inlineErrors.has(message)) this.show(message, "error");
    }, inlineGraceMs);
  },
  /** Called by inline error alerts while mounted; returns the function that removes the registration. */
  registerInline(message) {
    inlineErrors.set(message, (inlineErrors.get(message) || 0) + 1);
    return () => {
      const left = (inlineErrors.get(message) || 1) - 1;
      if (left > 0) inlineErrors.set(message, left);
      else inlineErrors.delete(message);
    };
  },
  subscribe(listener) {
    const changed = (event) => listener(event.detail);
    window.addEventListener(eventName, changed);
    return () => window.removeEventListener(eventName, changed);
  },
};
