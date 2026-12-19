import { gstStates } from "../../config/gstStates";
import { translate } from "../../translations";
import { Icon } from "../Icon";
import { StatusChip } from "../StatusChip";

/** Full address read-out for the details modal. */
export function AddressSummary({ address }) {
  const state = gstStates.find((entry) => entry.value === address.stateCode)?.label;
  return (
    <div className="acct-address-summary">
      <div className="row">
        <h3>{address.label}</h3>
        {address.isDefault && <StatusChip tone="success">{translate("acct.address.default")}</StatusChip>}
      </div>
      <dl className="acct-facts">
        <div><dt>{translate("acct.address.recipient")}</dt><dd>{address.recipientName}</dd></div>
        <div><dt>{translate("acct.address.phone")}</dt><dd>{address.phone}</dd></div>
        <div>
          <dt>{translate("acct.address.location")}</dt>
          <dd>
            {address.addressLine}
            <br />
            {address.city}, {state} {address.postalCode}
          </dd>
        </div>
        {address.deliveryInstructions && (
          <div><dt>{translate("acct.address.instructions")}</dt><dd>{address.deliveryInstructions}</dd></div>
        )}
      </dl>
      <p className="muted acct-address-summary__note"><Icon name="info" size={16} /> {translate("acct.address.retained")}</p>
    </div>
  );
}
