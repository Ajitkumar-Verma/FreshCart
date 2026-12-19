import { useRef, useState } from "react";
import { allApi } from "../../api/allApi";
import { Button } from "../../components/Button";
import { StatusChip } from "../../components/StatusChip";
import { EntityManager } from "../../components/operations/EntityManager";
import { StatusFilter } from "../../components/operations/StatusFilter";
import { emailStateText } from "../../config/managementStates";
import { useAction } from "../../hooks/useAction";
import { translate } from "../../translations";
import { dateTime } from "../../utils/format";

const stateTone = ["warning", "info", "success", "danger"];

export function OrderEmailsPanel() {
  const action = useAction();
  const [status, setStatus] = useState("");
  const reload = useRef(null);
  const load = () => reload.current?.();
  const state = (item) => emailStateText(item.status);
  const retry = async (item) => {
    const ok = await action.run(() => allApi.orderEmails.retry(item.id), translate("mgmt.emails.queued"));
    if (ok) load();
  };
  return (
    <EntityManager
      title={translate("mgmt.emails.title")}
      entity={translate("mgmt.emails.entity")}
      pagedPath="/api/order-emails/page"
      pagedFilters={{ status }}
      reloadRef={reload}
      emptyHint={translate("mgmt.emails.none")}
      label={(item) => item.title}
      toolbar={
        <Button variant="secondary" icon="refresh" onClick={load}>
          {translate("mgmt.common.refresh")}
        </Button>
      }
      filters={
        <StatusFilter value={status} onChange={setStatus} options={[0, 1, 2, 3].map((index) => ({ value: String(index), label: emailStateText(index) }))} />
      }
      columns={[
        { key: "title", sortKey: "subject", label: translate("mgmt.emails.subject"), value: (item) => item.title },
        { key: "recipient", sortKey: "recipient", label: translate("mgmt.emails.recipient"), value: (item) => item.recipient },
        { key: "created", sortKey: "createdOn", label: translate("mgmt.queue.created"), value: (item) => dateTime(item.createdOn) },
        {
          key: "status",
          sortKey: "status",
          label: translate("mgmt.common.statusFilter"),
          value: state,
          render: (item) => <StatusChip tone={stateTone[item.status] || "neutral"}>{state(item)}</StatusChip>,
        },
      ]}
      detailFields={[
        { label: "Subject", value: (item) => item.title },
        { label: "Email", value: (item) => item.recipient },
        { label: "Status", value: state },
        { label: "Description", value: (item) => item.message },
        { label: "Attempts", value: (item) => item.attempts },
        { label: "Sent", value: (item) => (item.sentAt ? dateTime(item.sentAt) : null) },
      ]}
      rowActions={(item) => [
        { label: translate("mgmt.emails.retry"), hidden: item.status !== 3, disabled: action.busy, onClick: () => retry(item) },
      ]}
    />
  );
}
