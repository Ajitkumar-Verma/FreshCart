import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { customerApi } from "../apis/customerApi";
import { DataGrid } from "../components/ui/DataGrid";
import { ConfirmDialog } from "../components/ui/ConfirmDialog";
import { routes } from "../constants/routes";
import { money } from "../utils/format";
import { toast } from "../features/toast";
export function WishlistDetailsPage({ wishlistId, onNavigate }) {
  const [list, setList] = useState(null),
    [items, setItems] = useState([]),
    [loading, setLoading] = useState(true),
    [removing, setRemoving] = useState(null),
    [busy, setBusy] = useState(false);
  const load = async () => {
    try {
      const [lists, products] = await Promise.all([
        allApi.wishlists.list(),
        allApi.wishlists.items(wishlistId),
      ]);
      setList(lists.data.find((item) => item.id === wishlistId) || null);
      setItems(
        (products.data || []).map((item) => ({
          ...item,
          productName: item.isAvailable
            ? item.productName
            : `${item.productName} · unavailable for saved quantity`,
        })),
      );
    } catch {
      /* The shared toast reports failures. */
    } finally {
      setLoading(false);
    }
  };
  const [quantities, setQuantities] = useState({});
  useEffect(
    () =>
      setQuantities(
        Object.fromEntries(
          items.map((item) => [item.productId, String(item.quantity || 1)]),
        ),
      ),
    [items],
  );
  const addItemToCart = async (item) => {
    if (!item.isAvailable) return false;
    let variantId = item.productVariantId;
    if (!variantId) {
      const { data: product } = await allApi.products.get(item.productId);
      variantId = product?.productVariantId;
    }
    if (!variantId) throw new Error("This product is currently unavailable.");
    await customerApi.addCartItem(variantId, { quantity: item.quantity || 1 });
    return true;
  };
  const saveQuantity = async (item) => {
    const quantity = Number(quantities[item.productId]);
    if (!Number.isFinite(quantity) || quantity < 0.001 || quantity > 9999999) {
      setQuantities((current) => ({
        ...current,
        [item.productId]: String(item.quantity || 1),
      }));
      toast.error("Enter a quantity between 0.001 and 9,999,999.");
      return;
    }
    if (quantity === Number(item.quantity || 1)) return;
    try {
      await allApi.wishlists.updateItemQuantity(wishlistId, item.productId, {
        quantity,
      });
      await load();
      toast.success("Saved basket quantity updated.");
    } catch {
      setQuantities((current) => ({
        ...current,
        [item.productId]: String(item.quantity || 1),
      }));
    }
  };
  const addAllToCart = async () => {
    if (busy || !items.length) return;
    setBusy(true);
    let added = 0;
    try {
      for (const item of items) {
        try {
          if (await addItemToCart(item)) added += 1;
        } catch {
          /* Keep processing other saved products that are still available. */
        }
      }
      if (!added)
        toast.error(
          "None of these saved products are currently available to add. Review the marked items and quantities.",
        );
    } finally {
      setBusy(false);
    }
  };
  useEffect(() => {
    load();
  }, [wishlistId]);
  const columns = [
    { key: "name", label: "Product", value: (item) => item.productName },
    {
      key: "price",
      label: "Price",
      value: (item) =>
        item.isAvailable ? money(item.price, item.currencyCode) : "Unavailable",
    },
    {
      key: "quantity",
      label: "Basket quantity",
      value: (item) => item.quantity,
      render: (item) => (
        <input
          className="input saved-basket-quantity"
          type="number"
          min="0.001"
          max="9999999"
          step="0.001"
          aria-label={`Quantity of ${item.productName} in saved basket`}
          value={quantities[item.productId] ?? String(item.quantity || 1)}
          onChange={(event) =>
            setQuantities((current) => ({
              ...current,
              [item.productId]: event.target.value,
            }))
          }
          onBlur={() => saveQuantity(item)}
          onKeyDown={(event) => {
            if (event.key === "Enter") event.currentTarget.blur();
          }}
        />
      ),
    },
  ];
  return (
    <section className="section">
      <button
        className="text-button"
        onClick={() => onNavigate(routes.wishlists)}
      >
        All wishlists
      </button>
      <div className="section-heading">
        <h1>{list?.name || "Wishlist"}</h1>
        {list && (
          <div className="workflow-actions">
            <button
              className="button button--primary"
              disabled={busy || !items.some((item) => item.isAvailable)}
              onClick={addAllToCart}
            >
              Add saved basket to cart
            </button>
            <button
              className="button button--secondary"
              onClick={() => onNavigate(routes.wishlistEditPrefix + wishlistId)}
            >
              Edit wishlist name
            </button>
          </div>
        )}
      </div>
      {!loading && !list ? (
        <p>This wishlist is unavailable.</p>
      ) : (
        <div className="management-panel">
          <DataGrid
            title="Saved products"
            items={items}
            loading={loading}
            columns={columns}
            toolbarActions={
              <button
                className="button button--primary"
                disabled={!list}
                onClick={() =>
                  onNavigate(routes.wishlistAddPrefix + wishlistId)
                }
              >
                + Add product
              </button>
            }
            onRowClick={(item) =>
              onNavigate(routes.productPagePrefix + item.productId)
            }
            actions={(item) => [
              {
                label: "View product",
                onClick: () =>
                  onNavigate(routes.productPagePrefix + item.productId),
              },
              {
                label: "Add to cart",
                disabled: busy || !item.isAvailable,
                onClick: async () => {
                  setBusy(true);
                  try {
                    await addItemToCart(item);
                  } catch {
                  } finally {
                    setBusy(false);
                  }
                },
              },
              {
                label: "Remove",
                danger: true,
                onClick: () => setRemoving(item),
              },
            ]}
          />
        </div>
      )}
      {removing && (
        <ConfirmDialog
          title={"Remove " + removing.productName + "?"}
          onClose={() => setRemoving(null)}
          onConfirm={async () => {
            await allApi.wishlists.removeItem(wishlistId, removing.productId);
            await load();
            toast.success("Product removed from wishlist.");
          }}
        />
      )}
    </section>
  );
}
