import { useState } from "react";
import { allApi } from "../../api/allApi";
import { translate } from "../../translations";
import { toast } from "../../utils/toast";
import { Button } from "../Button";
import { EmptyState } from "../EmptyState";
import { FormField, Select, TextArea } from "../FormField";
import { ValidatedForm } from "../ValidatedForm";

/** One review form per purchased product; opened from the order page in a modal. */
export function OrderReviews({ order }) {
  const [forms, setForms] = useState({}),
    [busy, setBusy] = useState(""),
    [errors, setErrors] = useState({});
  const items = order.shopOrders.flatMap((shop) => shop.items).filter((item) => item.productId);
  const update = (id, patch) => setForms((current) => ({ ...current, [id]: { ...current[id], ...patch } }));
  if (!items.length) return <EmptyState icon="star" hint={translate("acct.review.none")} />;
  return (
    <div className="stack">
      {items.map((item) => (
        <ValidatedForm
          className="card ord-review"
          key={item.id}
          errors={errors[item.id] || {}}
          onSubmit={async (event) => {
            event.preventDefault();
            setBusy(item.id);
            setErrors({});
            try {
              await allApi.reviews.save(item.productId, item.id, {
                rating: Number(forms[item.id]?.rating || 5),
                comment: forms[item.id]?.comment || null,
              });
              toast.success(translate("acct.review.saved"));
            } catch (exception) {
              setErrors({ [item.id]: exception.fieldErrors || {} });
            } finally {
              setBusy("");
            }
          }}
        >
          <h3>{item.productName}</h3>
          <FormField label={translate("acct.review.rating")}>
            <Select
              name="rating"
              required
              value={forms[item.id]?.rating || "5"}
              onChange={(event) => update(item.id, { rating: event.target.value })}
              options={[5, 4, 3, 2, 1].map((value) => ({ value, label: translate("acct.review.stars", { count: value }) }))}
            />
          </FormField>
          <FormField label={translate("acct.review.comment")}>
            <TextArea name="comment" maxLength={1000} value={forms[item.id]?.comment || ""} onChange={(event) => update(item.id, { comment: event.target.value })} />
          </FormField>
          <Button type="submit" loading={busy === item.id} disabled={Boolean(busy)}>{translate("acct.review.save")}</Button>
        </ValidatedForm>
      ))}
    </div>
  );
}
