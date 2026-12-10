import { useCallback, useEffect, useRef, useState } from "react";
import { allApi } from "../apis/allApi";
import { authStorage } from "../apis/httpClient";
import { SaveForLaterDialog } from "../components/cart/SaveForLaterDialog";
import { CartItemRow } from "../components/cart/CartItemRow";
import { CartSubtotal } from "../components/cart/CartSubtotal";
import { cartEvents, cartSelection } from "../features/cartSelection";
import { routes } from "../constants/routes";
import { toast } from "../features/toast";
export function CartPage({ onNavigate }) {
  const userId = authStorage.read()?.userId;
  const [cart, setCart] = useState(null),
    [selected, setSelected] = useState([]),
    [loading, setLoading] = useState(true),
    [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const [saving, setSaving] = useState(null);
  const revision = useRef(0);
  const apply = (data) => {
    setCart(data);
    setSelected(cartSelection.read(userId, data.items));
  };
  const load = useCallback(async () => {
    const current = ++revision.current;
    try {
      const { data } = await allApi.cart.get();
      if (current === revision.current) {
        apply(data);
        setError("");
      }
    } catch (exception) {
      if (current === revision.current) setError(exception.message);
    } finally {
      if (current === revision.current) setLoading(false);
    }
  }, [userId]);
  useEffect(() => {
    load();
    return () => {
      revision.current++;
    };
  }, [load]);
  const items = cart?.items || [],
    chosen = items.filter((item) => selected.includes(item.productVariantId));
  const select = (ids) => {
    cartSelection.write(userId, items, ids);
    setSelected(ids);
  };
  const update = async (item, quantity) => {
    setBusy(true);
    setError("");
    try {
      const { data } =
        quantity <= 0
          ? await allApi.cart.remove(item.productVariantId)
          : await allApi.cart.update(item.productVariantId, { quantity });
      apply(data);
      if (quantity <= 0) toast.success("Product removed from your cart.");
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="section basket-page">
      <div className="breadcrumb">
        <button
          className="text-button"
          onClick={() => onNavigate(routes.products)}
        >
          Shop products
        </button>
        <span>›</span>
        <span>Shopping cart</span>
      </div>
      <div className="basket-layout">
        <div className="basket-products">
          <div className="basket-heading">
            <h1>Shopping cart</h1>
            <button
              className="text-button"
              disabled={busy || !items.length}
              onClick={() =>
                select(
                  selected.length === items.length
                    ? []
                    : items.map((item) => item.productVariantId),
                )
              }
            >
              {items.length && selected.length === items.length
                ? "Deselect all items"
                : "Select all items"}
            </button>
            <span className="basket-price-label">Price</span>
          </div>
          {loading ? (
            <p role="status">Loading your cart…</p>
          ) : error && !cart ? (
            <div className="empty-state">
              <p>{error}</p>
              <button className="button" onClick={load}>
                Try again
              </button>
            </div>
          ) : !items.length ? (
            <div className="empty-state">
              <h2>Your cart is empty</h2>
              <p>Find something fresh from a local shop.</p>
              <button
                className="button button--purchase"
                onClick={() => onNavigate(routes.products)}
              >
                Continue shopping
              </button>
            </div>
          ) : (
            items.map((item) => (
              <CartItemRow
                key={item.id}
                item={item}
                selected={selected.includes(item.productVariantId)}
                disabled={busy}
                onNavigate={onNavigate}
                onSave={() => setSaving(item)}
                onQuantity={(quantity) => update(item, quantity)}
                onSelect={() =>
                  select(
                    selected.includes(item.productVariantId)
                      ? selected.filter((id) => id !== item.productVariantId)
                      : [...selected, item.productVariantId],
                  )
                }
              />
            ))
          )}
          {error && cart && (
            <p className="field__error" role="alert">
              {error}
            </p>
          )}
          {!!items.length && (
            <p className="basket-footnote">
              Prices and stock are checked again before your order is placed.
            </p>
          )}
        </div>
        <CartSubtotal
          items={chosen}
          disabled={busy || loading}
          onCheckout={() => onNavigate(routes.checkout)}
        />
      </div>
      {saving && (
        <SaveForLaterDialog
          item={saving}
          onClose={() => setSaving(null)}
          onSaved={apply}
        />
      )}
    </section>
  );
}
