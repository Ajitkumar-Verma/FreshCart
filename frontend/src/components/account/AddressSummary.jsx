import { gstStates } from "../../constants/gstStates";
export function AddressSummary({ address }) {
  const state = gstStates.find(
    (entry) => entry.value === address.stateCode,
  )?.label;
  return (
    <div className="address-summary">
      <h2>
        {address.label}
        {address.isDefault && <span className="address-default">Default</span>}
      </h2>
      <p>
        <strong>{address.recipientName}</strong>
      </p>
      <p>{address.addressLine}</p>
      <p>
        {address.city}, {state} {address.postalCode}
      </p>
      <p>{address.phone}</p>
      {address.deliveryInstructions && (
        <p>
          <strong>Delivery instructions:</strong> {address.deliveryInstructions}
        </p>
      )}
    </div>
  );
}
