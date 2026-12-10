import { money } from "../utils/format";
const column = (key, label, value = (item) => item[key]) => ({
  key,
  label,
  value,
});
export const managementColumns = {
  shops: [
    column("name", "Shop"),
    column("slug", "URL slug"),
    column(
      "status",
      "Status",
      (item) => ["Pending", "Approved", "Suspended"][item.status] || "Unknown",
    ),
  ],
  branches: [
    column("name", "Branch"),
    column("city", "City"),
    column("addressLine", "Address"),
    column("postalCode", "Postal code"),
    column("isActive", "Status", (item) =>
      item.isActive ? "Active" : "Inactive",
    ),
  ],
  variants: [
    column("sku", "SKU", (item) => item.sku || item.SKU),
    column("pack", "Pack", (item) => item.unitQuantity + " " + item.unitName),
    column("unitPrice", "Price", (item) =>
      money(item.unitPrice, item.currencyCode),
    ),
    column("isActive", "Status", (item) =>
      item.isActive ? "Active" : "Inactive",
    ),
  ],
  inventory: [
    column(
      "productName",
      "Product",
      (item) => item.productName || item.variantName,
    ),
    column("quantityOnHand", "Quantity on hand"),
    column("reorderLevel", "Reorder level"),
  ],
  zones: [
    column("name", "Zone"),
    column("postalCode", "Postal code"),
    column("deliveryFee", "Delivery fee"),
    column("minimumOrder", "Minimum order"),
  ],
  slots: [
    column("startsAt", "Starts", (item) => String(item.startsAt).slice(0, 5)),
    column("endsAt", "Ends", (item) => String(item.endsAt).slice(0, 5)),
    column("capacity", "Capacity"),
  ],
  coupons: [
    column("code", "Coupon"),
    column("discount", "Discount", (item) =>
      item.discountType === 0
        ? item.discountValue + "%"
        : "Amount " + item.discountValue,
    ),
    column("minimumOrder", "Minimum spend"),
    column("isActive", "Status", (item) =>
      item.isActive ? "Active" : "Inactive",
    ),
  ],
};
