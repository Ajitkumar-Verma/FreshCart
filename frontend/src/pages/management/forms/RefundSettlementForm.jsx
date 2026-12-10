import { allApi } from "../../../apis/allApi";
import { Button } from "../../../components/ui/Button";
import { Select, TextInput } from "../../../components/ui/FormField";
export function RefundSettlementForm({
  action,
  after,
  item,
  reference,
  setReference,
  setStatus,
  status,
}) {
  return (
    <form
      className="workflow-actions"
      onSubmit={async (e) => {
        e.preventDefault();
        const ok = await action.run(
          () =>
            allApi.moderation.settleRefund(item.id, {
              status: Number(status),
              gatewayReference: reference || null,
            }),
          "Refund updated.",
        );
        if (ok) after();
      }}
    >
      <Select
        value={status}
        onChange={(e) => setStatus(e.target.value)}
        options={[
          {
            value: 1,
            label: "Mark completed",
          },
          {
            value: 2,
            label: "Reject",
          },
        ]}
      />
      <TextInput
        placeholder="Gateway reference"
        value={reference}
        onChange={(e) => setReference(e.target.value)}
      />
      <Button type="submit">Save settlement</Button>
    </form>
  );
}
