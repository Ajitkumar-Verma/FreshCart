import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { Modal } from "../ui/Modal";
import { FormField, Select } from "../ui/FormField";
import { toast } from "../../features/toast";
export function SaveForLaterDialog({ item, onClose, onSaved }) {
  const [lists, setLists] = useState([]),
    [listId, setListId] = useState(""),
    [busy, setBusy] = useState(false),
    [loading, setLoading] = useState(true),
    [saved, setSaved] = useState(false);
  useEffect(() => {
    let active = true;
    allApi.wishlists
      .list()
      .then(({ data }) => {
        if (active) {
          setLists(data || []);
          setListId(data?.[0]?.id || "");
        }
      })
      .catch(() => {})
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);
  return (
    <Modal
      title={"Save for later · " + item.productName}
      onClose={onClose}
      busy={busy}
    >
      {loading ? (
        <p role="status">Loading wishlists…</p>
      ) : (
        <form
          onSubmit={async (event) => {
            event.preventDefault();
            if (!listId || busy) return;
            setBusy(true);
            try {
              if (!saved) {
                await allApi.wishlists.add(listId, item.productId);
                setSaved(true);
              }
              const { data } = await allApi.cart.remove(item.productVariantId);
              onSaved(data);
              toast.success(
                "Product saved to your wishlist and removed from the cart.",
              );
              onClose();
            } catch {
              /* Keep the item in the cart if saving fails. */
            } finally {
              setBusy(false);
            }
          }}
        >
          {lists.length ? (
            <FormField label="Wishlist">
              <Select
                required
                value={listId}
                disabled={busy || saved}
                onChange={(event) => setListId(event.target.value)}
                options={lists.map((list) => ({
                  value: list.id,
                  label: list.name,
                }))}
              />
            </FormField>
          ) : (
            <p>
              Create a wishlist from Saved items, then return here to save this
              product.
            </p>
          )}
          {saved && (
            <p>The product is saved. Retry to remove its remaining cart row.</p>
          )}
          <div className="modal__actions">
            <button
              type="button"
              className="button button--secondary"
              disabled={busy}
              onClick={onClose}
            >
              Cancel
            </button>
            <button
              className="button button--primary"
              disabled={busy || !listId}
            >
              {busy ? "Saving…" : saved ? "Remove from cart" : "Save for later"}
            </button>
          </div>
        </form>
      )}
    </Modal>
  );
}
