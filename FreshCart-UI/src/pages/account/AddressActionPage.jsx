import { AddressesPage } from "./AddressesPage";

/** Older routes (address-delete:id, address-default:id): the address book with the confirmation open. */
export function AddressActionPage({ addressId, action, onNavigate }) {
  return <AddressesPage onNavigate={onNavigate} initial={{ mode: action === "delete" ? "delete" : "default", id: addressId }} />;
}
