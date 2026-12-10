import { purchaseQuantityLimits } from "../constants/commerce";

const guid = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

export const isGuid = (value) => typeof value === "string" && guid.test(value);

export function normalizePurchaseSelection(item) {
  if (!item || !isGuid(item.variantId)) return null;
  const quantity = Number(item.quantity);
  return Number.isFinite(quantity) &&
    quantity >= purchaseQuantityLimits.minimum &&
    quantity <= purchaseQuantityLimits.maximum
    ? { variantId: item.variantId, quantity }
    : null;
}
