import { EntityRows } from "../../components/ui/EntityRows";
import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { Card } from "../../components/ui/Card";
import { useAction } from "../../hooks/useAction";
import { RefundActions } from "./RefundActions";
import { ModerationActions } from "./ModerationActions";
import { ReviewVisibilityPanel } from "./ReviewVisibilityPanel";
export function AdminQueue({ kind }) {
  const action = useAction();
  const [items, setItems] = useState([]);
  const loader =
    kind === "refunds"
      ? allApi.moderation.pendingRefunds
      : kind === "disputes"
        ? allApi.moderation.pendingDisputes
        : allApi.moderation.pendingReviews;
  const load = async () => {
    try {
      const result = await loader();
      setItems(result.data || []);
    } catch (e) {
      action.setError(e.message);
    }
  };
  useEffect(() => {
    load();
  }, [kind]);
  return (
    <div className="management-panel">
      <h3>
        {kind === "refunds"
          ? "Refund settlement"
          : kind === "disputes"
            ? "Dispute resolution"
            : "Review report moderation"}
      </h3>
      {kind === "reviews" && <ReviewVisibilityPanel />}
      <EntityRows
        title={
          kind === "refunds"
            ? "Pending refunds"
            : kind === "disputes"
              ? "Pending disputes"
              : "Review reports"
        }
        items={items}
        label={(item) => item.reason || item.message || "Order request"}
        detail={(item) =>
          item.createdOn ? new Date(item.createdOn).toLocaleString() : "Pending"
        }
        extra={(item) =>
          kind === "refunds" ? (
            <RefundActions item={item} after={load} action={action} />
          ) : (
            <ModerationActions
              kind={kind}
              item={item}
              after={load}
              action={action}
            />
          )
        }
      />
      {!items.length && <p className="muted">No pending items.</p>}
      {action.alert}
    </div>
  );
}
