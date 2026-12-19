import { translate } from "../../translations";
import { StatusChip } from "../StatusChip";

/** Active / inactive chip used by branches, zones, slots, coupons and products. */
export function ActiveChip({ active }) {
  return <StatusChip tone={active ? "success" : "neutral"}>{translate(active ? "mgmt.status.active" : "mgmt.status.inactive")}</StatusChip>;
}

const shopStates = [
  ["pending", "warning"],
  ["approved", "success"],
  ["suspended", "danger"],
];

export const shopStatusText = (status) => translate("mgmt.status." + (shopStates[status]?.[0] || "unknown"));

/** Shop approval state chip (0 pending, 1 approved, 2 suspended). */
export function ShopStatusChip({ status }) {
  return <StatusChip tone={shopStates[status]?.[1] || "neutral"}>{shopStatusText(status)}</StatusChip>;
}

export const activeText = (active) => translate(active ? "mgmt.status.active" : "mgmt.status.inactive");
