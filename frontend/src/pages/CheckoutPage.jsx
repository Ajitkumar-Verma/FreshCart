import { checkoutRequest } from "../features/checkoutRequest";
import { continueOrderPayment } from "../features/paymentFlow";
import { authStorage } from "../apis/httpClient";
import { TaxBreakdown } from "../features/TaxBreakdown";
import { taxApi } from "../apis/taxApi";
import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { directPurchaseApi } from "../apis/directPurchaseApi";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextInput } from "../components/ui/FormField";
import { deliveryAdvanceDays, discountTypes, purchaseQuantityLimits } from "../constants/commerce";
import { routes } from "../constants/routes";
import { dateOnly, localDate, money } from "../utils/format";

export function CheckoutPage({ onNavigate, directSelection = null, onDirectQuantityChange, onDirectCancel, onDirectComplete }) {
  const isDirect = Boolean(directSelection);
  const requestMode = isDirect ? "direct" : "cart";
  const userId = authStorage.read()?.userId;
  const [quoteRevision, setQuoteRevision] = useState(0);
  const directVariantId = directSelection?.variantId || "";
  const directQuantity = directSelection?.quantity || 1;
  const loadRevision = useRef(0);
  const checkoutLock = useRef(false);
  const createdOrder = useRef(null);
  const [placedOrder, setPlacedOrder] = useState(null);
  const [cart, setCart] = useState(null);
  const [addresses, setAddresses] = useState([]);
  const [shops, setShops] = useState([]);
  const [branches, setBranches] = useState({});
  const [slots, setSlots] = useState({});
  const [selection, setSelection] = useState({});
  const [addressId, setAddressId] = useState("");
  const [date, setDate] = useState(() => localDate(1));
  const [paymentMethod, setPaymentMethod] = useState("0");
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
  const shopIds = useMemo(() => [...new Set((cart?.items || []).map((item) => item.shopId))], [cart]);
  const shopKey = shopIds.join(",");
  const branchKey = shopIds.map((id) => `${id}:${selection[id]?.branchId || ""}`).join(",");
  const currency = cart?.items?.[0]?.currencyCode || "INR";
  const loadCart = useCallback(async () => {
    const revision = ++loadRevision.current;
    if (isDirect) setUpdating(true);
    const item = { productVariantId: directVariantId, quantity: directQuantity };
    const results = await Promise.allSettled([
      isDirect ? directPurchaseApi.item(item).then((result) => ({ data: { items: [result.data], subtotal: result.data.lineTotal } })) : allApi.cart.get(),
      allApi.addresses.list(),
      isDirect ? directPurchaseApi.offers(item) : allApi.coupons.available(),
      allApi.shops.list(),
      taxApi.payments(),
    ]);
    if (revision !== loadRevision.current) return;
    if (results[0].status === "fulfilled") setCart(results[0].value.data);
    else setError(results[0].reason.message);
    if (results[1].status === "fulfilled") {
      const list = results[1].value.data || [];
      setAddresses(list);
      setAddressId((current) => list.some((item) => item.id === current) ? current : (list.find((item) => item.isDefault)?.id || ""));
    } else setError(results[1].reason.message);
    if (results[2].status === "fulfilled") { setOffers(results[2].value.data || []); setOfferError(""); }
    else { setOffers([]); setOfferError(results[2].reason.message); }
    if (results[3].status === "fulfilled") setShops(results[3].value.data || []);
    if (results[4].status === "fulfilled") { setPaymentAvailability(results[4].value.data); setPaymentError(""); if (!results[4].value.data.razorpayAvailable) setPaymentMethod("0"); }
    else { setPaymentAvailability(null); setPaymentError(results[4].reason.message); }
    setLoading(false);
    if (isDirect) setUpdating(false);
  }, [directVariantId, directQuantity]);

  useEffect(() => { loadCart(); return () => { loadRevision.current++; }; }, [loadCart]);
  useEffect(() => {
    let active = true;
    shopIds.forEach((id) => allApi.branches.list(id).then((result) => {
      if (active) setBranches((current) => ({ ...current, [id]: (result.data || []).filter((branch) => branch.isActive) }));
    }).catch((exception) => { if (active) setError(exception.message); }));
    return () => { active = false; };
  }, [shopKey]);
  useEffect(() => {
    let active = true;
    setSlots({});
    shopIds.forEach((shopId) => {
      const branchId = selection[shopId]?.branchId;
      if (!branchId || !date) return;
      allApi.delivery.slotsAvailable(branchId, date).then((result) => {
        if (active) setSlots((current) => ({ ...current, [shopId]: result.data || [] }));
      }).catch((exception) => { if (active) setError(exception.message); });
    });
    return () => { active = false; };
  }, [branchKey, date]);

  const checkoutBody = {
    ...(isDirect ? { item: { productVariantId: directVariantId, quantity: directQuantity } } : {}),
    addressId, couponCode: couponCode || null, paymentMethod: Number(paymentMethod),
    shops: shopIds.map((shopId) => ({ shopId, branchId: selection[shopId]?.branchId, deliverySlotId: selection[shopId]?.slotId, deliveryDate: date })),
  };
  const ready = Boolean((!isDirect || cart?.items?.[0]?.quantity === directQuantity && cart?.items?.[0]?.productVariantId === directVariantId) && cart?.items?.length && addressId && date && shopIds.every((id) => selection[id]?.branchId && selection[id]?.slotId));
  const fingerprint = JSON.stringify({ checkoutBody, items: cart?.items?.map((item) => [item.productVariantId, item.quantity, item.unitPrice, item.isAvailable]) });
  useEffect(() => {
    let active = true;
    if (!ready || updating) { setQuote(null); return; }
    setQuote({ key: fingerprint, pending: true });
    const timer = setTimeout(() => {
      (isDirect ? directPurchaseApi.preview(checkoutBody) : allApi.orders.preview(checkoutBody)).then((result) => {
        if (active) setQuote({ key: fingerprint, data: result.data });
      }).catch((exception) => { if (active) setQuote({ key: fingerprint, error: exception.message }); });
    }, 300);
    return () => { active = false; clearTimeout(timer); };
  }, [fingerprint, ready, updating, quoteRevision]);
  const currentQuote = quote?.key === fingerprint ? quote : null;
  const choose = (shopId, values) => setSelection((current) => ({ ...current, [shopId]: { ...current[shopId], ...values } }));
  const updateItem = async (item, quantity) => {
    if (isDirect) {
      if (quantity < 1 || quantity > purchaseQuantityLimits.maximum) return;
      setUpdating(true); setQuote(null); onDirectQuantityChange?.(quantity); return;
    }
    setUpdating(true); setQuote(null); setError("");
    try {
      if (quantity <= 0) await allApi.cart.remove(item.productVariantId);
      else await allApi.cart.update(item.productVariantId, { quantity });
      await loadCart();
    } catch (exception) { setError(exception.message); }
    finally { setUpdating(false); }
  };
  const applyCoupon = (code) => { const value = code.trim().toUpperCase(); setCouponCode(value); setCouponDraft(value); };
  const openPayment = (order) => continueOrderPayment(order.id, {
    onPaid: () => onNavigate(routes.orders),
    onDismiss: () => setMessage("Payment window closed. Your order is saved. You can continue payment here or from Orders."),
    onError: (value) => setError("Your order is saved. " + value),
  });
  const checkPreviousCheckout = async () => {
    const previous = checkoutRequest.read(userId, requestMode);
    if (!previous) return;
    try {
      const { data } = await allApi.orders.requestStatus(previous.requestId);
      if (data.completed && data.order) {
        createdOrder.current = data.order; checkoutLock.current = true; setPlacedOrder(data.order);
        checkoutRequest.clear(userId, requestMode);
        if (isDirect) onDirectComplete?.();
        setMessage("Your previous checkout completed. Open the saved order or continue its payment.");
      } else setMessage(data.inProgress ? "Your previous checkout is still processing. Check again shortly." : data.needsReconciliation ? "The previous payment request is being reconciled. Retry with the same selections to check its result." : "The previous checkout did not complete. You can retry with the same selections.");
    } catch (exception) { if (exception.status !== 404) setError(exception.message); }
  };
  useEffect(() => { checkPreviousCheckout(); }, [userId, requestMode]);
  const checkout = async (event) => {
    event.preventDefault();
    if (!currentQuote?.data || busy || updating || checkoutLock.current) return;
    checkoutLock.current = true;
    setError(""); setMessage(""); setBusy(true);
    try {
      const body = { ...checkoutBody, requestId: checkoutRequest.prepare(userId, requestMode, checkoutBody, cart.items) };
      const result = await (isDirect ? directPurchaseApi.checkout(body) : allApi.orders.checkout(body));
      const order = result.data;
      createdOrder.current = order;
      setPlacedOrder(order);
      checkoutRequest.clear(userId, requestMode);
      if (isDirect) onDirectComplete?.();
      else await loadCart();
      if (Number(paymentMethod) === 1) await openPayment(order);
      else onNavigate(routes.orders);
    } catch (exception) { setError(exception.message); await checkPreviousCheckout(); setQuoteRevision((value) => value + 1); }
    finally { checkoutLock.current = Boolean(createdOrder.current); setBusy(false); }
  };

  return <section className="section"><p className="eyebrow">{isDirect ? "BUY NOW" : "YOUR BASKET"}</p><h1>{isDirect ? "Direct checkout." : "Ready when you are."}</h1>{isDirect && <p className="muted">Purchase this item directly. Items already saved in your cart stay there.</p>}
    {error && <p className="field__error" role="alert">{error}</p>}
    {message && <p role="status">{message}</p>}
    {!placedOrder && checkoutRequest.read(userId, requestMode) && <Button variant="secondary" disabled={busy} onClick={checkPreviousCheckout}>Check previous checkout</Button>}
    {placedOrder ? <div className="card"><h2>Order saved: {placedOrder.orderNumber}</h2><p>Total {money(placedOrder.grandTotal, placedOrder.currencyCode)}</p><div className="workflow-actions">{placedOrder.paymentMethod === 1 && placedOrder.paymentStatus === 0 && <Button disabled={busy} onClick={async () => { setBusy(true); setError(""); try { await openPayment(placedOrder); } catch (exception) { setError(exception.message); } finally { setBusy(false); } }}>Continue payment</Button>}<Button variant="secondary" onClick={() => onNavigate(routes.orders)}>View order</Button></div></div> : loading ? <p role="status">{isDirect ? "Loading your purchase…" : "Loading your basket…"}</p> : !cart?.items?.length ? <div className="empty-state">{isDirect ? "This product is unavailable. Choose a product to continue." : "Your basket is waiting for something lovely."}<br /><Button onClick={() => onNavigate(routes.products)}>Browse produce</Button><button className="text-button" onClick={() => onNavigate(routes.orders)}>View orders</button></div> :
      <div className="checkout-layout"><div>
        <div className="cart-list">{cart.items.map((item) => <div className="cart-row cart-row-edit" key={item.id}>
          <div><strong>{item.productName}</strong><small>{item.unitName} · {isDirect ? "Availability checked for your delivery branch" : item.isAvailable ? "Available" : "Unavailable"}</small></div>
          <div className="quantity-control"><button disabled={busy || updating || isDirect && item.quantity <= 1} aria-label={`Reduce ${item.productName} quantity`} onClick={() => updateItem(item, Number(item.quantity) - 1)}>−</button><span aria-live="polite">{item.quantity}</span><button disabled={busy || updating || isDirect && item.quantity >= purchaseQuantityLimits.maximum} aria-label={`Add one ${item.productName}`} onClick={() => updateItem(item, Number(item.quantity) + 1)}>+</button>{!isDirect && <button disabled={busy || updating} aria-label={`Remove ${item.productName}`} onClick={() => updateItem(item, 0)}>×</button>}</div>
          <strong>{money(item.lineTotal, item.currencyCode)}</strong>
        </div>)}</div>
        {isDirect && <button className="text-button" disabled={busy} onClick={onDirectCancel}>Cancel direct purchase</button>}
        <form className="form-card checkout-form" onSubmit={checkout}>
          <fieldset disabled={busy || updating} className="checkout-fieldset"><legend>Delivery & payment</legend>
            <FormField label="Deliver to"><Select required value={addressId} onChange={(event) => setAddressId(event.target.value)} options={addresses.map((address) => ({ value: address.id, label: `${address.label} · ${address.addressLine}, ${address.city}` }))} placeholder="Choose address" /></FormField>
            {!addresses.length && <p>Add a delivery address to continue. <button type="button" className="text-button" onClick={() => onNavigate(routes.addresses)}>Manage addresses</button></p>}
            <FormField label="Delivery date"><TextInput required type="date" min={localDate()} max={localDate(deliveryAdvanceDays)} value={date} onChange={(event) => { setDate(event.target.value); setSelection((current) => Object.fromEntries(Object.entries(current).map(([id, value]) => [id, { ...value, slotId: "" }]))); }} /></FormField>
            {shopIds.map((shopId, index) => <div className="delivery-choice" key={shopId}><h3>{shops.find((shop) => shop.id === shopId)?.name || `Shop ${index + 1}`}</h3>
              <FormField label="Dispatch branch"><Select required value={selection[shopId]?.branchId || ""} onChange={(event) => choose(shopId, { branchId: event.target.value, slotId: "" })} options={(branches[shopId] || []).map((branch) => ({ value: branch.id, label: `${branch.name} · ${branch.city}` }))} placeholder="Choose branch" /></FormField>
              <FormField label="Available delivery time"><Select required disabled={!selection[shopId]?.branchId} value={selection[shopId]?.slotId || ""} onChange={(event) => choose(shopId, { slotId: event.target.value })} options={(slots[shopId] || []).filter((slot) => slot.availableCapacity > 0).map((slot) => ({ value: slot.id, label: `${String(slot.startsAt).slice(0, 5)}–${String(slot.endsAt).slice(0, 5)} · ${slot.availableCapacity} spots` }))} placeholder="Choose a time" /></FormField>
              {selection[shopId]?.branchId && slots[shopId] && !slots[shopId].some((slot) => slot.availableCapacity > 0) && <p className="muted">No delivery times are available. Choose another branch or date.</p>}
            </div>)}
            <p><button type="button" className="text-button" onClick={() => onNavigate(routes.addresses)}>Manage / update delivery addresses</button></p>
            <FormField label="Payment method"><select className="input" value={paymentMethod} onChange={(event) => setPaymentMethod(event.target.value)}><option value="0">Cash on delivery</option><option value="1" disabled={!paymentAvailability?.razorpayAvailable}>Pay online with Razorpay{!paymentAvailability?.razorpayAvailable ? " (unavailable)" : ""}</option></select></FormField>
            {!paymentAvailability?.razorpayAvailable && <p className="muted">{paymentError ? `Payment availability could not load: ${paymentError}` : "Online payment is not configured. Cash on delivery is available."}</p>}
          </fieldset>
          <Button type="submit" disabled={busy || updating || !currentQuote?.data}>{busy ? "Placing order…" : "Place order"}</Button>
        </form>
      </div><aside className="checkout-sidebar">
        <div className="card"><h2>Coupons & offers</h2><p className="muted">Apply one offer to this purchase.</p>
          {offerError && <p className="field__error" role="alert">Offers could not load: {offerError}</p>}
          {!offers.length && !offerError && <p className="muted">No offers currently match your basket. You can still enter a code.</p>}
          <div className="offer-list">{offers.map((offer) => <article className={`offer-card ${couponCode === offer.code ? "offer-card--selected" : ""}`} key={offer.id}>
            <div><strong>{offer.code}</strong><span className="offer-saving">Save {money(offer.estimatedDiscount, offer.currencyCode)}</span></div>
            <p>{offer.discountType === discountTypes.percentage ? `${offer.discountValue}% off` : `${money(offer.discountValue, offer.currencyCode)} off`} · {offer.shopName || "All shops"}</p>
            <small>Minimum {money(offer.minimumOrder, offer.currencyCode)} · Ends {dateOnly(offer.endsAt)}</small>
            <Button type="button" variant="secondary" disabled={busy || updating || couponCode === offer.code} onClick={() => applyCoupon(offer.code)}>{couponCode === offer.code ? "Selected" : "Apply offer"}</Button>
          </article>)}</div>
          <FormField label="Have another coupon?"><TextInput maxLength={40} value={couponDraft} disabled={busy || updating} onChange={(event) => setCouponDraft(event.target.value.toUpperCase())} /></FormField>
          <div className="workflow-actions"><Button type="button" variant="secondary" disabled={busy || updating || !couponDraft.trim()} onClick={() => applyCoupon(couponDraft)}>Apply code</Button>{couponCode && <button className="text-button" disabled={busy || updating} onClick={() => applyCoupon("")}>Remove {couponCode}</button>}</div>
        </div>
        <div className="card" aria-live="polite"><h2>Order summary</h2>
          {currentQuote?.pending && <p role="status">Checking totals and availability…</p>}
          {currentQuote?.error && <p className="field__error" role="alert">{currentQuote.error}</p>}
          {!ready && <p className="muted">Select your address and delivery times to see delivery fees and the final total.</p>}
          <dl className="amount-breakdown"><div><dt>Items</dt><dd>{money(currentQuote?.data?.subtotal ?? cart.subtotal, currency)}</dd></div><div><dt>Delivery</dt><dd>{currentQuote?.data ? money(currentQuote.data.deliveryFee, currency) : "To be calculated"}</dd></div><div><dt>Discount {couponCode && `(${couponCode})`}</dt><dd>{currentQuote?.data ? `−${money(currentQuote.data.discountAmount, currency)}` : "To be confirmed"}</dd></div><div className="amount-total"><dt>Grand total</dt><dd>{currentQuote?.data ? money(currentQuote.data.grandTotal, currency) : "To be confirmed"}</dd></div></dl>
          {currentQuote?.data?.tax && <TaxBreakdown tax={currentQuote.data.tax} currency={currency} />}
          <small className="muted">One purchase, {shopIds.length} shop shipment{shopIds.length > 1 ? "s" : ""}. Availability and offers are checked again when you place the order.</small>
        </div>
      </aside></div>}
  </section>;
}
