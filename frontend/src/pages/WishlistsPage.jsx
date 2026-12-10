import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { DataGrid } from "../components/ui/DataGrid";
import { ConfirmDialog } from "../components/ui/ConfirmDialog";
import { routes } from "../constants/routes";
import { toast } from "../features/toast";
import { BasketReminders } from "../components/orders/BasketReminders";
import { ProductAlertManager } from "../components/catalog/ProductAlertManager";
import { ShoppingSuggestions } from "../components/catalog/ShoppingSuggestions";
export function WishlistsPage({ onNavigate }) {
  const [lists, setLists] = useState([]),
    [loading, setLoading] = useState(true),
    [removing, setRemoving] = useState(null),
    [error, setError] = useState("");
  const load = async () => {
    try {
      const { data } = await allApi.wishlists.list();
      setLists(data || []);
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
  const alertManager = (
    <>
      <ProductAlertManager onNavigate={onNavigate} />
      <ShoppingSuggestions onNavigate={onNavigate} />
    </>
  );
  return (
    <section className="section wishlists-page">
      <h1>Your wishlists</h1>
      <BasketReminders lists={lists} onChanged={load} onNavigate={onNavigate} />
      {error && <p className="field__error">{error}</p>}
      <div className="management-panel">
        <DataGrid
          title="Saved lists"
          items={lists}
          loading={loading}
          columns={[
            { key: "name", label: "Wishlist", value: (list) => list.name },
            {
              key: "reminder",
              label: "Shopping reminder",
              value: (list) => list.reminderOn || "Off",
            },
          ]}
          onRowClick={(list) =>
            onNavigate(routes.wishlistDetailPrefix + list.id)
          }
          toolbarActions={
            <button
              className="button button--primary"
              onClick={() => onNavigate(routes.wishlistCreate)}
            >
              + Create wishlist
            </button>
          }
          actions={(list) => [
            {
              label: "Open wishlist",
              onClick: () => onNavigate(routes.wishlistDetailPrefix + list.id),
            },
            {
              label: "Edit name",
              onClick: () => onNavigate(routes.wishlistEditPrefix + list.id),
            },
            { label: "Delete", danger: true, onClick: () => setRemoving(list) },
          ]}
        />
      </div>
      {alertManager}
      {removing && (
        <ConfirmDialog
          title={"Delete " + removing.name + "?"}
          onClose={() => setRemoving(null)}
          onConfirm={async () => {
            await allApi.wishlists.remove(removing.id);
            toast.success("Wishlist deleted.");
            await load();
          }}
        />
      )}
    </section>
  );
}
