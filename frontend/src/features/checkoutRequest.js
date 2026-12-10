import { isGuid } from "../utils/purchaseSelection";

const key = (userId, mode) => `freshcart.checkout-request:${userId}:${mode}`;
const memory = new Map();

export const checkoutRequest = {
  read(userId, mode) {
    if (!userId) return null;
    let value = memory.get(key(userId, mode));
    try {
      value =
        JSON.parse(sessionStorage.getItem(key(userId, mode)) || "null") ||
        value;
    } catch {
      /* Keep this tab usable without storage. */
    }
    return value && isGuid(value.requestId) ? value : null;
  },
  prepare(userId, mode, body, items) {
    const fingerprint = JSON.stringify({
      ...body,
      shops: [...body.shops].sort((a, b) => a.shopId.localeCompare(b.shopId)),
      items: [...items]
        .map((item) => [item.productVariantId, item.quantity, item.unitPrice])
        .sort((a, b) => a[0].localeCompare(b[0])),
    });
    const previous = this.read(userId, mode);
    if (previous?.fingerprint === fingerprint) return previous.requestId;
    const value = { requestId: crypto.randomUUID(), fingerprint };
    memory.set(key(userId, mode), value);
    try {
      sessionStorage.setItem(key(userId, mode), JSON.stringify(value));
    } catch {
      /* Fall back to the current tab. */
    }
    return value.requestId;
  },
  clear(userId, mode) {
    memory.delete(key(userId, mode));
    try {
      sessionStorage.removeItem(key(userId, mode));
    } catch {
      /* Storage may be disabled. */
    }
  },
};
