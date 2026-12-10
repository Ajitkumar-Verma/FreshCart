import { CheckoutRewards } from "../components/checkout/CheckoutRewards";
import { CheckoutTotals } from "../components/checkout/CheckoutTotals";
import { CheckoutOffers } from "../components/checkout/CheckoutOffers";
import { DeliveryPaymentForm } from "../components/checkout/DeliveryPaymentForm";
import { CheckoutItemRow } from "../components/cart/CheckoutItemRow";
import { cartSelection } from "../features/cartSelection";
import { checkoutRequest } from "../features/checkoutRequest";
import { continueOrderPayment } from "../features/paymentFlow";
import { authStorage } from "../apis/httpClient";
import { taxApi } from "../apis/taxApi";
import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { directPurchaseApi } from "../apis/directPurchaseApi";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { purchaseQuantityLimits } from "../constants/commerce";
import { routes } from "../constants/routes";
import { localDate, money } from "../utils/format";
const silentApiErrors = { suppressErrorToast: true };
export function CheckoutPage({
  onNavigate,
  directSelection = null,
  onDirectQuantityChange,
  onDirectCancel,
  onDirectComplete,
}) {
  const isDirect = Boolean(directSelection);
  const requestMode = isDirect ? "direct" : "cart";
  const userId = authStorage.read()?.userId;
  const substitutionPreferenceStorageKey = `freshcart.substitution-preferences:${userId || "guest"}:${requestMode}:${directSelection?.variantId || ""}`;
  const [quoteRevision, setQuoteRevision] = useState(0);
  const directVariantId = directSelection?.variantId || "";
  const directQuantity = directSelection?.quantity || 1;
  const loadRevision = useRef(0);
  const checkoutLock = useRef(false);
  const createdOrder = useRef(null);
  const [placedOrder, setPlacedOrder] = useState(null);
  const [selectedIds, setSelectedIds] = useState([]);
  const [substitutionPreferences, setSubstitutionPreferences] = useState(() => {
    try {
      return JSON.parse(
        sessionStorage.getItem(substitutionPreferenceStorageKey) || "{}",
      );
    } catch {
      return {};
    }
  });
  const [cart, setCart] = useState(null);
  const [addresses, setAddresses] = useState([]);
  const [shops, setShops] = useState([]);
  const [branches, setBranches] = useState({});
  const [branchesLoading, setBranchesLoading] = useState({});
  const [slots, setSlots] = useState({});
  const [deliveryCoverage, setDeliveryCoverage] = useState({
    addressId: "",
    zones: [],
    loading: false,
    error: "",
  });
  const [selection, setSelection] = useState({});
  const [addressId, setAddressId] = useState("");
  const [date, setDate] = useState(() => localDate(1));
  const [paymentMethod, setPaymentMethod] = useState("0");
  const [rewardPoints, setRewardPoints] = useState(0);
  const [couponDraft, setCouponDraft] = useState("");
  const [couponCode, setCouponCode] = useState("");
  const [paymentAvailability, setPaymentAvailability] = useState(null);
  const [paymentError, setPaymentError] = useState("");
  const [offers, setOffers] = useState([]);
  const [offerError, setOfferError] = useState("");
  const [quote, setQuote] = useState(null);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [updating, setUpdating] = useState(false);
  const shopIds = useMemo(
    () => [...new Set((cart?.items || []).map((item) => item.shopId))],
    [cart],
  );
  useEffect(() => {
    try {
      sessionStorage.setItem(
        substitutionPreferenceStorageKey,
        JSON.stringify(substitutionPreferences),
      );
    } catch {
      /* Checkout remains available when session storage is disabled. */
    }
  }, [substitutionPreferenceStorageKey, substitutionPreferences]);
  const shopKey = shopIds.join(",");
  const branchKey = shopIds
    .map((id) => `${id}:${selection[id]?.branchId || ""}`)
    .join(",");
  const currency = cart?.items?.[0]?.currencyCode || "INR";
  const selectedAddress = addresses.find((address) => address.id === addressId);
  const loadCart = useCallback(async () => {
    const revision = ++loadRevision.current;
    if (isDirect) setUpdating(true);
    const item = {
      productVariantId: directVariantId,
      quantity: directQuantity,
    };
    const results = await Promise.allSettled([
      isDirect
        ? directPurchaseApi.item(item).then((result) => ({
            data: {
              items: [result.data],
              subtotal: result.data.lineTotal,
            },
          }))
        : allApi.cart.get(silentApiErrors),
      allApi.addresses.list(silentApiErrors),
      isDirect
        ? directPurchaseApi.offers(item)
        : Promise.resolve({
            data: [],
          }),
      allApi.shops.list(silentApiErrors),
      taxApi.payments(silentApiErrors),
    ]);
    if (revision !== loadRevision.current) return;
    if (results[0].status === "fulfilled") {
      const data = results[0].value.data;
      if (isDirect) setCart(data);
      else {
        const ids = cartSelection.read(userId, data.items);
        const items = data.items.filter((item) =>
          ids.includes(item.productVariantId),
        );
        setSelectedIds(ids);
        setCart({
          ...data,
          items,
          subtotal: items.reduce(
            (sum, item) => sum + Number(item.lineTotal),
            0,
          ),
        });
        if (ids.length) {
          try {
            const result = await allApi.coupons.available(ids, silentApiErrors);
            if (revision === loadRevision.current) {
              setOffers(result.data || []);
              setOfferError("");
            }
          } catch (exception) {
            if (revision === loadRevision.current)
              setOfferError(exception.message);
          }
        } else setOffers([]);
      }
    } else setError(results[0].reason.message);
    if (results[1].status === "fulfilled") {
      const list = results[1].value.data || [];
      setAddresses(list);
      setAddressId((current) =>
        list.some((item) => item.id === current)
          ? current
          : list.find((item) => item.isDefault)?.id || "",
      );
    } else setError(results[1].reason.message);
    if (isDirect && results[2].status === "fulfilled") {
      setOffers(results[2].value.data || []);
      setOfferError("");
    } else if (isDirect) {
      setOffers([]);
      setOfferError(results[2].reason.message);
    }
    if (results[3].status === "fulfilled")
      setShops(results[3].value.data || []);
    if (results[4].status === "fulfilled") {
      setPaymentAvailability(results[4].value.data);
      setPaymentError("");
      if (!results[4].value.data.razorpayAvailable) setPaymentMethod("0");
    } else {
      setPaymentAvailability(null);
      setPaymentError(results[4].reason.message);
    }
    setLoading(false);
    if (isDirect) setUpdating(false);
  }, [directVariantId, directQuantity]);
  useEffect(() => {
    loadCart();
    return () => {
      loadRevision.current++;
    };
  }, [loadCart]);
  useEffect(() => {
    let active = true;
    setBranchesLoading(Object.fromEntries(shopIds.map((id) => [id, true])));
    shopIds.forEach((id) =>
      allApi.branches
        .list(id, silentApiErrors)
        .then((result) => {
          if (active) {
            setBranches((current) => ({
              ...current,
              [id]: (result.data || []).filter((branch) => branch.isActive),
            }));
            setBranchesLoading((current) => ({ ...current, [id]: false }));
          }
        })
        .catch((exception) => {
          if (active) {
            setError(exception.message);
            setBranchesLoading((current) => ({ ...current, [id]: false }));
          }
        }),
    );
    return () => {
      active = false;
    };
  }, [shopKey]);
  useEffect(() => {
    if (!selectedAddress?.postalCode) {
      setDeliveryCoverage({ addressId, zones: [], loading: false, error: "" });
      return undefined;
    }
    let active = true;
    setDeliveryCoverage({ addressId, zones: [], loading: true, error: "" });
    allApi.delivery
      .zonesByPostalCode(selectedAddress.postalCode.trim(), silentApiErrors)
      .then((result) => {
        if (active)
          setDeliveryCoverage({
            addressId,
            zones: result.data || [],
            loading: false,
            error: "",
          });
      })
      .catch((exception) => {
        if (active)
          setDeliveryCoverage({
            addressId,
            zones: [],
            loading: false,
            error: exception.message,
          });
      });
    return () => {
      active = false;
    };
  }, [addressId, selectedAddress?.postalCode]);
  useEffect(() => {
    let active = true;
    setSlots({});
    shopIds.forEach((shopId) => {
      const branchId = selection[shopId]?.branchId;
      if (!branchId || !date) return;
      allApi.delivery
        .slotsAvailable(branchId, date, silentApiErrors)
        .then((result) => {
          if (active)
            setSlots((current) => ({
              ...current,
              [shopId]: result.data || [],
            }));
        })
        .catch((exception) => {
          if (active) setError(exception.message);
        });
    });
    return () => {
      active = false;
    };
  }, [branchKey, date]);
  const checkoutBody = {
    ...(isDirect
      ? {
          item: {
            productVariantId: directVariantId,
            quantity: directQuantity,
          },
        }
      : {
          selectedProductVariantIds: selectedIds,
        }),
    addressId,
    substitutionPreferences: (cart?.items || [])
      .filter(
        (item) =>
          (isDirect || selectedIds.includes(item.productVariantId)) &&
          substitutionPreferences[item.productVariantId]?.preference,
      )
      .map((item) => ({
        productVariantId: item.productVariantId,
        preference: substitutionPreferences[item.productVariantId].preference,
        maximumUnitPrice:
          substitutionPreferences[item.productVariantId].preference === 2
            ? Number(
                substitutionPreferences[item.productVariantId]
                  .maximumUnitPrice || item.unitPrice,
              )
            : null,
      })),
    rewardPoints,
    couponCode: couponCode || null,
    paymentMethod: Number(paymentMethod),
    shops: shopIds.map((shopId) => ({
      shopId,
      branchId: selection[shopId]?.branchId,
      deliverySlotId: selection[shopId]?.slotId,
      deliveryDate: date,
    })),
  };
  const ready = Boolean(
    (!isDirect ||
      (cart?.items?.[0]?.quantity === directQuantity &&
        cart?.items?.[0]?.productVariantId === directVariantId)) &&
      cart?.items?.length &&
      addressId &&
      date &&
      shopIds.every((id) => selection[id]?.branchId && selection[id]?.slotId),
  );
  const fingerprint = JSON.stringify({
    checkoutBody,
    items: cart?.items?.map((item) => [
      item.productVariantId,
      item.quantity,
      item.unitPrice,
      item.isAvailable,
    ]),
  });
  useEffect(() => {
    setError("");
  }, [fingerprint]);
  useEffect(() => {
    let active = true;
    if (!ready || updating) {
      setQuote(null);
      return;
    }
    setQuote({
      key: fingerprint,
      pending: true,
    });
    const timer = setTimeout(() => {
      (isDirect
        ? directPurchaseApi.preview(checkoutBody)
        : allApi.orders.preview(checkoutBody, silentApiErrors)
      )
        .then((result) => {
          if (active)
            setQuote({
              key: fingerprint,
              data: result.data,
            });
        })
        .catch((exception) => {
          if (active)
            setQuote({
              key: fingerprint,
              error: exception.message,
            });
        });
    }, 300);
    return () => {
      active = false;
      clearTimeout(timer);
    };
  }, [fingerprint, ready, updating, quoteRevision]);
  const currentQuote = quote?.key === fingerprint ? quote : null;
  const choose = (shopId, values) =>
    setSelection((current) => ({
      ...current,
      [shopId]: {
        ...current[shopId],
        ...values,
      },
    }));
  const updateItem = async (item, quantity) => {
    if (isDirect) {
      if (quantity < 1 || quantity > purchaseQuantityLimits.maximum) return;
      setUpdating(true);
      setQuote(null);
      onDirectQuantityChange?.(quantity);
      return;
    }
    setUpdating(true);
    setQuote(null);
    setError("");
    try {
      if (quantity <= 0)
        await allApi.cart.remove(item.productVariantId, silentApiErrors);
      else
        await allApi.cart.update(
          item.productVariantId,
          {
            quantity,
          },
          silentApiErrors,
        );
      await loadCart();
    } catch (exception) {
      setError(exception.message);
    } finally {
      setUpdating(false);
    }
  };
  const applyCoupon = (code) => {
    const value = code.trim().toUpperCase();
    if (value) setRewardPoints(0);
    setCouponCode(value);
    setCouponDraft(value);
  };
  const openPayment = (order) =>
    continueOrderPayment(order.id, {
      onPaid: () => onNavigate(routes.orders),
      onDismiss: () =>
        setMessage(
          "Payment window closed. Your order is saved. You can continue payment here or from Orders.",
        ),
      onError: (value) => setError("Your order is saved. " + value),
    });
  const checkPreviousCheckout = async () => {
    const previous = checkoutRequest.read(userId, requestMode);
    if (!previous) return;
    try {
      const { data } = await allApi.orders.requestStatus(
        previous.requestId,
        silentApiErrors,
      );
      if (data.completed && data.order) {
        createdOrder.current = data.order;
        checkoutLock.current = true;
        setPlacedOrder(data.order);
        checkoutRequest.clear(userId, requestMode);
        if (isDirect) onDirectComplete?.();
        setMessage(
          "Your previous checkout completed. Open the saved order or continue its payment.",
        );
      } else
        setMessage(
          data.inProgress
            ? "Your previous checkout is still processing. Check again shortly."
            : data.needsReconciliation
              ? "The previous payment request is being reconciled. Retry with the same selections to check its result."
              : "The previous checkout did not complete. You can retry with the same selections.",
        );
    } catch (exception) {
      if (exception.status !== 404) setError(exception.message);
    }
  };
  useEffect(() => {
    checkPreviousCheckout();
  }, [userId, requestMode]);
  const checkout = async (event) => {
    event.preventDefault();
    if (!currentQuote?.data || busy || updating || checkoutLock.current) return;
    checkoutLock.current = true;
    setError("");
    setMessage("");
    setBusy(true);
    try {
      const body = {
        ...checkoutBody,
        requestId: checkoutRequest.prepare(
          userId,
          requestMode,
          checkoutBody,
          cart.items,
        ),
      };
      const result = await (isDirect
        ? directPurchaseApi.checkout(body)
        : allApi.orders.checkout(body, silentApiErrors));
      const order = result.data;
      createdOrder.current = order;
      setPlacedOrder(order);
      setSubstitutionPreferences({});
      try {
        sessionStorage.removeItem(substitutionPreferenceStorageKey);
      } catch {
        /* Storage may be disabled. */
      }
      checkoutRequest.clear(userId, requestMode);
      if (isDirect) onDirectComplete?.();
      else await loadCart();
      if (Number(paymentMethod) === 1) await openPayment(order);
      else onNavigate(routes.orders);
    } catch (exception) {
      setError(exception.message);
      await checkPreviousCheckout();
      setQuoteRevision((value) => value + 1);
    } finally {
      checkoutLock.current = Boolean(createdOrder.current);
      setBusy(false);
    }
  };
  return (
    <section className="section checkout-page">
      <div className="breadcrumb">
        <button className="text-button" onClick={() => onNavigate(routes.cart)}>
          Shopping cart
        </button>
        <span>›</span>
        <span>Secure checkout</span>
      </div>
      <p className="eyebrow">{isDirect ? "BUY NOW" : "SECURE CHECKOUT"}</p>
      <h1>{isDirect ? "Direct checkout." : "Checkout"}</h1>
      {isDirect && (
        <p className="muted">
          Purchase this item directly. Items already saved in your cart stay
          there.
        </p>
      )}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {message && <p role="status">{message}</p>}
      {!placedOrder && checkoutRequest.read(userId, requestMode) && (
        <Button
          variant="secondary"
          disabled={busy}
          onClick={checkPreviousCheckout}
        >
          Check previous checkout
        </Button>
      )}
      {placedOrder ? (
        <div className="card">
          <h2>Order saved: {placedOrder.orderNumber}</h2>
          <p>Total {money(placedOrder.grandTotal, placedOrder.currencyCode)}</p>
          <div className="workflow-actions">
            {placedOrder.paymentMethod === 1 &&
              placedOrder.paymentStatus === 0 && (
                <Button
                  disabled={busy}
                  onClick={async () => {
                    setBusy(true);
                    setError("");
                    try {
                      await openPayment(placedOrder);
                    } catch (exception) {
                      setError(exception.message);
                    } finally {
                      setBusy(false);
                    }
                  }}
                >
                  Continue payment
                </Button>
              )}
            <Button
              variant="secondary"
              onClick={() => onNavigate(routes.orders)}
            >
              View order
            </Button>
          </div>
        </div>
      ) : loading ? (
        <p role="status">
          {isDirect ? "Loading your purchase…" : "Loading your basket…"}
        </p>
      ) : !cart?.items?.length ? (
        <div className="empty-state">
          {isDirect
            ? "This product is unavailable. Choose a product to continue."
            : "No products selected. Return to your cart and select the products you want to buy."}
          <br />
          <Button
            onClick={() => onNavigate(isDirect ? routes.products : routes.cart)}
          >
            {isDirect ? "Browse products" : "Return to cart"}
          </Button>
          <button
            className="text-button"
            onClick={() => onNavigate(routes.orders)}
          >
            View orders
          </button>
        </div>
      ) : (
        <div className="checkout-layout">
          <div>
            <div className="cart-list">
              {cart.items.map((item) => (
                <CheckoutItemRow
                  key={item.id}
                  item={item}
                  disabled={busy || updating}
                  direct={isDirect}
                  maximum={purchaseQuantityLimits.maximum}
                  onNavigate={onNavigate}
                  onQuantity={(quantity) => updateItem(item, quantity)}
                  substitutionPreference={
                    substitutionPreferences[item.productVariantId]
                      ?.preference || 0
                  }
                  maximumUnitPrice={
                    substitutionPreferences[item.productVariantId]
                      ?.maximumUnitPrice ?? String(item.unitPrice)
                  }
                  onSubstitutionChange={(preference) =>
                    setSubstitutionPreferences((current) => ({
                      ...current,
                      [item.productVariantId]: {
                        preference,
                        maximumUnitPrice:
                          current[item.productVariantId]?.maximumUnitPrice ||
                          String(item.unitPrice),
                      },
                    }))
                  }
                  onMaximumUnitPriceChange={(value) =>
                    setSubstitutionPreferences((current) => ({
                      ...current,
                      [item.productVariantId]: {
                        ...current[item.productVariantId],
                        maximumUnitPrice: value,
                      },
                    }))
                  }
                />
              ))}
            </div>
            {isDirect && (
              <button
                className="text-button"
                disabled={busy}
                onClick={onDirectCancel}
              >
                Cancel direct purchase
              </button>
            )}
            <DeliveryPaymentForm
              addressId={addressId}
              addresses={addresses}
              branches={branches}
              branchesLoading={branchesLoading}
              busy={busy}
              checkout={checkout}
              choose={choose}
              currentQuote={currentQuote}
              date={date}
              deliveryCoverage={deliveryCoverage}
              onAddressChange={(value) => {
                setAddressId(value);
                setSelection({});
              }}
              onNavigate={onNavigate}
              paymentAvailability={paymentAvailability}
              paymentError={paymentError}
              paymentMethod={paymentMethod}
              selection={selection}
              setDate={setDate}
              setPaymentMethod={setPaymentMethod}
              setSelection={setSelection}
              shopIds={shopIds}
              shops={shops}
              slots={slots}
              updating={updating}
            />
          </div>
          <aside className="checkout-sidebar">
            <CheckoutRewards
              quote={currentQuote?.data}
              points={rewardPoints}
              onChange={setRewardPoints}
              disabled={busy || updating}
            />
            <CheckoutOffers
              applyCoupon={applyCoupon}
              busy={busy}
              couponCode={couponCode}
              couponDraft={couponDraft}
              offerError={offerError}
              offers={offers}
              setCouponDraft={setCouponDraft}
              updating={updating}
            />
            <CheckoutTotals
              busy={busy}
              cart={cart}
              couponCode={couponCode}
              currency={currency}
              currentQuote={currentQuote}
              ready={ready}
              shopIds={shopIds}
              showQuoteError={!error}
              updating={updating}
            />
          </aside>
        </div>
      )}
    </section>
  );
}
