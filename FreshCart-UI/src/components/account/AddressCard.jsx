import { gstStates } from "../../config/gstStates";
import { translate } from "../../translations";
import { ActionMenu } from "../ActionMenu";
import { Icon } from "../Icon";
import { StatusChip } from "../StatusChip";

/** One saved address as a card; the whole card opens the details modal. */
export function AddressCard({ address, onView, onEdit, onDelete, onMakeDefault }) {
  const state = gstStates.find((entry) => entry.value === address.stateCode)?.label;
  return (
    <article className={"card acct-address" + (address.isDefault ? " is-default" : "")}>
      <header className="acct-address__head">
        <span className="acct-address__icon"><Icon name="pin" size={20} /></span>
        <h2>{address.label}</h2>
        {address.isDefault && <StatusChip tone="success">{translate("acct.address.default")}</StatusChip>}
        <ActionMenu
          label={address.label}
          actions={[
            { label: translate("acct.viewDetails"), onClick: () => onView(address) },
            { label: translate("acct.edit"), onClick: () => onEdit(address) },
            !address.isDefault && { label: translate("acct.address.makeDefaultShort"), onClick: () => onMakeDefault(address) },
            { label: translate("acct.delete"), danger: true, onClick: () => onDelete(address) },
          ]}
        />
      </header>
      <button type="button" className="acct-address__body" onClick={() => onView(address)}>
        <strong>{address.recipientName}</strong>
        <span>{address.addressLine}</span>
        <span>{address.city}, {state} {address.postalCode}</span>
        <span className="muted">{address.phone}</span>
      </button>
      {!address.isDefault && (
        <button type="button" className="text-button" onClick={() => onMakeDefault(address)}>
          {translate("acct.address.makeDefaultShort")}
        </button>
      )}
    </article>
  );
}
