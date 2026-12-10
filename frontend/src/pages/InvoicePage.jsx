import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { OrderDocumentView } from "../features/OrderDocumentView";
import { routes } from "../constants/routes";
export function InvoicePage({ orderId, onNavigate }) {
  const [invoice, setInvoice] = useState(null),
    [url, setUrl] = useState(""),
    [error, setError] = useState("");
  useEffect(() => {
    let active = true,
      objectUrl;
    allApi.orders
      .invoice(orderId)
      .then(({ data }) => {
        if (active) setInvoice(data);
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      });
    allApi.orders
      .invoicePdf(orderId)
      .then((blob) => {
        if (active) {
          objectUrl = URL.createObjectURL(blob);
          setUrl(objectUrl);
        }
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      });
    return () => {
      active = false;
      if (objectUrl) URL.revokeObjectURL(objectUrl);
    };
  }, [orderId]);
  return (
    <section className="section invoice-page">
      <div className="breadcrumb no-print">
        <button
          className="text-button"
          onClick={() => onNavigate(routes.orderDetailPrefix + orderId)}
        >
          Order details
        </button>
        <span>›</span>
        <span>Invoice</span>
      </div>
      <h1>Purchase invoice</h1>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {url && (
        <iframe
          className="invoice-pdf-preview no-print"
          title="Invoice PDF preview"
          src={url}
        />
      )}
      {invoice ? (
        <OrderDocumentView document={invoice} />
      ) : (
        !error && <p role="status">Loading invoice…</p>
      )}
    </section>
  );
}
