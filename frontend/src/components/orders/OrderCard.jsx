import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { ProductImage } from "../../components/catalog/ProductImage";
import { orderStates, paymentStates } from "../../constants/commerce";
import { routes } from "../../constants/routes";
import { dateTime, money } from "../../utils/format";
export function OrderCard({ order, onNavigate }) {
  const [detail, setDetail] = useState(null);
  useEffect(() => {
    let active = true;
    allApi.orders
      .get(order.id)
      .then(({ data }) => {
        if (active) setDetail(data);
      })
      .catch(() => {});
    return () => {
      active = false;
    };
  }, [order.id]);
  const address = detail?.document?.deliveryAddress;
  return (
    <article className="purchase-card">
      <header className="purchase-card__header">
        <div>
          <small>ORDER PLACED</small>
          <span>{dateTime(order.createdOn)}</span>
        </div>
        <div>
          <small>TOTAL</small>
          <span>{money(order.grandTotal, order.currencyCode)}</span>
        </div>
        <div>
          <small>SHIP TO</small>
          <span>{address?.recipientName || "Recorded delivery address"}</span>
        </div>
        <div className="purchase-card__reference">
          <small>ORDER # {order.orderNumber}</small>
          <div>
            <button
              className="text-button"
              onClick={() => onNavigate(routes.orderDetailPrefix + order.id)}
            >
              View order details
            </button>
            <span> | </span>
            <button
              className="text-button"
              onClick={() => onNavigate(routes.invoicePrefix + order.id)}
            >
              Invoice
            </button>
          </div>
        </div>
      </header>
      <div className="purchase-card__body">
        <div className="panel-heading">
          <h2>{orderStates[order.orderStatus] || "Order received"}</h2>
          <span className="status-pill">
            {paymentStates[order.paymentStatus]}
          </span>
        </div>
        <div className="purchase-card__content">
          <div>
            {detail?.shopOrders
              .flatMap((shipment) => shipment.items)
              .map((item) => (
                <div key={item.id} className="order-product">
                  <button
                    className="media-link"
                    disabled={!item.productId}
                    onClick={() =>
                      onNavigate(routes.productPagePrefix + item.productId)
                    }
                    aria-label={"View " + item.productName}
                  >
                    <ProductImage src={item.imageUrl} name={item.productName} />
                  </button>
                  <div>
                    {item.productId ? (
                      <button
                        className="product-name-link"
                        onClick={() =>
                          onNavigate(routes.productPagePrefix + item.productId)
                        }
                      >
                        {item.productName}
                      </button>
                    ) : (
                      <strong>{item.productName}</strong>
                    )}
                    <p>
                      {item.quantity} {item.unitName} ·{" "}
                      {money(item.lineTotal, order.currencyCode)}
                    </p>
                  </div>
                </div>
              )) || (
              <p className="muted">
                Open the order for its purchased products and shipment details.
              </p>
            )}
          </div>
          <div className="purchase-card__actions">
            <button
              className="button button--purchase"
              onClick={() => onNavigate(routes.orderDetailPrefix + order.id)}
            >
              Track & manage order
            </button>
            <button
              className="button button--secondary"
              onClick={() => onNavigate(routes.orderDetailPrefix + order.id)}
            >
              Get product support
            </button>
            <button
              className="button button--secondary"
              onClick={() => onNavigate(routes.orderSummaryPrefix + order.id)}
            >
              Print summary
            </button>
          </div>
        </div>
      </div>
    </article>
  );
}
