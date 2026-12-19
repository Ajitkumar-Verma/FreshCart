import { useCallback, useEffect, useRef, useState } from "react";
import { allApi } from "../../api/allApi";
import { authStorage } from "../../api/httpClient";
import { SaveForLaterDialog } from "../../forms/SaveForLaterDialog";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { CartItemRow } from "../../components/cart/CartItemRow";
import { CartCheckoutBar, CartSubtotal } from "../../components/cart/CartSubtotal";
import { ConfirmDialog } from "../../components/ConfirmDialog";
import { EmptyState } from "../../components/EmptyState";
import { Icon } from "../../components/Icon";
import { Skeleton } from "../../components/Skeleton";
import { cartSelection } from "../../utils/cartSelection";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";
import { toast } from "../../utils/toast";

function CartSkeleton() {
  return (
    <div className="cart-list" aria-busy="true" aria-hidden="true">
      {[0, 1, 2].map((index) => (
        <div className="cart-item" key={index}>
          <Skeleton width={84} height={84} radius="var(--radius-md)" className="cart-item__image" />
          <div className="cart-item__info">
            <Skeleton width="70%" height={18} />
            <Skeleton width="40%" height={12} />
          </div>
        </div>
      ))}
    </div>
  );
}

export function CartPage({ onNavigate }) {
  const userId = authStorage.read()?.userId;
  const [cart, setCart] = useState(null),
    [selected, setSelected] = useState([]),
    [loading, setLoading] = useState(true),
    [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const [saving, setSaving] = useState(null);
  const [removing, setRemoving] = useState(null);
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
      if (quantity <= 0) toast.success(translate("store.cart.removed"));
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  const allSelected = items.length > 0 && selected.length === items.length;
  return (
    <section className="section cart-page">
      <nav className="breadcrumb" aria-label={translate("store.breadcrumb")}>
        <button type="button" className="text-button" onClick={() => onNavigate(routes.products)}>
          {translate("store.cart.shop")}
        </button>
        <span aria-hidden="true">›</span>
        <span>{translate("store.cart.title")}</span>
      </nav>
      <div className="page-hero">
        <div>
          <h1>{translate("store.cart.title")}</h1>
          {items.length > 0 && <p className="muted">{translate("store.cart.count", { count: items.length })}</p>}
        </div>
        {items.length > 0 && (
          <Button
            variant="secondary"
            size="small"
            disabled={busy}
            onClick={() => select(allSelected ? [] : items.map((item) => item.productVariantId))}
          >
            <Icon name="check" size={16} />
            {translate(allSelected ? "store.cart.deselectAll" : "store.cart.selectAll")}
          </Button>
        )}
      </div>
      <div className="cart-layout">
        <div className="cart-products">
          {loading ? (
            <CartSkeleton />
          ) : error && !cart ? (
            <EmptyState icon="alert" title={error}>
              <Button onClick={load}>{translate("common.tryAgain")}</Button>
            </EmptyState>
          ) : !items.length ? (
            <EmptyState icon="cart" hint={translate("store.cart.empty")}>
              <Button onClick={() => onNavigate(routes.products)}>{translate("store.cart.continue")}</Button>
            </EmptyState>
          ) : (
            <div className="cart-list">
              {items.map((item) => (
                <CartItemRow
                  key={item.id}
                  item={item}
                  selected={selected.includes(item.productVariantId)}
                  disabled={busy}
                  onNavigate={onNavigate}
                  onSave={() => setSaving(item)}
                  onQuantity={(quantity) => (quantity <= 0 ? setRemoving(item) : update(item, quantity))}
                  onSelect={() =>
                    select(
                      selected.includes(item.productVariantId)
                        ? selected.filter((id) => id !== item.productVariantId)
                        : [...selected, item.productVariantId],
                    )
                  }
                />
              ))}
            </div>
          )}
          {error && cart && <Alert type="error">{error}</Alert>}
          {items.length > 0 && <p className="muted cart-footnote">{translate("store.cart.footnote")}</p>}
        </div>
        <CartSubtotal items={chosen} disabled={busy || loading} onCheckout={() => onNavigate(routes.checkout)} />
      </div>
      {items.length > 0 && (
        <CartCheckoutBar items={chosen} disabled={busy || loading} onCheckout={() => onNavigate(routes.checkout)} />
      )}
      {saving && <SaveForLaterDialog item={saving} onClose={() => setSaving(null)} onSaved={apply} onNavigate={onNavigate} />}
      {removing && (
        <ConfirmDialog
          title={translate("store.cart.removeTitle")}
          message={translate("store.cart.removeMessage", { name: removing.productName })}
          confirmLabel={translate("store.cart.delete")}
          onClose={() => setRemoving(null)}
          onConfirm={() => update(removing, 0)}
        />
      )}
    </section>
  );
}
