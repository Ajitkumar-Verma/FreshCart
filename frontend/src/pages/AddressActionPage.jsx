import { useState } from "react";
import { useAddress } from "../hooks/useAddress";
import { allApi } from "../apis/allApi";
import { toast } from "../features/toast";
import { AddressSummary } from "../components/account/AddressSummary";
import { AccountPageLayout } from "../components/account/AccountPageLayout";
import { Button } from "../components/ui/Button";
import { routes } from "../constants/routes";
export function AddressActionPage({ addressId, action, onNavigate }) {
  const { address, loading, error } = useAddress(addressId);
  const [busy, setBusy] = useState(false);
  const deleting = action === "delete";
  const confirm = async () => {
    setBusy(true);
    try {
      if (deleting) await allApi.addresses.remove(addressId);
      else await allApi.addresses.setDefault(addressId);
      toast.success(deleting ? "Address deleted." : "Default address updated.");
      onNavigate(routes.addresses);
    } catch {
      /* Keep the confirmation page available after the shared error toast. */
    } finally {
      setBusy(false);
    }
  };
  return (
    <AccountPageLayout
      title={deleting ? "Delete address" : "Set default address"}
      parent={{ route: routes.addresses, label: "Delivery addresses" }}
      onNavigate={onNavigate}
    >
      {loading ? (
        <p role="status">Loading address…</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : (
        address && (
          <div className="card">
            <AddressSummary address={address} />
            <p>
              {deleting
                ? "Remove this saved delivery address? Existing order details will be retained."
                : "Use this address as your default for future checkouts?"}
            </p>
            <div className="account-form-actions">
              <Button
                variant={deleting ? "danger" : "primary"}
                disabled={busy}
                onClick={confirm}
              >
                {busy
                  ? "Saving…"
                  : deleting
                    ? "Delete address"
                    : "Make default"}
              </Button>
              <Button
                variant="secondary"
                disabled={busy}
                onClick={() =>
                  onNavigate(routes.addressDetailPrefix + addressId)
                }
              >
                Cancel
              </Button>
            </div>
          </div>
        )
      )}
    </AccountPageLayout>
  );
}
