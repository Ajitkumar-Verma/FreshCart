import { useId } from "react";
import { translate } from "../../translations";
import { Select } from "../Select";

/**
 * Searchable shop (or branch, product) picker for management toolbars. The label sits inside the trigger as a small
 * prefix ("Shop  All shops") and stays the accessible name, so every toolbar control shares one height and baseline.
 */
export function ScopeSelect({ shops, value, onChange, label = translate("mgmt.scope.shop"), placeholder, disabled, allowAll = false }) {
  const id = useId();
  return (
    <div className="scope-field">
      <span className="sr-only" id={id + "-label"}>
        {label}
      </span>
      <Select
        id={id}
        aria-labelledby={id + "-label"}
        prefix={label}
        value={value}
        disabled={disabled}
        onChange={(event) => onChange(event.target.value)}
        options={shops.map((shop) => ({ value: shop.id, label: shop.name }))}
        placeholder={placeholder ?? (allowAll ? translate("mgmt.scope.allShops") : translate("mgmt.scope.chooseShop"))}
      />
    </div>
  );
}
