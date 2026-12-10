import { useEffect, useState } from "react";
import { operationsApi } from "../../apis/operationsApi";
import { Button } from "../ui/Button";
import { DataGrid } from "../ui/DataGrid";
import { dateTime, downloadBlob, money } from "../../utils/format";
const minutes = (value) =>
  value == null
    ? "No timed records"
    : Number(value).toLocaleString(undefined, { maximumFractionDigits: 1 }) +
      " min";
export function OperationsReport({ shopId, from, to }) {
  const [report, setReport] = useState(null),
    [busy, setBusy] = useState(false),
    [exporting, setExporting] = useState(false),
    [error, setError] = useState("");
  useEffect(() => {
    let active = true;
    setReport(null);
    setError("");
    setBusy(true);
    operationsApi
      .report(shopId, from, to)
      .then((result) => {
        if (active) setReport(result.data);
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      })
      .finally(() => {
        if (active) setBusy(false);
      });
    return () => {
      active = false;
    };
  }, [shopId, from, to]);
  const exportReport = async () => {
    setExporting(true);
    setError("");
    try {
      downloadBlob(
        await operationsApi.export(shopId, from, to),
        `freshcart-operations-${from}-${to}.csv`,
      );
    } catch (exception) {
      setError(exception.message);
    } finally {
      setExporting(false);
    }
  };
  const m = report?.metrics;
  return (
    <section>
      <div className="panel-heading">
        <h2>Operational overview</h2>
        <Button
          variant="secondary"
          disabled={busy || exporting || !report}
          onClick={exportReport}
        >
          {exporting ? "Preparing export…" : "Export operations CSV"}
        </Button>
      </div>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {busy && <p role="status">Loading operational metrics…</p>}
      {report && (
        <>
          <p className="muted">
            UTC creation cohorts: {from} through {to}, inclusive. Current state
            at {dateTime(report.generatedAtUtc)}. Shipment, proposal and support
            counts use their own creation dates.
          </p>
          <div className="stats-row">
            {[
              ["Shipments", m.shipments],
              ["Cancelled", m.cancelled],
              ["Delivered", m.delivered],
              ["Average fulfilment", minutes(m.averageFulfilmentMinutes)],
              ["Proposals", m.substitutions],
              ["Approved proposals", m.approvedSubstitutions],
              ["Support cases", m.supportCases],
              ["Average first reply", minutes(m.averageFirstResponseMinutes)],
              ["Current stockouts", m.currentStockouts],
            ].map(([label, value]) => (
              <div className="card" key={label}>
                <strong>{value}</strong>
                <span>{label}</span>
              </div>
            ))}
          </div>
          <p className="muted">
            Fulfilment averages use {m.timedDeliveries} delivered shipments with
            recorded history. First-reply averages use {m.answeredCases}{" "}
            answered cases; unanswered cases are excluded. Stockouts count
            current zero-stock records in active branches and are not historical
            stockout events.
          </p>
          <h3>Payments and completed refunds</h3>
          <p className="muted">
            Orders created in the selected UTC range; receipts and completed
            refunds include subsequent activity through report generation. Each
            currency is separate.{" "}
            {report.platformScope
              ? "All refund sources are included."
              : "Only refunds linked to this shop’s returns are shown. Parent payments, unallocated refunds and general support cases are excluded from the shop view."}
          </p>
          <DataGrid
            title="Money by currency"
            items={report.money}
            getKey={(item) => item.currencyCode}
            columns={[
              {
                key: "currency",
                label: "Currency",
                value: (item) => item.currencyCode,
              },
              ...(report.platformScope
                ? [
                    {
                      key: "collected",
                      label: "Collected",
                      value: (item) => item.collected,
                      render: (item) =>
                        money(item.collected, item.currencyCode),
                    },
                  ]
                : []),
              {
                key: "refunded",
                label: report.platformScope
                  ? "Completed refunds"
                  : "Linked return refunds",
                value: (item) => item.completedRefunds,
                render: (item) =>
                  money(item.completedRefunds, item.currencyCode),
              },
              {
                key: "count",
                label: "Refund count",
                value: (item) => item.refundCount,
              },
            ]}
          />
          <h3>Delivery-slot reference usage</h3>
          <p className="muted">
            Non-cancelled bookings by delivery date. Reference capacity =
            current daily capacity × days in the range. Capacity history and
            past closures are unavailable; this percentage is a planning
            reference. Peak bookings show the busiest day.
          </p>
          {report.slotsTruncated && (
            <p role="status">
              Showing the first 1,000 slots. Select one shop for a narrower
              report; the export uses the same limit.
            </p>
          )}
          <DataGrid
            title="Delivery windows"
            items={report.slots}
            columns={[
              { key: "shop", label: "Shop", value: (item) => item.shopName },
              {
                key: "branch",
                label: "Branch",
                value: (item) => item.branchName,
              },
              {
                key: "time",
                label: "Window",
                value: (item) =>
                  item.startsAt.slice(0, 5) + "–" + item.endsAt.slice(0, 5),
              },
              {
                key: "capacity",
                label: "Current daily capacity",
                value: (item) => item.currentDailyCapacity,
              },
              {
                key: "bookings",
                label: "Bookings",
                value: (item) => item.bookings,
              },
              {
                key: "peak",
                label: "Peak daily bookings",
                value: (item) => item.peakDailyBookings,
              },
              {
                key: "usage",
                label: "Reference usage",
                value: (item) => item.referenceUsagePercent + "%",
              },
            ]}
          />
        </>
      )}
    </section>
  );
}
