import { allApi } from "../apis/allApi";

let scriptPromise = null;
let active = false;

function loadRazorpay() {
  if (window.Razorpay) return Promise.resolve(true);
  if (scriptPromise) return scriptPromise;
  scriptPromise = new Promise((resolve) => {
    const script = document.createElement("script");
    const finish = (ready) => {
      clearTimeout(timer);
      script.onload = null;
      script.onerror = null;
      if (!ready) script.remove();
      resolve(ready);
    };
    const timer = setTimeout(() => finish(false), 30000);
    script.src = "https://checkout.razorpay.com/v1/checkout.js";
    script.onload = () => finish(Boolean(window.Razorpay));
    script.onerror = () => finish(false);
    document.body.appendChild(script);
  }).finally(() => {
    if (!window.Razorpay) scriptPromise = null;
  });
  return scriptPromise;
}

export async function continueOrderPayment(
  orderId,
  { onPaid, onDismiss, onError },
) {
  if (active)
    throw new Error(
      "A payment window is already open. Complete or close it before continuing.",
    );
  active = true;
  try {
    const { data: order } = await allApi.orders.resumePayment(orderId);
    if (order.paymentStatus !== 0) {
      active = false;
      await onPaid();
      return;
    }
    if (!order.razorpayOrderId || !order.razorpayKeyId)
      throw new Error(
        "Payment confirmation is pending. Check the order again shortly.",
      );
    if (!(await loadRazorpay()))
      throw new Error(
        "The order is saved, but payment could not open. Try Continue payment again.",
      );
    const popup = new window.Razorpay({
      key: order.razorpayKeyId,
      amount: Math.round(Number(order.grandTotal) * 100),
      currency: order.currencyCode,
      name: "FreshCart",
      description: "Order " + order.orderNumber,
      order_id: order.razorpayOrderId,
      handler: async (response) => {
        try {
          await allApi.orders.verifyPayment(order.id, {
            razorpayOrderId: response.razorpay_order_id,
            razorpayPaymentId: response.razorpay_payment_id,
            razorpaySignature: response.razorpay_signature,
          });
          active = false;
          await onPaid();
        } catch (exception) {
          active = false;
          onError(exception.message);
        }
      },
      modal: {
        ondismiss: () => {
          active = false;
          onDismiss?.();
        },
      },
    });
    popup.on("payment.failed", () => {
      onError(
        "Payment was not completed. Check the order status before trying again.",
      );
    });
    popup.open();
  } catch (exception) {
    active = false;
    throw exception;
  }
}
