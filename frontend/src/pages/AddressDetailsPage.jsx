import { useAddress } from "../hooks/useAddress";
import { AddressSummary } from "../components/account/AddressSummary";
import { AccountPageLayout } from "../components/account/AccountPageLayout";
import { Button } from "../components/ui/Button";
import { routes } from "../constants/routes";
export function AddressDetailsPage({ addressId, onNavigate }) {
  const { address, loading, error } = useAddress(addressId);
  return (
    <AccountPageLayout
      title="Address details"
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
            <div className="account-form-actions">
              <Button
                onClick={() => onNavigate(routes.addressEditPrefix + addressId)}
              >
                Edit address
              </Button>
              {!address.isDefault && (
                <Button
                  variant="secondary"
                  onClick={() =>
                    onNavigate(routes.addressDefaultPrefix + addressId)
                  }
                >
                  Make default
                </Button>
              )}
              <Button
                variant="secondary"
                onClick={() =>
                  onNavigate(routes.addressDeletePrefix + addressId)
                }
              >
                Delete address
              </Button>
            </div>
          </div>
        )
      )}
    </AccountPageLayout>
  );
}
