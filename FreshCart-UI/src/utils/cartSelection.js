const eventName = "freshcart:cart-changed";
export const cartEvents = {
  changed() {
    window.dispatchEvent(new Event(eventName));
  },
  subscribe(listener) {
    window.addEventListener(eventName, listener);
    return () => window.removeEventListener(eventName, listener);
  },
};
const memory = new Map();
const key = (userId) => "freshcart.cart-selection:" + userId;
export const cartSelection = {
  read(userId, items) {
    let saved = memory.get(key(userId));
    try {
      saved =
        JSON.parse(sessionStorage.getItem(key(userId)) || "null") || saved;
    } catch {
      /* Use this tab's selection if storage is unavailable. */
    }
    const known = new Set(saved?.known || []),
      selected = new Set(saved?.selected || []);
    const ids = items
      .filter(
        (item) =>
          selected.has(item.productVariantId) ||
          (!known.has(item.productVariantId) && item.isAvailable),
      )
      .map((item) => item.productVariantId);
    this.write(userId, items, ids);
    return ids;
  },
  write(userId, items, selected) {
    const value = {
      known: items.map((item) => item.productVariantId),
      selected: [...selected],
    };
    memory.set(key(userId), value);
    try {
      sessionStorage.setItem(key(userId), JSON.stringify(value));
    } catch {
      /* Keep selection in memory. */
    }
  },
};
