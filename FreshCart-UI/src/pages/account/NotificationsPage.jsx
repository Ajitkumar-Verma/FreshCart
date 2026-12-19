import { useMemo, useRef, useState } from "react";
import { allApi } from "../../api/allApi";
import { AccountPageLayout } from "../../components/account/AccountPageLayout";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { ConfirmDialog } from "../../components/ConfirmDialog";
import { EmptyState } from "../../components/EmptyState";
import { DatePicker, FormField, Select } from "../../components/FormField";
import { FilterPanel } from "../../components/FilterPanel";
import { NotificationCard } from "../../components/notifications/NotificationCard";
import { Skeleton } from "../../components/Skeleton";
import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { toast } from "../../utils/toast";

const dayStart = (value) => {
  const date = new Date(value);
  return new Date(date.getFullYear(), date.getMonth(), date.getDate()).getTime();
};
const asUtc = (value) => (/T/.test(value) && !/(Z|[+-]\d{2}:\d{2})$/.test(value) ? value + "Z" : value);

function groupKey(value) {
  const days = Math.round((dayStart(new Date()) - dayStart(asUtc(value))) / 86400000);
  if (days <= 0) return "today";
  if (days === 1) return "yesterday";
  if (days < 7) return "week";
  return "older";
}

export function NotificationsPage({ notifications, onNavigate }) {
  const [busy, setBusy] = useState(""),
    [deleting, setDeleting] = useState(null),
    [tab, setTab] = useState("all"),
    [kind, setKind] = useState(""),
    [since, setSince] = useState("");
  const pending = useRef(false);

  const act = async (item) => {
    if (item.readAt) return true;
    if (pending.current) return false;
    pending.current = true;
    setBusy(item.id);
    try {
      await notifications.markRead(item.id);
      return true;
    } catch {
      return false;
    } finally {
      pending.current = false;
      setBusy("");
    }
  };
  const markAll = async () => {
    const unread = notifications.items.filter((item) => !item.readAt);
    if (!unread.length || pending.current) return;
    pending.current = true;
    setBusy("all");
    try {
      await Promise.all(unread.map((item) => notifications.markRead(item.id)));
      toast.success(translate("acct.notes.allRead"));
    } catch {
      /* The shared toast reports the failure. */
    } finally {
      pending.current = false;
      setBusy("");
    }
  };

  const visible = useMemo(
    () =>
      notifications.items.filter(
        (item) =>
          (tab === "all" || !item.readAt) &&
          (!kind || (kind === "product") === Boolean(item.productId)) &&
          (!since || dayStart(asUtc(item.createdOn)) >= dayStart(since + "T00:00:00")),
      ),
    [notifications.items, tab, kind, since],
  );
  const groups = ["today", "yesterday", "week", "older"]
    .map((key) => [key, visible.filter((item) => groupKey(item.createdOn) === key)])
    .filter(([, items]) => items.length);
  const filterCount = (kind ? 1 : 0) + (since ? 1 : 0);
  const first = notifications.loading && !notifications.items.length;

  return (
    <AccountPageLayout
      eyebrow={translate("acct.notes.eyebrow")}
      title={translate("nav.notifications")}
      subtitle={translate("nav.unread", { count: notifications.unread })}
      actions={
        <>
          <Button variant="secondary" icon="refresh" loading={notifications.loading && !first} disabled={Boolean(busy)} onClick={notifications.refresh}>
            {translate("acct.notes.refresh")}
          </Button>
          <Button icon="check" loading={busy === "all"} disabled={!notifications.unread || Boolean(busy)} onClick={markAll}>
            {translate("nav.markRead")}
          </Button>
        </>
      }
    >
      <div className="acct-toolbar">
        <div className="tabs" role="tablist" aria-label={translate("acct.notes.show")}>
          {[["all", "acct.notes.all"], ["unread", "acct.notes.unreadOnly"]].map(([key, label]) => (
            <button key={key} type="button" role="tab" aria-selected={tab === key} className={tab === key ? "tab--active" : ""} onClick={() => setTab(key)}>
              {translate(label)}
            </button>
          ))}
        </div>
        <FilterPanel count={filterCount}>
          <FormField label={translate("acct.notes.type")}>
            <Select
              value={kind}
              placeholder={translate("acct.notes.allTypes")}
              onChange={(event) => setKind(event.target.value)}
              options={[
                { value: "order", label: translate("acct.notes.typeOrder") },
                { value: "product", label: translate("acct.notes.typeProduct") },
              ]}
            />
          </FormField>
          <FormField label={translate("acct.notes.since")}>
            <DatePicker value={since} onChange={(event) => setSince(event.target.value)} />
          </FormField>
          <Button variant="secondary" disabled={!filterCount} onClick={() => { setKind(""); setSince(""); }}>
            {translate("filter.reset")}
          </Button>
        </FilterPanel>
      </div>

      {notifications.error && <Alert type="error">{notifications.error}</Alert>}
      {first && <Skeleton height={120} radius="18px" />}
      {!first && !visible.length && (
        <EmptyState
          icon="bell"
          title={notifications.items.length ? translate("table.noMatches") : translate("common.noData")}
          hint={notifications.items.length ? undefined : translate("acct.notes.empty")}
        />
      )}
      {groups.map(([key, items]) => (
        <section className="acct-timeline" key={key} aria-labelledby={"acct-group-" + key}>
          <h2 id={"acct-group-" + key}>{translate("acct.notes.group." + key)}</h2>
          <ol>
            {items.map((item) => (
              <NotificationCard
                key={item.id}
                item={item}
                disabled={Boolean(busy)}
                updating={busy === item.id}
                onRead={act}
                onOpen={async (entry) => {
                  if (await act(entry))
                    onNavigate(entry.productId ? routes.productPagePrefix + entry.productId : routes.orders);
                }}
                onDelete={setDeleting}
              />
            ))}
          </ol>
        </section>
      ))}

      {deleting && (
        <ConfirmDialog
          title={translate("acct.notes.deleteTitle")}
          message={translate("acct.notes.deleteConfirm")}
          confirmLabel={translate("acct.delete")}
          onClose={() => setDeleting(null)}
          onConfirm={async () => {
            await allApi.notifications.remove(deleting.id);
            await notifications.refresh();
          }}
        />
      )}
    </AccountPageLayout>
  );
}
