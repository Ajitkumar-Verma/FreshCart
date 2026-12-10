import { useEffect, useState } from "react";
import { loyaltyApi } from "../../apis/loyaltyApi";
import { Button } from "../../components/ui/Button";
import { toast } from "../../features/toast";
export function ShopLoyaltyPanel({ shops }) {
  const [shopId, setShopId] = useState(shops[0]?.id || ""),
    [settings, setSettings] = useState(null),
    [enabled, setEnabled] = useState(false),
    [busy, setBusy] = useState(false),
    [loading, setLoading] = useState(false),
    [error, setError] = useState("");
  useEffect(() => {
    if (!shopId && shops.length) setShopId(shops[0].id);
  }, [shops, shopId]);
  useEffect(() => {
    let active = true;
    setSettings(null);
    setError("");
    if (!shopId) return;
    setLoading(true);
    loyaltyApi
      .shop(shopId)
      .then((result) => {
        if (active) {
          setSettings(result.data);
          setEnabled(result.data.enabled);
        }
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
  }, [shopId]);
  const save = async () => {
    setBusy(true);
    setError("");
    try {
      await loyaltyApi.setShop(shopId, enabled);
      setSettings((current) => ({ ...current, enabled }));
      toast.success("Reward participation updated.");
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <div className="management-panel">
      <h2>Loyalty & rewards</h2>
      <label className="field">
        Shop
        <select
          className="input"
          value={shopId}
          disabled={busy}
          onChange={(event) => setShopId(event.target.value)}
        >
          <option value="">Choose a shop</option>
          {shops.map((shop) => (
            <option key={shop.id} value={shop.id}>
              {shop.name}
            </option>
          ))}
        </select>
      </label>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {loading && <p role="status">Loading reward settings…</p>}
      {settings && (
        <div className="card">
          <h3>Shop-funded reward discounts</h3>
          <p>
            Participation lets customers earn 1 point per ₹100 of eligible item
            spend after payment and full delivery, and redeem 1 point for ₹1
            off, up to 10% of item subtotal. Your shop funds its allocated
            discount; it reduces the invoice total and GST base.
          </p>
          <p>
            Every shop in a purchase must participate. Coupons cannot be
            combined with rewards. Turning this off affects new purchases;
            existing reward orders keep their terms. Points have no expiry under
            the current policy.
          </p>
          <label className="field">
            <span>
              <input
                type="checkbox"
                checked={enabled}
                disabled={busy || !settings.canEdit}
                onChange={(event) => setEnabled(event.target.checked)}
              />{" "}
              Enable rewards and accept shop-funded discounts
            </span>
          </label>
          {settings.canEdit ? (
            <Button
              disabled={busy || enabled === settings.enabled}
              onClick={save}
            >
              {busy ? "Saving…" : "Save participation"}
            </Button>
          ) : (
            <p className="muted">
              A shop owner, manager or platform administrator can change
              participation.
            </p>
          )}
        </div>
      )}
    </div>
  );
}
