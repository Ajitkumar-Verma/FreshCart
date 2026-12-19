import { translate } from "../../translations";
import { FilterPanel } from "../FilterPanel";
import { FormField, Select } from "../FormField";

/** A FilterPanel holding one status dropdown. `options` is [{ value, label }]; an empty value means all. */
export function StatusFilter({ value, onChange, options, label = translate("mgmt.common.statusFilter") }) {
  return (
    <FilterPanel count={value === "" || value == null ? 0 : 1}>
      <FormField label={label}>
        <Select
          value={value}
          onChange={(event) => onChange(event.target.value)}
          options={options}
          placeholder={translate("mgmt.common.allStatuses")}
        />
      </FormField>
    </FilterPanel>
  );
}
