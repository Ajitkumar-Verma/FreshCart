const eventName = "freshcart:toast";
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
    this.show(message, "error");
  },
  subscribe(listener) {
    const changed = (event) => listener(event.detail);
    window.addEventListener(eventName, changed);
    return () => window.removeEventListener(eventName, changed);
  },
};
