import { useEffect, useRef, useState } from "react";
import { translate } from "../../translations/index.js";
import { Alert } from "../Alert";
import { EmptyState } from "../EmptyState";
import { toast } from "../../utils/toast";
import { shoppingPreferencesApi } from "../../api/shoppingPreferencesApi";
import { Button } from "../Button";
import { ProductCard } from "./ProductCard";
import { routes } from "../../config/routes";

export function ShoppingSuggestions({ onNavigate }) {
  const [enabled, setEnabled] = useState(false),
    [items, setItems] = useState([]),
    [busy, setBusy] = useState(false),
    [adding, setAdding] = useState("");
  const [error, setError] = useState(""),
    [ready, setReady] = useState(false);
  const revision = useRef(0);
  const load = async () => {
    const current = ++revision.current;
    try {
      const { data } = await shoppingPreferencesApi.get();
      if (revision.current !== current) return;
      setEnabled(data.recommendationsEnabled);
      setItems([]);
      setReady(true);
      if (data.recommendationsEnabled) {
        const result = await shoppingPreferencesApi.suggestions();
        if (revision.current === current) setItems(result.data || []);
      }
      if (revision.current === current) {
        setError("");
        setReady(true);
      }
    } catch (exception) {
      if (revision.current === current) setError(exception.message);
    }
  };
  useEffect(() => {
    load();
    return () => {
      revision.current++;
    };
  }, []);
  const change = async (clear) => {
    revision.current++;
    setItems([]);
    setBusy(true);
    setError("");
    try {
      if (clear) {
        await shoppingPreferencesApi.clear();
        setEnabled(false);
        setReady(true);
      } else {
        await shoppingPreferencesApi.set(!enabled);
        setEnabled(!enabled);
      }
      await load();
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="management-panel">
      <h2>{translate("store.suggest.title")}</h2>
      <p>{translate("store.suggest.note")}</p>
      <div className="workflow-actions">
        <Button
          variant="secondary"
          disabled={!ready || busy}
          onClick={() => change(false)}
        >
          {translate(enabled ? "store.suggest.off" : "store.suggest.on")}
        </Button>
        <Button
          variant="secondary"
          disabled={busy}
          onClick={() => change(true)}
        >
          {translate("store.suggest.clear")}
        </Button>
      </div>
      {error && (
        <Alert type="error">{error}</Alert>
      )}
      {enabled && (
        <>
          <h3>{translate("store.suggest.heading")}</h3>
          <p>{translate("store.suggest.help")}</p>
          <div className="product-grid">
            {items.map((product) => (
              <div key={product.productId}>
                <ProductCard
                  product={product}
                  onView={() =>
                    onNavigate(routes.productPagePrefix + product.productId)
                  }
                  isAdding={adding === product.productVariantId}
                  showQuantity={false}
                  onAdd={async () => {
                    if (adding) return;
                    setAdding(product.productVariantId);
                    setError("");
                    try {
                      await shoppingPreferencesApi.addCart(
                        product.productVariantId,
                      );
                      toast.success(translate("store.cart.added", { name: product.name }));
                    } catch (exception) {
                      setError(exception.message);
                    } finally {
                      setAdding("");
                    }
                  }}
                />
              </div>
            ))}
          </div>
          {ready && !items.length && <EmptyState icon="leaf" hint={translate("store.suggest.none")} />}
        </>
      )}
    </section>
  );
}
