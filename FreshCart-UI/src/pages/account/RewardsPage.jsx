import { useState } from "react";
import { AccountPageLayout } from "../../components/account/AccountPageLayout";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { DataTable } from "../../components/DataTable";
import { FilterPanel } from "../../components/FilterPanel";
import { FormField, Select } from "../../components/FormField";
import { Icon } from "../../components/Icon";
import { Skeleton } from "../../components/Skeleton";
import { routes } from "../../config/routes";
import { useListQuery } from "../../hooks/useListQuery";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";
import { dateTime } from "../../utils/format";

/** Display-only milestones based on points earned in the activity shown; they never change the balance. */
const levels = [
  { key: "seed", from: 0 },
  { key: "sprout", from: 200 },
  { key: "harvest", from: 1000 },
  { key: "orchard", from: 3000 },
];

export function RewardsPage({ onNavigate }) {
  const [type, setType] = useState("");
  const resource = useResource("/api/loyalty", { errorPage: true });
  const history = useListQuery("/api/loyalty/ledger/page", { filters: { type }, sort: "createdOn", direction: "desc" });
  const wallet = resource.data;
  const entries = wallet?.entries || [];
  const earned = entries.filter((entry) => entry.points > 0).reduce((sum, entry) => sum + entry.points, 0);
  const used = Math.abs(entries.filter((entry) => entry.points < 0).reduce((sum, entry) => sum + entry.points, 0));
  const index = levels.reduce((found, level, position) => (earned >= level.from ? position : found), 0);
  const next = levels[index + 1];
  const progress = next ? Math.min(100, Math.round(((earned - levels[index].from) / (next.from - levels[index].from)) * 100)) : 100;

  return (
    <AccountPageLayout
      eyebrow={translate("acct.profile.eyebrow")}
      title={translate("acct.rewards.title")}
      subtitle={translate("acct.rewards.subtitle")}
      actions={
        <Button variant="secondary" icon="refresh" loading={(resource.loading && Boolean(wallet)) || history.loading} onClick={() => { resource.refresh(); history.reload(); }}>
          {translate("acct.rewards.refresh")}
        </Button>
      }
    >
      {!wallet && <Skeleton height={200} radius="26px" />}
      {wallet && (
        <section className="acct-rewards" aria-label={translate("acct.rewards.title")}>
          <div className="acct-rewards__balance">
            <span className="acct-rewards__icon"><Icon name="gift" size={26} /></span>
            <p className="eyebrow">{translate("acct.rewards.available")}</p>
            <strong className="acct-rewards__points">{wallet.availablePoints}</strong>
            <span>{translate("acct.rewards.points")}</span>
          </div>
          <div className="acct-rewards__level">
            <div className="acct-rewards__badge">
              <Icon name="leaf" size={20} /> {translate("acct.level." + levels[index].key)}
            </div>
            <div className="acct-progress" role="progressbar" aria-valuemin={0} aria-valuemax={100} aria-valuenow={progress} aria-label={translate("acct.rewards.progress")}>
              <span style={{ width: progress + "%" }} />
            </div>
            <p className="muted">
              {next
                ? translate("acct.rewards.toNext", { points: next.from - earned, level: translate("acct.level." + next.key) })
                : translate("acct.rewards.topLevel")}
            </p>
          </div>
          <dl className="acct-rewards__stats">
            <div><dt>{translate("acct.rewards.earned")}</dt><dd>+{earned}</dd></div>
            <div><dt>{translate("acct.rewards.used")}</dt><dd>−{used}</dd></div>
            <div><dt>{translate("acct.rewards.balance")}</dt><dd>{wallet.balance}</dd></div>
          </dl>
        </section>
      )}

      {wallet && (
        <section className="card acct-panel">
          <h2>{translate("acct.rewards.howTitle")}</h2>
          <p>{translate("acct.rewards.how", { spend: wallet.spendPerPoint || 100, percent: wallet.redemptionPercent || 10 })}</p>
          <p className="muted">{translate("acct.rewards.rules")}</p>
          {wallet.balance < 0 && <Alert type="warning">{translate("acct.rewards.negative", { balance: wallet.balance })}</Alert>}
        </section>
      )}

      <DataTable
        title={translate("acct.rewards.history")}
        items={history.items}
        server={history.server}
        emptyHint={translate("acct.rewards.empty")}
        filters={
          <FilterPanel count={type ? 1 : 0}>
            <FormField label={translate("acct.rewards.type")}>
              <Select
                value={type}
                placeholder={translate("acct.rewards.typeAll")}
                onChange={(event) => setType(event.target.value)}
                options={[
                  { value: "earned", label: translate("acct.rewards.typeEarned") },
                  { value: "used", label: translate("acct.rewards.typeUsed") },
                ]}
              />
            </FormField>
          </FilterPanel>
        }
        columns={[
          { key: "date", sortKey: "createdOn", label: translate("acct.rewards.date"), value: (item) => dateTime(item.createdOn) },
          {
            key: "order",
            sortKey: "order",
            label: translate("acct.rewards.order"),
            value: (item) => item.orderNumber,
            render: (item) => (
              <button type="button" className="text-button" onClick={() => onNavigate(routes.orderDetailPrefix + item.orderId)}>
                {item.orderNumber}
              </button>
            ),
          },
          { key: "description", label: translate("acct.rewards.activity"), value: (item) => item.description },
          {
            key: "points",
            sortKey: "points",
            label: translate("acct.rewards.points"),
            value: (item) => item.points,
            render: (item) => (
              <strong className={item.points > 0 ? "acct-points acct-points--plus" : "acct-points"}>
                {item.points > 0 ? "+" : ""}
                {item.points}
              </strong>
            ),
          },
        ]}
      />
      <p className="muted">{translate("acct.rewards.footnote")}</p>
    </AccountPageLayout>
  );
}
