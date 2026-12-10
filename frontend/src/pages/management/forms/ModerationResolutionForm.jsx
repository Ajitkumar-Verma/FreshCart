import { allApi } from "../../../apis/allApi";
import { Button } from "../../../components/ui/Button";
import { Select, TextInput } from "../../../components/ui/FormField";
export function ModerationResolutionForm({
  action,
  after,
  item,
  kind,
  resolution,
  setResolution,
  setStatus,
  status,
}) {
  return (
    <form
      className="workflow-actions"
      onSubmit={async (e) => {
        e.preventDefault();
        const body = {
          status: Number(status),
          resolution,
        };
        const call =
          kind === "disputes"
            ? () => allApi.moderation.resolveDispute(item.id, body)
            : () => allApi.moderation.resolveReview(item.id, body);
        const ok = await action.run(call, "Review completed.");
        if (ok) after();
      }}
    >
      <Select
        value={status}
        onChange={(e) => setStatus(e.target.value)}
        options={
          kind === "disputes"
            ? [
                {
                  value: 2,
                  label: "Resolve",
                },
                {
                  value: 3,
                  label: "Reject",
                },
                {
                  value: 1,
                  label: "Under review",
                },
              ]
            : [
                {
                  value: 1,
                  label: "Resolve",
                },
                {
                  value: 2,
                  label: "Dismiss",
                },
              ]
        }
      />
      <TextInput
        placeholder="Resolution"
        required
        value={resolution}
        onChange={(e) => setResolution(e.target.value)}
      />
      <Button type="submit">Save resolution</Button>
    </form>
  );
}
