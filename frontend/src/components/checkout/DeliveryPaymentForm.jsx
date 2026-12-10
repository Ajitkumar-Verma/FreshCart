import { Button } from "../../components/ui/Button";
import { FormField, Select, TextInput } from "../../components/ui/FormField";
import { deliveryAdvanceDays } from "../../constants/commerce";
import { routes } from "../../constants/routes";
import { localDate } from "../../utils/format";
export function DeliveryPaymentForm({
  addressId,
  addresses,
  branches,
  branchesLoading,
  busy,
  checkout,
  choose,
  currentQuote,
  date,
  deliveryCoverage,
  onAddressChange,
  onNavigate,
  paymentAvailability,
  paymentError,
  paymentMethod,
  selection,
  setDate,
  setPaymentMethod,
  setSelection,
  shopIds,
  shops,
  slots,
  updating,
}) {
  return (
    <form
      id="checkout-form"
      className="form-card checkout-form"
      onSubmit={checkout}
    >
      <fieldset disabled={busy || updating} className="checkout-fieldset">
        <legend>Delivery & payment</legend>
        <FormField label="Deliver to">
          <Select
            required
            value={addressId}
            onChange={(event) => onAddressChange(event.target.value)}
            options={addresses.map((address) => ({
              value: address.id,
              label: `${address.label} · ${address.addressLine}, ${address.city} ${address.postalCode}`,
            }))}
            placeholder="Choose address"
          />
        </FormField>
        {!addresses.length && (
          <p>
            Add a delivery address to continue.{" "}
            <button
              type="button"
              className="text-button"
              onClick={() => onNavigate(routes.addresses)}
            >
              Manage addresses
            </button>
          </p>
        )}
        {addressId &&
          (deliveryCoverage?.addressId !== addressId ||
            deliveryCoverage?.loading) && (
            <p className="muted" role="status">
              Checking which shop branches deliver to this address…
            </p>
          )}
        {addressId &&
          deliveryCoverage?.addressId === addressId &&
          deliveryCoverage?.error && (
            <p className="field__error" role="alert">
              Could not check delivery coverage: {deliveryCoverage.error}
            </p>
          )}
        <FormField label="Delivery date">
          <TextInput
            required
            type="date"
            min={localDate()}
            max={localDate(deliveryAdvanceDays)}
            value={date}
            onChange={(event) => {
              setDate(event.target.value);
              setSelection((current) =>
                Object.fromEntries(
                  Object.entries(current).map(([id, value]) => [
                    id,
                    {
                      ...value,
                      slotId: "",
                    },
                  ]),
                ),
              );
            }}
          />
        </FormField>
        {shopIds.map((shopId, index) => {
          const coverageIsCurrent = deliveryCoverage?.addressId === addressId;
          const coverageError =
            coverageIsCurrent && Boolean(deliveryCoverage?.error);
          const eligibleBranches = coverageIsCurrent
            ? (branches[shopId] || []).filter((branch) =>
                deliveryCoverage?.zones?.some(
                  (zone) => zone.shopBranchId === branch.id,
                ),
              )
            : [];
          return (
            <div className="delivery-choice" key={shopId}>
              <h3>
                {shops.find((shop) => shop.id === shopId)?.name ||
                  `Shop ${index + 1}`}
              </h3>
              <FormField label="Dispatch branch">
                <Select
                  required
                  disabled={
                    !addressId ||
                    !coverageIsCurrent ||
                    deliveryCoverage?.loading ||
                    coverageError ||
                    branchesLoading?.[shopId] ||
                    !eligibleBranches.length
                  }
                  value={selection[shopId]?.branchId || ""}
                  onChange={(event) =>
                    choose(shopId, {
                      branchId: event.target.value,
                      slotId: "",
                    })
                  }
                  options={eligibleBranches.map((branch) => ({
                    value: branch.id,
                    label: `${branch.name} · ${branch.city}`,
                  }))}
                  placeholder="Choose branch"
                />
              </FormField>
              {addressId &&
                coverageIsCurrent &&
                !deliveryCoverage?.loading &&
                !coverageError &&
                !branchesLoading?.[shopId] &&
                !eligibleBranches.length && (
                  <p className="field__error">
                    This shop does not deliver to the selected address. Choose
                    another address or remove this shop’s products from your
                    order.
                  </p>
                )}
              {coverageError && (
                <p className="field__error">
                  Delivery options are unavailable until the address coverage
                  check succeeds.
                </p>
              )}
              <FormField label="Available delivery time">
                <Select
                  required
                  disabled={!selection[shopId]?.branchId}
                  value={selection[shopId]?.slotId || ""}
                  onChange={(event) =>
                    choose(shopId, {
                      slotId: event.target.value,
                    })
                  }
                  options={(slots[shopId] || [])
                    .filter((slot) => slot.availableCapacity > 0)
                    .map((slot) => ({
                      value: slot.id,
                      label: `${String(slot.startsAt).slice(0, 5)}–${String(slot.endsAt).slice(0, 5)} · ${slot.availableCapacity} spots`,
                    }))}
                  placeholder="Choose a time"
                />
              </FormField>
              {selection[shopId]?.branchId &&
                slots[shopId] &&
                !slots[shopId].some((slot) => slot.availableCapacity > 0) && (
                  <p className="muted">
                    No delivery times are available. Choose another branch or
                    date.
                  </p>
                )}
            </div>
          );
        })}
        <p>
          <button
            type="button"
            className="text-button"
            onClick={() => onNavigate(routes.addresses)}
          >
            Manage / update delivery addresses
          </button>
        </p>
        <FormField label="Payment method">
          <select
            className="input"
            value={paymentMethod}
            onChange={(event) => setPaymentMethod(event.target.value)}
          >
            <option value="0">Cash on delivery</option>
            <option
              value="1"
              disabled={!paymentAvailability?.razorpayAvailable}
            >
              Pay online with Razorpay
              {!paymentAvailability?.razorpayAvailable ? " (unavailable)" : ""}
            </option>
          </select>
        </FormField>
        {!paymentAvailability?.razorpayAvailable && (
          <p className="muted">
            {paymentError
              ? `Payment availability could not load: ${paymentError}`
              : "Online payment is not configured. Cash on delivery is available."}
          </p>
        )}
      </fieldset>
      <Button type="submit" disabled={busy || updating || !currentQuote?.data}>
        {busy ? "Placing order…" : "Place order"}
      </Button>
    </form>
  );
}
