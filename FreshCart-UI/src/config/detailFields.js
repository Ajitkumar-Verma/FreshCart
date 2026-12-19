import { dateTime, money } from "../utils/format";
import { translate } from "../translations";
import { roleLabel } from "../utils/presentation";
const when = (value) =>
  typeof value === "string" && value.includes("-") ? dateTime(value) : value;
export const detailFields = [
  {
    label: "Status",
    value: (item) =>
      item.isActive == null
        ? null
        : translate(item.isActive ? "mgmt.status.active" : "mgmt.status.inactive"),
  },
  {
    label: "Name",
    value: (item) =>
      item.userDisplayName || item.displayName || item.name || item.productName,
  },
  { label: "Email", value: (item) => item.userEmail || item.email },
  { label: "Phone", value: (item) => item.phone || item.phoneNumber },
  { label: "Shop", value: (item) => item.shopName },
  { label: "Branch", value: (item) => item.branchName },
  { label: "Shop role", value: (item) => item.roleName },
  {
    label: "Application access",
    value: (item) =>
      item.applicationRoles
        ? roleLabel(item.applicationRoles)
        : item.roles?.map(roleLabel).join(", "),
  },
  { label: "Category", value: (item) => item.categoryName },
  { label: "Description", value: (item) => item.description },
  {
    label: "Address",
    value: (item) => item.addressLine || item.dispatchAddress,
  },
  { label: "City", value: (item) => item.city },
  { label: "Postal code", value: (item) => item.postalCode },
  { label: "SKU", value: (item) => item.sku || item.SKU },
  {
    label: "Pack",
    value: (item) =>
      item.unitName
        ? [item.unitQuantity, item.unitName].filter(Boolean).join(" ")
        : null,
  },
  {
    label: "Price",
    value: (item) =>
      item.unitPrice != null || item.price != null
        ? money(item.unitPrice ?? item.price, item.currencyCode)
        : null,
  },
  { label: "Current stock", value: (item) => item.quantityOnHand },
  { label: "Reorder level", value: (item) => item.reorderLevel },
  { label: "Coupon", value: (item) => item.code },
  {
    label: "Discount",
    value: (item) =>
      item.discountValue != null
        ? item.discountType === 0
          ? item.discountValue + "%"
          : item.discountValue
        : null,
  },
  { label: "Delivery fee", value: (item) => item.deliveryFee },
  { label: "Minimum spend", value: (item) => item.minimumOrder },
  { label: "Starts", value: (item) => when(item.startsAt) },
  { label: "Ends", value: (item) => when(item.endsAt) },
  { label: "Capacity", value: (item) => item.capacity },
  { label: "Updated by", value: (item) => item.updatedByName },
  { label: "Created by", value: (item) => item.createdByName },
  { label: "Account", value: (item) => item.actorName },
  { label: "Record", value: (item) => item.entityDisplayName },
  { label: "Action", value: (item) => item.action },
  { label: "Subject", value: (item) => item.subject },
  { label: "Reason", value: (item) => item.reason },
];
