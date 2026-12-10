import { useEffect, useRef, useState } from "react";
import { shoppingPreferencesApi } from "../../apis/shoppingPreferencesApi";
import { Button } from "../ui/Button";
import { ProductCard } from "./ProductCard";
import { routes } from "../../constants/routes";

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
      <h2>Shopping suggestions</h2>
      <p>
        Suggestions are off by default. This feature stores your opt-in
        preference and uses recent order categories when enabled. Clearing it
        turns suggestions off; purchase records remain in Orders.
      </p>
      <div className="workflow-actions">
        <Button
          variant="secondary"
          disabled={!ready || busy}
          onClick={() => change(false)}
        >
          {enabled ? "Turn suggestions off" : "Enable suggestions"}
        </Button>
        <Button
          variant="secondary"
          disabled={busy}
          onClick={() => change(true)}
        >
          Clear suggestion preference
        </Button>
      </div>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {enabled && (
        <>
          <h3>Suggested from your purchased categories</h3>
          <p>
            Suggestions show currently listed products with stock in a shop
            branch. Check the shop, delivery and quantity before checkout.
          </p>
          <div className="product-grid">
            {items.map((product) => (
              <div key={product.productId}>
                <p className="eyebrow">{product.shopName}</p>
                <ProductCard
                  product={product}
                  onView={() =>
                    onNavigate(routes.productPagePrefix + product.productId)
                  }
                  isAdding={adding === product.productVariantId}
                  onAdd={async () => {
                    if (adding) return;
                    setAdding(product.productVariantId);
                    setError("");
                    try {
                      await shoppingPreferencesApi.addCart(
                        product.productVariantId,
                      );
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
          {ready && !items.length && (
            <p>
              No suggestions are available from your purchased categories right
              now.
            </p>
          )}
        </>
      )}
    </section>
  );
}
