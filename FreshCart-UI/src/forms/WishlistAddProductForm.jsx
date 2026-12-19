import { useState } from "react";
import { allApi } from "../api/allApi";
import { FormField, Select } from "../components/FormField";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { useResource } from "../hooks/useResource";
import { translate } from "../translations";
import { toast } from "../utils/toast";

/** Pick a catalogue product and save it to a wishlist. */
export function WishlistAddProductForm({ wishlistId, onSaved, onCancel }) {
  const products = useResource("/api/products", { errorPage: false });
  const [selected, setSelected] = useState("");
  const action = useFormSubmit();
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        action.submit(async () => {
          await allApi.wishlists.add(wishlistId, selected);
          toast.success(translate("acct.wishlist.productSaved"));
          onSaved();
        });
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("acct.wishlist.product")}>
          <Select
            name="productId"
            required
            value={selected}
            onChange={(event) => setSelected(event.target.value)}
            placeholder={translate("acct.wishlist.chooseProduct")}
            options={(products.data || []).map((product) => ({
              value: product.productId,
              label: product.name + (product.shopName ? " · " + product.shopName : ""),
            }))}
          />
        </FormField>
      </fieldset>
      <ModalFormActions busy={action.busy} busyLabel={translate("acct.saving")} label={translate("acct.wishlist.saveProduct")} error={action.error || products.error?.message || ""} disabled={!selected} onCancel={onCancel} />
    </ValidatedForm>
  );
}
