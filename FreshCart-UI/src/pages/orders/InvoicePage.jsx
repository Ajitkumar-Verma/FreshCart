import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { Alert } from "../../components/Alert";
import { Icon } from "../../components/Icon";
import { Skeleton } from "../../components/Skeleton";
import { OrderDocumentView } from "../../components/orders/OrderDocumentView";
import { routes } from "../../config/routes";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";

export function InvoicePage({ orderId, onNavigate }) {
  const invoice = useResource(`/api/orders/${orderId}/invoice`);
  const [url, setUrl] = useState(""),
    [error, setError] = useState("");
  useEffect(() => {
    let active = true,
      objectUrl;
    allApi.orders
      .invoicePdf(orderId)
      .then((blob) => {
        if (active) {
          objectUrl = URL.createObjectURL(blob);
          setUrl(objectUrl);
        }
      })
      .catch((exception) => active && setError(exception.message));
    return () => {
      active = false;
      if (objectUrl) URL.revokeObjectURL(objectUrl);
    };
  }, [orderId]);
  return (
    <section className="section ord-page invoice-page">
      <nav className="breadcrumb no-print" aria-label={translate("acct.ord.breadcrumb")}>
        <button type="button" className="text-button" onClick={() => onNavigate(routes.orderDetailPrefix + orderId)}>
          <Icon name="arrowLeft" size={16} /> {translate("acct.ord.details")}
        </button>
      </nav>
      <header className="acct-head">
        <div className="acct-head__text">
          <p className="eyebrow">{translate("acct.ord.details")}</p>
          <h1>{translate("acct.invoice.page")}</h1>
        </div>
      </header>
      {error && <Alert type="error">{error}</Alert>}
      {url && <iframe className="invoice-pdf-preview no-print" title={translate("acct.invoice.preview")} src={url} />}
      {invoice.data ? <OrderDocumentView document={invoice.data} /> : !invoice.error && <Skeleton height={240} radius="18px" />}
      {invoice.error && !invoice.data && <Alert type="error">{invoice.error.message}</Alert>}
    </section>
  );
}
