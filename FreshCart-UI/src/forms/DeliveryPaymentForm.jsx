import { AddressStep } from "../components/checkout/AddressStep";
import { DeliveryStep } from "../components/checkout/DeliveryStep";
import { PaymentStep } from "../components/checkout/PaymentStep";
import { ReviewStep } from "../components/checkout/ReviewStep";
import { ValidatedForm } from "../components/ValidatedForm";

/**
 * The checkout form: one panel per step (address, delivery, payment, review). The place order button lives in
 * the page's action bar and submits this form through form="checkout-form". Enter never submits from a field,
 * so applying a coupon or points cannot place the order by accident.
 */
export function DeliveryPaymentForm({
  step,
  checkout,
  fieldErrors,
  onAddAddress,
  onEditAddress,
  onEditStep,
  savings,
  review,
  ...state
}) {
  const address = state.addresses.find((item) => item.id === state.addressId);
  return (
    <ValidatedForm
      id="checkout-form"
      className="checkout-form"
      errors={fieldErrors}
      onSubmit={checkout}
      onKeyDown={(event) => {
        if (event.key === "Enter" && event.target.tagName === "INPUT") event.preventDefault();
      }}
    >
      {step === 0 && (
        <AddressStep
          addresses={state.addresses}
          addressId={state.addressId}
          deliveryCoverage={state.deliveryCoverage}
          onAddressChange={state.onAddressChange}
          onAdd={onAddAddress}
          onEdit={onEditAddress}
        />
      )}
      {step === 1 && (
        <DeliveryStep
          addressId={state.addressId}
          branches={state.branches}
          branchesLoading={state.branchesLoading}
          choose={state.choose}
          date={state.date}
          deliveryCoverage={state.deliveryCoverage}
          selection={state.selection}
          setDate={state.setDate}
          setSelection={state.setSelection}
          shopIds={state.shopIds}
          shops={state.shops}
          slots={state.slots}
        />
      )}
      {step === 2 && (
        <PaymentStep
          paymentAvailability={state.paymentAvailability}
          paymentError={state.paymentError}
          paymentMethod={state.paymentMethod}
          setPaymentMethod={state.setPaymentMethod}
        >
          {savings}
        </PaymentStep>
      )}
      {step === 3 && (
        <ReviewStep
          address={address}
          branches={state.branches}
          date={state.date}
          onEditStep={onEditStep}
          paymentMethod={state.paymentMethod}
          selection={state.selection}
          shopIds={state.shopIds}
          shops={state.shops}
        >
          {review}
        </ReviewStep>
      )}
    </ValidatedForm>
  );
}
