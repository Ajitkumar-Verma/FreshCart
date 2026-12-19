import { useEffect, useState } from "react";
import { loyaltyApi } from "../../api/loyaltyApi";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { Card } from "../../components/Card";
import { EmptyState } from "../../components/EmptyState";
import { Checkbox } from "../../components/FormField";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { Skeleton } from "../../components/Skeleton";
import { ValidatedForm } from "../../components/ValidatedForm";
import { useFormAction } from "../../hooks/useFormAction";
import { translate } from "../../translations";

export function ShopLoyaltyPanel({ shops }) {
  const action = useFormAction();
  const [shopId, setShopId] = useState("");
  const [settings, setSettings] = useState(null);
  const [enabled, setEnabled] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  useEffect(() => {
    setShopId((current) => (shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""));
  }, [shops]);
  useEffect(() => {
    let active = true;
    setSettings(null);
    setError("");
    if (!shopId) return undefined;
    setLoading(true);
    loyaltyApi
      .shop(shopId)
      .then((result) => {
        if (!active) return;
        setSettings(result.data);
        setEnabled(result.data.enabled);
      })
      .catch((exception) => active && setError(exception.message))
      .finally(() => active && setLoading(false));
    return () => {
      active = false;
    };
  }, [shopId]);
  const save = async () => {
    const ok = await action.run(() => loyaltyApi.setShop(shopId, enabled), translate("mgmt.loyalty.saved"));
    if (ok) setSettings((current) => ({ ...current, enabled }));
  };
  if (!shops.length) return <EmptyState hint={translate("mgmt.scope.noShops")} icon="store" />;
  return (
    <div className="management-panel mgmt-stack">
      <div className="mgmt-toolbar">
        <ScopeSelect shops={shops} value={shopId} onChange={setShopId} disabled={action.busy} />
      </div>
      {error && <Alert type="error">{error}</Alert>}
      {loading && <Skeleton height={160} />}
      {settings && (
        <Card>
          <h2>{translate("mgmt.loyalty.heading")}</h2>
          <p>{translate("mgmt.loyalty.how")}</p>
          <p>{translate("mgmt.loyalty.rules")}</p>
          <ValidatedForm
            errors={action.fieldErrors}
            onSubmit={(event) => {
              event.preventDefault();
              save();
            }}
          >
            <Checkbox
              name="enabled"
              label={translate("mgmt.loyalty.enable")}
              checked={enabled}
              disabled={action.busy || !settings.canEdit}
              onChange={(event) => setEnabled(event.target.checked)}
            />
            {action.error && <Alert type="error">{action.error}</Alert>}
            {settings.canEdit ? (
              <Button type="submit" loading={action.busy} disabled={enabled === settings.enabled}>
                {translate("mgmt.loyalty.save")}
              </Button>
            ) : (
              <p className="muted">{translate("mgmt.loyalty.readOnly")}</p>
            )}
          </ValidatedForm>
        </Card>
      )}
    </div>
  );
}
