import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { DataGrid } from "../components/ui/DataGrid";
import { Button } from "../components/ui/Button";
import { Icon } from "../components/ui/Icon";
import { AccountPageLayout } from "../components/account/AccountPageLayout";
import { routes } from "../constants/routes";

export function AddressesPage({ onNavigate, onContinueCheckout }) {
  const [items, setItems] = useState([]),
    [loading, setLoading] = useState(true),
    [error, setError] = useState("");
  useEffect(() => {
    let active = true;
    allApi.addresses
      .list()
      .then((result) => {
        if (active) setItems(result.data || []);
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);
  const open = (address) => onNavigate(routes.addressDetailPrefix + address.id);
  return (
    <AccountPageLayout title="Delivery addresses" onNavigate={onNavigate} wide>
      {error && <p role="alert">{error}</p>}
      <div className="management-panel">
        <DataGrid
          title="Saved addresses"
          items={items}
          loading={loading}
          columns={[
            { key: "label", label: "Label", value: (item) => item.label },
            {
              key: "recipient",
              label: "Recipient",
              value: (item) => item.recipientName,
            },
            {
              key: "address",
              label: "Delivery location",
              value: (item) =>
                item.addressLine + ", " + item.city + " " + item.postalCode,
            },
            {
              key: "default",
              label: "Default",
              value: (item) => (item.isDefault ? "Default" : "—"),
              width: 100,
            },
          ]}
          onRowClick={open}
          toolbarActions={
            <Button
              variant="secondary"
              onClick={() => onNavigate(routes.addressCreate)}
            >
              <Icon name="plus" size={17} />
              Add address
            </Button>
          }
          actions={(item) => [
            { label: "View details", onClick: () => open(item) },
            {
              label: "Edit",
              onClick: () => onNavigate(routes.addressEditPrefix + item.id),
            },
            !item.isDefault && {
              label: "Make default",
              onClick: () => onNavigate(routes.addressDefaultPrefix + item.id),
            },
            {
              label: "Delete",
              danger: true,
              onClick: () => onNavigate(routes.addressDeletePrefix + item.id),
            },
          ]}
        />
      </div>
      {!loading && !error && !items.length && (
        <p className="muted">
          Add a delivery address to continue with checkout.
        </p>
      )}
      {onContinueCheckout && items.length > 0 && (
        <div className="account-form-actions">
          <Button variant="secondary" onClick={onContinueCheckout}>
            Continue to checkout
          </Button>
        </div>
      )}
    </AccountPageLayout>
  );
}
