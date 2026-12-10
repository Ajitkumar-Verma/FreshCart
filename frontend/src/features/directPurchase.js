import { normalizePurchaseSelection } from "../utils/purchaseSelection";
import { purchaseIntentLifetimeMs } from "../constants/commerce";

const storageKey = "freshcart.direct-purchase";
let memorySelection = null;

export const directPurchase = {
  remember: (selection) => {
    const item = normalizePurchaseSelection(selection);
    if (!item) return null;
    memorySelection = { ...item, createdAt: Date.now() };
    try {
      sessionStorage.setItem(storageKey, JSON.stringify(memorySelection));
    } catch {
      /* Keep the current tab usable without storage. */
    }
    return item;
  },
  read: () => {
    let selection = memorySelection;
    try {
      selection =
        JSON.parse(sessionStorage.getItem(storageKey) || "null") ||
        memorySelection;
    } catch {
      /* Fall back to this tab's memory. */
    }
    if (
      !selection ||
      !Number.isFinite(selection.createdAt) ||
      Date.now() - selection.createdAt > purchaseIntentLifetimeMs ||
      selection.createdAt > Date.now()
    )
      return null;
    return normalizePurchaseSelection(selection);
  },
  clear: () => {
    memorySelection = null;
    try {
      sessionStorage.removeItem(storageKey);
    } catch {
      /* Storage may be disabled. */
    }
  },
};
