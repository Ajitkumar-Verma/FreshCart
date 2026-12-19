const guid = /[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}/gi;
export function displayText(value) {
  return value == null
    ? "—"
    : String(value)
        .replace(guid, "")
        .replace(/\s*[·|]\s*$/, "")
        .trim() || "—";
}
export function roleLabel(value) {
  return displayText(value)
    .replace(/PlatformAdmin/g, "Platform administrator")
    .replace(/ShopOwner/g, "Shop owner")
    .replace(/ShopManager/g, "Shop manager")
    .replace(/ShopStaff/g, "Shop staff");
}
