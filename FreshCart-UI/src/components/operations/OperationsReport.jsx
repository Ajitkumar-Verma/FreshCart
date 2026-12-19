import { useEffect, useState } from "react";
import { operationsApi } from "../../api/operationsApi";
import { formatLocale, translate } from "../../translations";
import { dateTime, downloadBlob, money } from "../../utils/format";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { DataTable } from "../DataTable";
import { Skeleton } from "../Skeleton";
import { KpiCard } from "./KpiCard";

const minutes = (value) =>
  value == null
    ? translate("mgmt.ops.noTimed")
    : translate("mgmt.ops.minutes", { value: Number(value).toLocaleString(formatLocale(), { maximumFractionDigits: 1 }) });

/** Operational metrics, money by currency and delivery-slot usage for a shop (or the platform) and a date range. */
export function OperationsReport({ shopId, from, to }) {
  const [report, setReport] = useState(null);
  const [busy, setBusy] = useState(false);
  const [exporting, setExporting] = useState(false);
  const [error, setError] = useState("");
  useEffect(() => {
    let active = true;
    setReport(null);
    setError("");
    setBusy(true);
    operationsApi
      .report(shopId, from, to)
      .then((result) => active && setReport(result.data))
      .catch((exception) => active && setError(exception.message))
      .finally(() => active && setBusy(false));
    return () => {
      active = false;
    };
  }, [shopId, from, to]);
  const exportReport = async () => {
    setExporting(true);
    setError("");
    try {
      downloadBlob(await operationsApi.export(shopId, from, to), `freshcart-operations-${from}-${to}.csv`);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setExporting(false);
    }
  };
  const m = report?.metrics;
  return (
    <section className="mgmt-stack">
      <div className="mgmt-page-header">
        <h2>{translate("mgmt.ops.title")}</h2>
        <Button variant="secondary" icon="download" loading={exporting} disabled={busy || !report} onClick={exportReport}>
          {translate("mgmt.ops.export")}
        </Button>
      </div>
      {error && <Alert type="error">{error}</Alert>}
      {busy && <Skeleton height={96} />}
      {report && (
        <>
          <p className="muted">{translate("mgmt.ops.cohort", { from, to, date: dateTime(report.generatedAtUtc) })}</p>
          <div className="kpi-grid">
            {[
              ["package", translate("mgmt.ops.shipments"), m.shipments],
              ["alert", translate("mgmt.ops.cancelled"), m.cancelled],
              ["truck", translate("mgmt.ops.delivered"), m.delivered],
              ["clock", translate("mgmt.ops.avgFulfilment"), minutes(m.averageFulfilmentMinutes)],
              ["refresh", translate("mgmt.ops.proposals"), m.substitutions],
              ["success", translate("mgmt.ops.approved"), m.approvedSubstitutions],
              ["info", translate("mgmt.ops.cases"), m.supportCases],
              ["clock", translate("mgmt.ops.avgReply"), minutes(m.averageFirstResponseMinutes)],
              ["inbox", translate("mgmt.ops.stockouts"), m.currentStockouts],
            ].map(([icon, label, value]) => (
              <KpiCard key={label} icon={icon} label={label} value={value} />
            ))}
          </div>
          <p className="muted">{translate("mgmt.ops.notes", { timed: m.timedDeliveries, answered: m.answeredCases })}</p>
          <h3>{translate("mgmt.ops.money")}</h3>
          <p className="muted">
            {translate("mgmt.ops.moneyNote")} {translate(report.platformScope ? "mgmt.ops.allRefunds" : "mgmt.ops.shopRefunds")}
          </p>
          <DataTable
            title={translate("mgmt.ops.moneyTable")}
            items={report.money}
            getKey={(item) => item.currencyCode}
            emptyHint={translate("mgmt.ops.moneyNone")}
            columns={[
              { key: "currency", label: translate("mgmt.variants.currency"), value: (item) => item.currencyCode },
              ...(report.platformScope
                ? [{ key: "collected", label: translate("mgmt.ops.collected"), value: (item) => item.collected, render: (item) => money(item.collected, item.currencyCode) }]
                : []),
              {
                key: "refunded",
                label: translate(report.platformScope ? "mgmt.ops.completedRefunds" : "mgmt.ops.linkedRefunds"),
                value: (item) => item.completedRefunds,
                render: (item) => money(item.completedRefunds, item.currencyCode),
              },
              { key: "count", label: translate("mgmt.ops.refundCount"), value: (item) => item.refundCount },
            ]}
          />
          <h3>{translate("mgmt.ops.slots")}</h3>
          <p className="muted">{translate("mgmt.ops.slotsNote")}</p>
          {report.slotsTruncated && <p role="status">{translate("mgmt.ops.truncated")}</p>}
          <DataTable
            title={translate("mgmt.ops.windows")}
            items={report.slots}
            getKey={(item) => item.shopName + item.branchName + item.startsAt + item.endsAt}
            emptyHint={translate("mgmt.slots.none")}
            columns={[
              { key: "shop", label: translate("mgmt.scope.shop"), value: (item) => item.shopName },
              { key: "branch", label: translate("mgmt.scope.branch"), value: (item) => item.branchName },
              { key: "time", label: translate("mgmt.ops.window"), value: (item) => item.startsAt.slice(0, 5) + "–" + item.endsAt.slice(0, 5) },
              { key: "capacity", label: translate("mgmt.ops.dailyCapacity"), value: (item) => item.currentDailyCapacity },
              { key: "bookings", label: translate("mgmt.ops.bookings"), value: (item) => item.bookings },
              { key: "peak", label: translate("mgmt.ops.peak"), value: (item) => item.peakDailyBookings },
              { key: "usage", label: translate("mgmt.ops.usage"), value: (item) => item.referenceUsagePercent + "%" },
            ]}
          />
        </>
      )}
    </section>
  );
}
