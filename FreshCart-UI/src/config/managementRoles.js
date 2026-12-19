import { translate } from "../translations";

/** Application roles an administrator can assign when creating an account. */
export const accountRoles = ["Customer", "ShopOwner", "ShopStaff", "PlatformAdmin"];
export const shopRoles = ["Manager", "Staff"];

const known = { PlatformAdmin: "admin", ShopOwner: "owner", ShopManager: "manager", ShopStaff: "staff", Customer: "customer", Manager: "manager", Staff: "staff", Owner: "owner" };

/** Translated role name; unknown roles show as written. */
export const roleText = (role) => (known[role] ? translate("mgmt.role." + known[role]) : String(role ?? ""));
