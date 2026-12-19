import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { EntityManager } from "../../components/operations/EntityManager";
import { ModerationResolutionForm } from "../../forms/ModerationResolutionForm";
import { RefundSettlementForm } from "../../forms/RefundSettlementForm";
import { translate } from "../../translations";
import { dateTime, money } from "../../utils/format";

const loaders = {
  refunds: () => allApi.moderation.pendingRefunds(),
  disputes: () => allApi.moderation.pendingDisputes(),
  reviews: () => allApi.moderation.pendingReviews(),
};

/** Pending refunds, disputes or reported reviews (`kind`) waiting for an administrator decision. */
export function AdminQueue({ kind }) {
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const load = async () => {
    setLoading(true);
    try {
      setItems((await loaders[kind]()).data || []);
    } catch {
      setItems([]);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    setItems([]);
    load();
  }, [kind]);
  const refunds = kind === "refunds";
  const summary = (item) => item.reason || item.message || item.comment || translate("mgmt.queue.request");
  return (
    <EntityManager
      title={translate("mgmt.queue." + kind)}
      entity={translate("mgmt.queue.entity")}
      items={items}
      loading={loading}
      emptyHint={translate("mgmt.queue.none")}
      label={summary}
      columns={[
        { key: "order", label: translate("mgmt.queue.order"), value: (item) => item.orderNumber },
        { key: "summary", label: translate(refunds ? "mgmt.queue.reason" : "mgmt.queue.details"), value: summary },
        ...(refunds
          ? [{ key: "amount", label: translate("mgmt.queue.amount"), value: (item) => (item.amount != null ? money(item.amount, item.currencyCode) : "") }]
          : []),
        { key: "created", label: translate("mgmt.queue.created"), value: (item) => (item.createdOn ? dateTime(item.createdOn) : "") },
      ]}
      detailFields={[
        { label: "Order", value: (item) => item.orderNumber },
        { label: "Reason", value: summary },
        { label: "Amount", value: (item) => (item.amount != null ? money(item.amount, item.currencyCode) : null) },
        { label: "Created", value: (item) => (item.createdOn ? dateTime(item.createdOn) : null) },
      ]}
      rowForms={[
        {
          label: translate(refunds ? "mgmt.queue.settle" : "mgmt.queue.resolveAction"),
          title: () => translate(refunds ? "mgmt.queue.settleTitle" : "mgmt.queue.resolveTitle"),
          render: (item, done, close) =>
            refunds ? (
              <RefundSettlementForm item={item} onSaved={done} onCancel={close} />
            ) : (
              <ModerationResolutionForm kind={kind} item={item} onSaved={done} onCancel={close} />
            ),
        },
      ]}
      onChanged={load}
    />
  );
}
