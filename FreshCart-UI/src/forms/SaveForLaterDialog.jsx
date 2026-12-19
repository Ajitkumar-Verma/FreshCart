import { useEffect, useState } from "react";
import { allApi } from "../api/allApi";
import { Button } from "../components/Button";
import { EmptyState } from "../components/EmptyState";
import { FormField, Select } from "../components/FormField";
import { Modal } from "../components/Modal";
import { Skeleton } from "../components/Skeleton";
import { ValidatedForm } from "../components/ValidatedForm";
import { routes } from "../config/routes";
import { useAction } from "../hooks/useAction";
import { translate } from "../translations/index.js";

export function SaveForLaterDialog({ item, onClose, onSaved, onNavigate }) {
  const action = useAction();
  const [lists, setLists] = useState([]),
    [listId, setListId] = useState(""),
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
  const submit = async (event) => {
    event.preventDefault();
    if (!listId || action.busy) return;
    // Keep the item in the cart if saving fails; the wishlist add is not repeated on retry.
    const done = await action.run(async () => {
      if (!saved) {
        await allApi.wishlists.add(listId, item.productId);
        setSaved(true);
      }
      const { data } = await allApi.cart.remove(item.productVariantId);
      onSaved(data);
    }, translate("store.save.movedToWishlist"));
    if (done) onClose();
  };
  return (
    <Modal
      title={translate("store.save.laterTitle", { name: item.productName })}
      size="sm"
      onClose={onClose}
      busy={action.busy}
    >
      {loading ? (
        <div role="status" aria-busy="true">
          <Skeleton height={44} radius="var(--radius-md)" />
        </div>
      ) : lists.length ? (
        <ValidatedForm errors={action.fieldErrors} onSubmit={submit}>
          <FormField label={translate("store.save.wishlist")}>
            <Select
              name="wishlistId"
              required
              value={listId}
              disabled={action.busy || saved}
              onChange={(event) => setListId(event.target.value)}
              options={lists.map((list) => ({ value: list.id, label: list.name }))}
            />
          </FormField>
          {saved && <p className="muted">{translate("store.save.retry")}</p>}
          <div className="modal__actions">
            <Button variant="secondary" disabled={action.busy} onClick={onClose}>
              {translate("common.cancel")}
            </Button>
            <Button type="submit" loading={action.busy} disabled={!listId}>
              {translate(saved ? "store.save.removeFromCart" : "store.save.later")}
            </Button>
          </div>
        </ValidatedForm>
      ) : (
        <EmptyState icon="heart" hint={translate("store.save.noLists")}>
          {onNavigate && <Button onClick={() => onNavigate(routes.wishlists)}>{translate("store.save.manage")}</Button>}
        </EmptyState>
      )}
    </Modal>
  );
}
