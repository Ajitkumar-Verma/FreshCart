import { AddressesPage } from "./AddressesPage";

/** Older routes (address-new, address-edit:id): the address book with the add or edit modal open. */
export function AddressEditorPage({ addressId, onNavigate }) {
  return <AddressesPage onNavigate={onNavigate} initial={addressId ? { mode: "edit", id: addressId } : { mode: "add" }} />;
}
