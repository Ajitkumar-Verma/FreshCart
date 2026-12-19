import { gstStates } from "../../config/gstStates";
import { translate } from "../../translations/index.js";
import { Button } from "../Button";
import { EmptyState } from "../EmptyState";
import { Icon } from "../Icon";
import { StatusChip } from "../StatusChip";

const stateName = (code) => {
  const found = gstStates.find((state) => (Array.isArray(state) ? state[0] : state.value) === code);
  return Array.isArray(found) ? found[1] : found?.label || "";
};

/** Step 1: pick a saved address (radio cards) or add / edit one in a dialog. */
export function AddressStep({ addresses, addressId, deliveryCoverage, onAddressChange, onAdd, onEdit }) {
  const checking = addressId && (deliveryCoverage?.addressId !== addressId || deliveryCoverage?.loading);
  const failed = addressId && deliveryCoverage?.addressId === addressId && deliveryCoverage?.error;
  return (
    <div className="step-panel">
      <div className="step-panel__heading">
        <div>
          <h2>{translate("store.checkout.addressTitle")}</h2>
          <p className="muted">{translate("store.checkout.addressHint")}</p>
        </div>
        <Button variant="secondary" size="small" icon="plus" onClick={onAdd}>
          {translate("store.address.addTitle")}
        </Button>
      </div>
      {addresses.length ? (
        <div className="choice-grid" role="radiogroup" aria-label={translate("store.checkout.addressTitle")}>
          {addresses.map((address) => (
            <label key={address.id} className={"choice-card" + (address.id === addressId ? " is-selected" : "")}>
              <input
                type="radio"
                name="addressId"
                value={address.id}
                checked={address.id === addressId}
                onChange={() => onAddressChange(address.id)}
              />
              <span className="choice-card__body">
                <span className="choice-card__title">
                  <Icon name="pin" size={16} /> {address.label}
                  {address.isDefault && <StatusChip tone="success" dot={false}>{translate("store.address.default")}</StatusChip>}
                </span>
                <span>{address.recipientName} · {address.phone}</span>
                <span className="muted">
                  {address.addressLine}, {address.city}
                  {stateName(address.stateCode) && ", " + stateName(address.stateCode)} {address.postalCode}
                </span>
              </span>
              <button
                type="button"
                className="text-button choice-card__edit"
                onClick={(event) => {
                  event.preventDefault();
                  onEdit(address);
                }}
              >
                <Icon name="edit" size={16} /> {translate("store.address.edit")}
              </button>
            </label>
          ))}
        </div>
      ) : (
        <EmptyState icon="pin" hint={translate("store.checkout.noAddress")}>
          <Button onClick={onAdd}>{translate("store.address.addTitle")}</Button>
        </EmptyState>
      )}
      {checking && <p className="muted" role="status">{translate("store.checkout.checkingCoverage")}</p>}
      {failed && <p className="field__error" role="alert">{translate("store.checkout.coverageFailed", { message: deliveryCoverage.error })}</p>}
    </div>
  );
}
