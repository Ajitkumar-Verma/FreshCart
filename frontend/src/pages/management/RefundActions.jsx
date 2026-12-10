import { RefundSettlementForm } from "./forms/RefundSettlementForm";
import { useState } from "react";
import { FormDialog } from "../../components/ui/FormDialog";
export function RefundActions({ item, after, action }) {
  const [status, setStatus] = useState("1");
  const [reference, setReference] = useState("");
  return (
    <FormDialog
      title="Refund settlement"
      revision={action.revision}
      busy={action.busy}
    >
      <RefundSettlementForm
        action={action}
        after={after}
        item={item}
        reference={reference}
        setReference={setReference}
        setStatus={setStatus}
        status={status}
      />
    </FormDialog>
  );
}
