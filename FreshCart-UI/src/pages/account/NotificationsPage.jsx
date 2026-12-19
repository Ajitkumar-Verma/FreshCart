import { useRef, useState } from "react";
import { allApi } from "../../api/allApi";
import { AccountPageLayout } from "../../components/account/AccountPageLayout";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { CardListControls, CardListFooter } from "../../components/CardListControls";
import { ConfirmDialog } from "../../components/ConfirmDialog";
import { EmptyState } from "../../components/EmptyState";
import { DatePicker, FormField, Select } from "../../components/FormField";
import { FilterPanel } from "../../components/FilterPanel";
import { NotificationCard } from "../../components/notifications/NotificationCard";
import { Skeleton } from "../../components/Skeleton";
import { routes } from "../../config/routes";
import { useListQuery } from "../../hooks/useListQuery";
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
  const list = useListQuery("/api/notifications/page", {
    filters: { unread: tab === "unread" ? true : "", kind, since },
    sort: "createdOn",
    direction: "desc",
    errorPage: false,
  });
  const reload = () => {
    notifications.refresh();
    list.reload();
  };

  const act = async (item) => {
    if (item.readAt) return true;
    if (pending.current) return false;
    pending.current = true;
    setBusy(item.id);
    try {
      await notifications.markRead(item.id);
      list.reload();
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
      list.reload();
    } catch {
      /* The shared toast reports the failure. */
    } finally {
      pending.current = false;
      setBusy("");
    }
  };

  // The timeline groups apply to the default date order; other sort orders show one flat list.
  const grouped = list.sort === "createdOn";
  const groups = grouped
    ? ["today", "yesterday", "week", "older"]
        .map((key) => [key, list.items.filter((item) => groupKey(item.createdOn) === key)])
        .filter(([, items]) => items.length)
    : list.items.length
      ? [["all", list.items]]
      : [];
  const filterCount = (kind ? 1 : 0) + (since ? 1 : 0);
  const first = list.loading && !list.items.length && !list.error;
  const narrowed = Boolean(list.query || tab === "unread" || filterCount);

  return (
    <AccountPageLayout
      eyebrow={translate("acct.notes.eyebrow")}
      title={translate("nav.notifications")}
      subtitle={translate("nav.unread", { count: notifications.unread })}
      actions={
        <>
          <Button variant="secondary" icon="refresh" loading={list.loading && !first} disabled={Boolean(busy)} onClick={reload}>
            {translate("acct.notes.refresh")}
          </Button>
          <Button icon="check" loading={busy === "all"} disabled={!notifications.unread || Boolean(busy)} onClick={markAll}>
            {translate("nav.markRead")}
          </Button>
        </>
      }
    >
      <CardListControls
        list={list}
        title={translate("nav.notifications")}
        sorts={[
          { value: "createdOn", label: translate("acct.notes.sortDate") },
          { value: "title", label: translate("acct.notes.sortTitle") },
        ]}
      />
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

      {list.error && <Alert type="error">{list.error.message}</Alert>}
      {first && <Skeleton height={120} radius="18px" />}
      {!first && !list.error && !list.items.length && (
        <EmptyState
          icon="bell"
          title={narrowed ? translate("table.noMatches") : translate("common.noData")}
          hint={narrowed ? undefined : translate("acct.notes.empty")}
        />
      )}
      {groups.map(([key, items]) => (
        <section className="acct-timeline" key={key} aria-labelledby={grouped ? "acct-group-" + key : undefined}>
          {grouped && <h2 id={"acct-group-" + key}>{translate("acct.notes.group." + key)}</h2>}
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

      <CardListFooter list={list} />

      {deleting && (
        <ConfirmDialog
          title={translate("acct.notes.deleteTitle")}
          message={translate("acct.notes.deleteConfirm")}
          confirmLabel={translate("acct.delete")}
          onClose={() => setDeleting(null)}
          onConfirm={async () => {
            await allApi.notifications.remove(deleting.id);
            reload();
          }}
        />
      )}
    </AccountPageLayout>
  );
}
