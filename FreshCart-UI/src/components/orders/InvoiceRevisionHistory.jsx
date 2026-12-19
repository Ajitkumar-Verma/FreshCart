import { useState } from "react";
import { allApi } from "../../api/allApi";
import { translate } from "../../translations";
import { saveFile } from "../../utils/fileContent";
import { money } from "../../utils/format";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { Modal } from "../Modal";

/** Revision summary of an invoice; earlier versions can be downloaded from a modal. */
export function InvoiceRevisionHistory({ invoice }) {
  const [busy, setBusy] = useState(false),
    [error, setError] = useState(""),
    [open, setOpen] = useState(false);
  if (!invoice.revisionNumber) return null;
  const currency = invoice.totals.currencyCode;
  const credit = Math.max(0, invoice.amountPaid - invoice.amountRefunded - invoice.totals.grandTotal);
  return (
    <section className="card invoice-revision-history">
      <h3>{translate("acct.invoice.revision", { number: invoice.revisionNumber })}</h3>
      <p>{invoice.revisionReason}</p>
      {invoice.amountDue > 0 && <p>{translate("acct.invoice.remaining", { amount: money(invoice.amountDue, currency) })}</p>}
      {credit > 0 && <p>{translate("acct.invoice.credit", { amount: money(credit, currency) })}</p>}
      <Button className="no-print" variant="secondary" size="small" icon="receipt" onClick={() => setOpen(true)}>
        {translate("acct.invoice.versions")}
      </Button>
      {open && (
        <Modal title={translate("acct.invoice.versions")} size="sm" busy={busy} onClose={() => setOpen(false)}>
          <div className="stack">
            {Array.from({ length: invoice.revisionNumber }, (_, version) => (
              <Button
                key={version}
                variant="secondary"
                icon="download"
                disabled={busy}
                onClick={async () => {
                  setBusy(true);
                  setError("");
                  try {
                    saveFile(await allApi.orders.invoiceVersionPdf(invoice.orderId, version), `invoice-version-${version}.pdf`);
                  } catch (exception) {
                    setError(exception.message);
                  } finally {
                    setBusy(false);
                  }
                }}
              >
                {version === 0 ? translate("acct.invoice.original") : translate("acct.invoice.revisionN", { number: version })}
              </Button>
            ))}
            {error && <Alert type="error">{error}</Alert>}
          </div>
        </Modal>
      )}
    </section>
  );
}
