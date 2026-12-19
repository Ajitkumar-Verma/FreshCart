import { useId } from "react";
import { translate } from "../../translations";
import { Select } from "../Select";

/** Labelled searchable shop picker shown above shop-scoped management lists. */
export function ScopeSelect({ shops, value, onChange, label = translate("mgmt.scope.shop"), placeholder, disabled, allowAll = false }) {
  const id = useId();
  return (
    <div className="scope-field">
      <label className="field__label" htmlFor={id}>
        {label}
      </label>
      <Select
        id={id}
        value={value}
        disabled={disabled}
        onChange={(event) => onChange(event.target.value)}
        options={shops.map((shop) => ({ value: shop.id, label: shop.name }))}
        placeholder={placeholder ?? (allowAll ? translate("mgmt.scope.allShops") : translate("mgmt.scope.chooseShop"))}
      />
    </div>
  );
}
