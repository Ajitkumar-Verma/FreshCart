import { useState } from "react";
import { allApi } from "../../apis/allApi";
import { FormField, Select, TextInput } from "../ui/FormField";
import { toast } from "../../features/toast";
export function OrderReviews({ order }) {
  const [forms, setForms] = useState({}),
    [busy, setBusy] = useState("");
  return (
    <div>
      {order.shopOrders
        .flatMap((shop) => shop.items)
        .filter((item) => item.productId)
        .map((item) => (
          <form
            className="form-card"
            key={item.id}
            onSubmit={async (event) => {
              event.preventDefault();
              setBusy(item.id);
              try {
                await allApi.reviews.save(item.productId, item.id, {
                  rating: Number(forms[item.id]?.rating || 5),
                  comment: forms[item.id]?.comment || null,
                });
                toast.success("Review saved.");
              } catch {
                /* API errors are reported centrally. */
              } finally {
                setBusy("");
              }
            }}
          >
            <h3>{item.productName}</h3>
            <FormField label="Rating">
              <Select
                required
                value={forms[item.id]?.rating || "5"}
                onChange={(event) =>
                  setForms({
                    ...forms,
                    [item.id]: {
                      ...forms[item.id],
                      rating: event.target.value,
                    },
                  })
                }
                options={[1, 2, 3, 4, 5].map((value) => ({
                  value,
                  label: value + " stars",
                }))}
              />
            </FormField>
            <FormField label="Your review">
              <TextInput
                maxLength={1000}
                value={forms[item.id]?.comment || ""}
                onChange={(event) =>
                  setForms({
                    ...forms,
                    [item.id]: {
                      ...forms[item.id],
                      comment: event.target.value,
                    },
                  })
                }
              />
            </FormField>
            <button className="button button--primary" disabled={Boolean(busy)}>
              {busy === item.id ? "Saving…" : "Save review"}
            </button>
          </form>
        ))}
    </div>
  );
}
