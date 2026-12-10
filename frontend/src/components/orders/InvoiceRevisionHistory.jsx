import { useState } from "react";
import { httpClient } from "../../apis/httpClient";
import { downloadBlob, money } from "../../utils/format";
import { Button } from "../ui/Button";

export function InvoiceRevisionHistory({ invoice }) {
  const [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  if (!invoice.revisionNumber) return null;
  const credit = Math.max(
    0,
    invoice.amountPaid - invoice.amountRefunded - invoice.totals.grandTotal,
  );
  return (
    <section className="invoice-revision-history">
      <h3>Invoice revision {invoice.revisionNumber}</h3>
      <p>{invoice.revisionReason}</p>
      {invoice.amountDue > 0 && (
        <p>
          Remaining to collect:{" "}
          {money(invoice.amountDue, invoice.totals.currencyCode)}. The original
          payment receipt remains recorded separately.
        </p>
      )}
      {credit > 0 && (
        <p>
          Refund balance: {money(credit, invoice.totals.currencyCode)}. Check
          refund progress for settlement status.
        </p>
      )}
      <details className="no-print">
        <summary>Previous invoice versions</summary>
        <div className="workflow-actions">
          {Array.from({ length: invoice.revisionNumber }, (_, version) => (
            <Button
              key={version}
              variant="secondary"
              disabled={busy}
              onClick={async () => {
                setBusy(true);
                setError("");
                try {
                  const blob = await httpClient.getBlob(
                    `/api/orders/${invoice.orderId}/invoices/${version}/pdf`,
                  );
                  downloadBlob(blob, `invoice-version-${version}.pdf`);
                } catch (exception) {
                  setError(exception.message);
                } finally {
                  setBusy(false);
                }
              }}
            >
              {version === 0 ? "Original invoice" : `Revision ${version}`}
            </Button>
          ))}
        </div>
      </details>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
    </section>
  );
}
