import { ModerationResolutionForm } from "./forms/ModerationResolutionForm";
import { useState } from "react";
import { FormDialog } from "../../components/ui/FormDialog";
export function ModerationActions({ kind, item, after, action }) {
  const [resolution, setResolution] = useState("");
  const [status, setStatus] = useState(kind === "disputes" ? "2" : "1");
  return (
    <FormDialog
      title="Resolution"
      revision={action.revision}
      busy={action.busy}
    >
      <ModerationResolutionForm
        action={action}
        after={after}
        item={item}
        kind={kind}
        resolution={resolution}
        setResolution={setResolution}
        setStatus={setStatus}
        status={status}
      />
    </FormDialog>
  );
}
