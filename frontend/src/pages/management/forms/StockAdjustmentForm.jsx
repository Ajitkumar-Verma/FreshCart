import { allApi } from "../../../apis/allApi";
import { Button } from "../../../components/ui/Button";
import { TextInput } from "../../../components/ui/FormField";
export function StockAdjustmentForm({
  action,
  adjustments,
  item,
  load,
  setAdjustments,
  shopId,
}) {
  return (
    <form
      className="inline-adjust"
      onSubmit={async (e) => {
        e.preventDefault();
        const value = adjustments[item.id] || {};
        const ok = await action.run(
          () =>
            allApi.inventory.adjust(shopId, item.id, {
              quantity: Number(value.quantity),
              reason: value.reason || "Manual adjustment",
              notes: value.notes || null,
            }),
          "Stock adjusted.",
        );
        if (ok) {
          setAdjustments({
            ...adjustments,
            [item.id]: {
              ...value,
              quantity: "",
            },
          });
          load();
        }
      }}
    >
      <TextInput
        required
        type="number"
        step="any"
        aria-label="Adjustment quantity"
        placeholder="+/- qty"
        value={adjustments[item.id]?.quantity || ""}
        onChange={(e) =>
          setAdjustments({
            ...adjustments,
            [item.id]: {
              ...adjustments[item.id],
              quantity: e.target.value,
            },
          })
        }
      />
      <TextInput
        required
        maxLength={40}
        aria-label="Adjustment reason"
        placeholder="Reason"
        value={adjustments[item.id]?.reason || ""}
        onChange={(e) =>
          setAdjustments({
            ...adjustments,
            [item.id]: {
              ...adjustments[item.id],
              reason: e.target.value,
            },
          })
        }
      />
      <Button type="submit">Adjust</Button>
    </form>
  );
}
