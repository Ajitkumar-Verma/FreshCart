import { AddressesPage } from "./AddressesPage";

/** Older route (address:id): the address book with the details modal open. */
export function AddressDetailsPage({ addressId, onNavigate }) {
  return <AddressesPage onNavigate={onNavigate} initial={{ mode: "view", id: addressId }} />;
}
