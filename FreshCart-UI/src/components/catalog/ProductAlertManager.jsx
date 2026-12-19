import { useEffect, useState } from "react";
import { translate } from "../../translations/index.js";
import { Alert } from "../Alert";
import { productAlertsApi } from "../../api/productAlertsApi";
import { authStorage } from "../../api/httpClient";
import { DataTable } from "../DataTable";
import { ConfirmDialog } from "../ConfirmDialog";
import { Button } from "../Button";
import { ProductAlertControl } from "./ProductAlertControl";
import { routes } from "../../config/routes";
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
      <h2>{translate("store.alerts.managerTitle")}</h2>
      <p>{translate("store.alerts.managerNote")}</p>
      {error && (
        <Alert type="error">{error}</Alert>
      )}
      <DataTable
        title={translate("store.alerts.subscriptions")}
        items={items}
        loading={loading}
        columns={[
          {
            key: "product",
            label: translate("store.alerts.product"),
            value: (item) =>
              `${item.productName} · ${item.unitQuantity} ${item.unitName}`,
          },
          {
            key: "state",
            label: translate("store.alerts.availability"),
            value: (item) =>
              !item.isPublic
                ? translate("store.alerts.notListed")
                : item.isAvailable
                  ? translate("store.alerts.inStock")
                  : translate("store.alerts.outOfStock"),
          },
          {
            key: "price",
            label: translate("store.alerts.currentPrice"),
            value: (item) =>
              item.isPublic
                ? money(item.currentPrice, item.currencyCode)
                : translate("catalog.unavailable"),
          },
          {
            key: "preferences",
            label: translate("store.alerts.alerts"),
            value: (item) =>
              [
                item.stockAlert ? translate("store.alerts.restock") : "",
                item.priceAlert
                  ? item.pricePaused
                    ? translate("store.alerts.paused")
                    : item.targetPrice != null
                      ? translate("store.alerts.priceAtMost", { price: money(item.targetPrice, item.priceCurrencyCode || item.currencyCode) })
                      : translate("store.alerts.priceDrops")
                  : "",
              ]
                .filter(Boolean)
                .join(" · "),
          },
        ]}
        toolbarActions={
          <>
            <Button variant="secondary" disabled={loading} onClick={load}>
              {translate("store.alerts.refresh")}
            </Button>
            <Button
              variant="secondary"
              disabled={!items.length}
              onClick={() => setClear(true)}
            >
              {translate("store.alerts.removeAll")}
            </Button>
          </>
        }
        actions={(item) => [
          {
            label: translate("store.alerts.view"),
            disabled: !item.isPublic,
            onClick: () =>
              onNavigate(routes.productPagePrefix + item.productId),
          },
          {
            label: translate("store.alerts.edit"),
            disabled: !item.isPublic,
            onClick: () => setEdit(item),
          },
          {
            label: translate("store.alerts.remove"),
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
          title={translate("store.alerts.removeTitle", { name: removing.productName })}
          onClose={() => setRemoving(null)}
          onConfirm={async () => {
            await productAlertsApi.remove(removing.productVariantId);
            await load();
          }}
        />
      )}
      {clear && (
        <ConfirmDialog
          title={translate("store.alerts.removeAllTitle")}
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
