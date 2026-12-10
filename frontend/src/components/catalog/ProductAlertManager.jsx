import { useEffect, useState } from "react";
import { productAlertsApi } from "../../apis/productAlertsApi";
import { authStorage } from "../../apis/httpClient";
import { DataGrid } from "../ui/DataGrid";
import { ConfirmDialog } from "../ui/ConfirmDialog";
import { Button } from "../ui/Button";
import { ProductAlertControl } from "./ProductAlertControl";
import { routes } from "../../constants/routes";
import { money } from "../../utils/format";

export function ProductAlertManager({ onNavigate }) {
  const [items, setItems] = useState([]),
    [loading, setLoading] = useState(true),
    [error, setError] = useState("");
  const [removing, setRemoving] = useState(null),
    [edit, setEdit] = useState(null),
    [clear, setClear] = useState(false);
  const load = async () => {
    setLoading(true);
    try {
      setItems((await productAlertsApi.list()).data || []);
      setError("");
    } catch (exception) {
      setError(exception.message);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    load();
  }, []);
  return (
    <section className="management-panel">
      <h2>Your product alerts</h2>
      <p>
        Alerts track the exact pack you opted into. Removing a wishlist does not
        remove these separate preferences.
      </p>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      <DataGrid
        title="Stock and price subscriptions"
        items={items}
        loading={loading}
        columns={[
          {
            key: "product",
            label: "Product",
            value: (item) =>
              `${item.productName} · ${item.unitQuantity} ${item.unitName}`,
          },
          {
            key: "state",
            label: "Availability",
            value: (item) =>
              !item.isPublic
                ? "Not currently listed"
                : item.isAvailable
                  ? "Stock available"
                  : "Out of stock",
          },
          {
            key: "price",
            label: "Current price",
            value: (item) =>
              item.isPublic
                ? money(item.currentPrice, item.currencyCode)
                : "Unavailable",
          },
          {
            key: "preferences",
            label: "Alerts",
            value: (item) =>
              [
                item.stockAlert ? "Restock" : "",
                item.priceAlert
                  ? item.pricePaused
                    ? "Price alerts paused — review currency"
                    : item.targetPrice != null
                      ? `Price ≤ ${money(item.targetPrice, item.priceCurrencyCode || item.currencyCode)}`
                      : "Price drops"
                  : "",
              ]
                .filter(Boolean)
                .join(" · "),
          },
        ]}
        toolbarActions={
          <>
            <Button variant="secondary" disabled={loading} onClick={load}>
              Refresh alerts
            </Button>
            <Button
              variant="secondary"
              disabled={!items.length}
              onClick={() => setClear(true)}
            >
              Remove all alerts
            </Button>
          </>
        }
        actions={(item) => [
          {
            label: "View product",
            disabled: !item.isPublic,
            onClick: () =>
              onNavigate(routes.productPagePrefix + item.productId),
          },
          {
            label: "Edit alert preferences",
            disabled: !item.isPublic,
            onClick: () => setEdit(item),
          },
          {
            label: "Remove alert",
            danger: true,
            onClick: () => setRemoving(item),
          },
        ]}
      />
      {edit && (
        <ProductAlertControl
          key={edit.productVariantId}
          autoOpen
          variantId={edit.productVariantId}
          label={`${edit.productName} · ${edit.unitQuantity} ${edit.unitName} · ${money(edit.currentPrice, edit.currencyCode)}`}
          userId={authStorage.read()?.userId}
          onNavigate={onNavigate}
          onDismiss={() => setEdit(null)}
          onSaved={async () => {
            await load();
            setEdit(null);
          }}
        />
      )}
      {removing && (
        <ConfirmDialog
          title={`Remove alerts for ${removing.productName}?`}
          onClose={() => setRemoving(null)}
          onConfirm={async () => {
            await productAlertsApi.remove(removing.productVariantId);
            await load();
          }}
        />
      )}
      {clear && (
        <ConfirmDialog
          title="Remove all product alert preferences?"
          onClose={() => setClear(false)}
          onConfirm={async () => {
            await productAlertsApi.removeAll();
            await load();
          }}
        />
      )}
    </section>
  );
}
