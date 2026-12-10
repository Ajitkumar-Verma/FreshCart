import { allApi } from "../../../apis/allApi";
import { Button } from "../../../components/ui/Button";
import { FormField, TextInput } from "../../../components/ui/FormField";
import { initial } from ".././managementDefaults";
export function DeliverySlotForm({
  action,
  branchId,
  loadBranch,
  setSlot,
  setSlotId,
  shopId,
  slot,
  slotId,
}) {
  return (
    <form
      className="form-card"
      onSubmit={async (e) => {
        e.preventDefault();
        if (!shopId || !branchId) {
          action.setError(
            "Choose a shop and branch before saving delivery settings.",
          );
          return;
        }
        const body = {
          ...slot,
          startsAt:
            slot.startsAt.length === 5 ? `${slot.startsAt}:00` : slot.startsAt,
          endsAt: slot.endsAt.length === 5 ? `${slot.endsAt}:00` : slot.endsAt,
          capacity: Number(slot.capacity),
        };
        const ok = await action.run(
          () =>
            slotId
              ? allApi.delivery.updateSlot(shopId, branchId, slotId, body)
              : allApi.delivery.createSlot(shopId, branchId, body),
          slotId ? "Slot saved." : "Time window created.",
        );
        if (ok) {
          setSlot(initial.slot);
          setSlotId("");
          loadBranch();
        }
      }}
    >
      <h3>{slotId ? "Edit time window" : "Add delivery time window"}</h3>
      <FormField label="Starts at">
        <TextInput
          type="time"
          required
          value={slot.startsAt}
          onChange={(e) =>
            setSlot({
              ...slot,
              startsAt: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="Ends at">
        <TextInput
          type="time"
          required
          value={slot.endsAt}
          onChange={(e) =>
            setSlot({
              ...slot,
              endsAt: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="Capacity">
        <TextInput
          type="number"
          min="1"
          required
          value={slot.capacity}
          onChange={(e) =>
            setSlot({
              ...slot,
              capacity: e.target.value,
            })
          }
        />
      </FormField>
      <Button type="submit" disabled={!shopId || !branchId}>
        Save time window
      </Button>
    </form>
  );
}
