import { useState } from "react";
import { allApi } from "../../api/allApi";
import { useAction } from "../../hooks/useAction";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";
import { Button } from "../Button";
import { EmptyState } from "../EmptyState";
import { FormField, Select } from "../FormField";
import { Modal } from "../Modal";
import { ValidatedForm } from "../ValidatedForm";

/** Choose a wishlist and save the product to it. */
export function SaveToWishlistDialog({ productId, productName, lists, onClose, onNavigate }) {
  const action = useAction();
  const [listId, setListId] = useState(lists[0]?.id || "");

  const save = async (event) => {
    event.preventDefault();
    if (await action.run(() => allApi.wishlists.add(listId, productId), translate("store.save.saved"))) onClose();
  };

  return (
    <Modal title={translate("store.save.title", { name: productName })} size="sm" onClose={onClose} busy={action.busy}>
      {lists.length ? (
        <ValidatedForm errors={action.fieldErrors} onSubmit={save}>
          <FormField label={translate("store.save.wishlist")}>
            <Select
              name="wishlistId"
              required
              value={listId}
              onChange={(event) => setListId(event.target.value)}
              options={lists.map((list) => ({ value: list.id, label: list.name }))}
            />
          </FormField>
          <div className="modal__actions">
            <Button variant="secondary" disabled={action.busy} onClick={onClose}>{translate("common.cancel")}</Button>
            <Button type="submit" loading={action.busy}>{translate("store.save.submit")}</Button>
          </div>
        </ValidatedForm>
      ) : (
        <EmptyState icon="heart" hint={translate("store.save.noLists")}>
          <Button onClick={() => onNavigate(routes.wishlists)}>{translate("store.save.manage")}</Button>
        </EmptyState>
      )}
    </Modal>
  );
}
