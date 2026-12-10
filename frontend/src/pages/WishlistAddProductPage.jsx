import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { FormField, Select } from "../components/ui/FormField";
import { routes } from "../constants/routes";
import { toast } from "../features/toast";
export function WishlistAddProductPage({ wishlistId, onNavigate }) {
  const [products, setProducts] = useState([]),
    [selected, setSelected] = useState(""),
    [busy, setBusy] = useState(false);
  useEffect(() => {
    let active = true;
    allApi.products
      .list()
      .then(({ data }) => {
        if (active) setProducts(data || []);
      })
      .catch(() => {});
    return () => {
      active = false;
    };
  }, []);
  const back = () => onNavigate(routes.wishlistDetailPrefix + wishlistId);
  return (
    <section className="section">
      <button className="text-button" onClick={back}>
        Back to wishlist
      </button>
      <h1>Add a product</h1>
      <form
        className="form-card page-editor"
        onSubmit={async (event) => {
          event.preventDefault();
          setBusy(true);
          try {
            await allApi.wishlists.add(wishlistId, selected);
            toast.success("Product saved to wishlist.");
            back();
          } catch {
          } finally {
            setBusy(false);
          }
        }}
      >
        <FormField label="Product">
          <Select
            required
            disabled={busy}
            value={selected}
            onChange={(event) => setSelected(event.target.value)}
            options={products.map((product) => ({
              value: product.productId,
              label:
                product.name +
                (product.shopName ? " · " + product.shopName : ""),
            }))}
            placeholder="Choose product"
          />
        </FormField>
        <div className="workflow-actions">
          <button
            className="button button--primary"
            disabled={busy || !selected}
          >
            {busy ? "Saving…" : "Save product"}
          </button>
          <button
            className="button button--secondary"
            type="button"
            disabled={busy}
            onClick={back}
          >
            Cancel
          </button>
        </div>
      </form>
    </section>
  );
}
