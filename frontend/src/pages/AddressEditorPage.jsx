import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { useAddress } from "../hooks/useAddress";
import { toast } from "../features/toast";
import { AddressForm, blankAddress } from "../components/account/AddressForm";
import { AccountPageLayout } from "../components/account/AccountPageLayout";
import { routes } from "../constants/routes";
export function AddressEditorPage({ addressId, onNavigate }) {
  const { address, loading, error } = useAddress(addressId);
  const [form, setForm] = useState(blankAddress),
    [busy, setBusy] = useState(false);
  useEffect(() => {
    if (address)
      setForm(
        Object.fromEntries(
          Object.keys(blankAddress).map((key) => [
            key,
            address[key] ?? blankAddress[key],
          ]),
        ),
      );
  }, [address]);
  const save = async (event) => {
    event.preventDefault();
    setBusy(true);
    try {
      if (addressId) await allApi.addresses.update(addressId, form);
      else await allApi.addresses.create(form);
      toast.success(addressId ? "Address updated." : "Address added.");
      onNavigate(routes.addresses);
    } catch {
      /* Retain the draft after the shared API error toast. */
    } finally {
      setBusy(false);
    }
  };
  return (
    <AccountPageLayout
      title={addressId ? "Edit address" : "Add address"}
      parent={{ route: routes.addresses, label: "Delivery addresses" }}
      onNavigate={onNavigate}
    >
      {loading ? (
        <p role="status">Loading address…</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : (
        <AddressForm
          form={form}
          setForm={setForm}
          busy={busy}
          onSubmit={save}
          onCancel={() => onNavigate(routes.addresses)}
          editing={Boolean(addressId)}
        />
      )}
    </AccountPageLayout>
  );
}
