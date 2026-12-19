import { useEffect } from "react";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { EmptyState } from "../../components/EmptyState";
import { Skeleton } from "../../components/Skeleton";
import { OrderDocumentView } from "../../components/orders/OrderDocumentView";
import { routes } from "../../config/routes";
import { useInvoiceActions } from "../../hooks/useInvoiceActions";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";

/** Loading placeholder shaped like the invoice sheet. */
function InvoiceSkeleton() {
  return (
    <div className="invoice-sheet invoice-sheet--loading" role="status" aria-label={translate("common.loading")}>
      <Skeleton height={44} width="55%" radius="12px" />
      <Skeleton height={76} radius="12px" />
      <Skeleton height={110} radius="12px" />
      <Skeleton height={220} radius="12px" />
      <Skeleton height={120} radius="12px" />
    </div>
  );
}

export function InvoicePage({ orderId, onNavigate }) {
  const invoice = useResource(`/api/orders/${orderId}/invoice`, { errorPage: false });
  const { download, print, downloading } = useInvoiceActions(orderId, invoice.data?.documentNumber || "invoice");
  useEffect(() => {
    document.documentElement.classList.add("is-invoice-view");
    return () => document.documentElement.classList.remove("is-invoice-view");
  }, []);
  const ready = Boolean(invoice.data);
  return (
    <section className="section ord-page invoice-page">
      <div className="invoice-actions no-print">
        <Button variant="ghost" icon="arrowLeft" onClick={() => onNavigate(routes.orderDetailPrefix + orderId)}>
          {translate("inv.back")}
        </Button>
        <div className="invoice-actions__main">
          <Button variant="secondary" icon="receipt" disabled={!ready} onClick={print}>
            {translate("inv.print")}
          </Button>
          <Button icon="download" loading={downloading} disabled={!ready} onClick={download}>
            {downloading ? translate("inv.downloading") : translate("inv.download")}
          </Button>
        </div>
      </div>
      {!ready && !invoice.error && <InvoiceSkeleton />}
      {invoice.error && !ready && (
        <div className="invoice-error no-print">
          <EmptyState icon="alert" title={translate("inv.loadFailed")} hint={invoice.error.message}>
            <Button variant="secondary" icon="refresh" onClick={invoice.refresh}>
              {translate("inv.retry")}
            </Button>
          </EmptyState>
        </div>
      )}
      {invoice.error && ready && <Alert type="error">{invoice.error.message}</Alert>}
      {ready && <OrderDocumentView document={invoice.data} showActions={false} />}
    </section>
  );
}
