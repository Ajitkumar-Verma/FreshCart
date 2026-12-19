import { useEffect, useState } from "react";
import { translate } from "../../translations/index.js";
import { Button } from "../Button";
import { FilterPanel } from "../FilterPanel";
import { Icon } from "../Icon";
import { ValidatedForm } from "../ValidatedForm";
import { Checkbox, FormField, Select, TextInput } from "../FormField";

const blankFilters = { categoryId: "", minimumPrice: "", maximumPrice: "", availableOnly: false };

export function activeFilterCount(filters) {
  return [filters.categoryId, filters.minimumPrice, filters.maximumPrice, filters.availableOnly].filter(Boolean).length;
}

/** Search box and the Filters dialog. Search applies as you type; the dialog applies on submit. */
export function FilterBar({ filters, categories, onChange }) {
  const [draft, setDraft] = useState(filters);
  useEffect(() => setDraft(filters), [filters]);

  return (
    <div className="catalog-toolbar">
      <label className="catalog-search">
        <span className="sr-only">{translate("filter.search")}</span>
        <Icon name="search" size={18} />
        <input
          className="input"
          type="search"
          inputMode="search"
          enterKeyHint="search"
          value={filters.search}
          onChange={(event) => onChange({ search: event.target.value })}
          placeholder={translate("filter.placeholder")}
        />
      </label>
      <FilterPanel label={translate("filter.label")} count={activeFilterCount(filters)}>
        {({ close }) => (
          <ValidatedForm
            className="form-grid"
            onSubmit={(event) => {
              event.preventDefault();
              onChange({
                categoryId: draft.categoryId,
                minimumPrice: draft.minimumPrice,
                maximumPrice: draft.maximumPrice,
                availableOnly: draft.availableOnly,
              });
              close();
            }}
          >
            <FormField label={translate("filter.category")}>
              <Select
                name="categoryId"
                value={draft.categoryId}
                onChange={(event) => setDraft({ ...draft, categoryId: event.target.value })}
                options={(categories || []).map((item) => ({ value: item.id || item.categoryId, label: item.name }))}
                placeholder={translate("filter.allCategories")}
              />
            </FormField>
            <FormField label={translate("filter.minimum")}>
              <TextInput
                name="minimumPrice"
                type="number"
                inputMode="decimal"
                min="0"
                step="0.01"
                max={draft.maximumPrice || undefined}
                value={draft.minimumPrice}
                onChange={(event) => setDraft({ ...draft, minimumPrice: event.target.value })}
              />
            </FormField>
            <FormField label={translate("filter.maximum")}>
              <TextInput
                name="maximumPrice"
                type="number"
                inputMode="decimal"
                step="0.01"
                min={draft.minimumPrice || 0}
                value={draft.maximumPrice}
                onChange={(event) => setDraft({ ...draft, maximumPrice: event.target.value })}
              />
            </FormField>
            <Checkbox
              label={translate("filter.available")}
              checked={draft.availableOnly}
              onChange={(event) => setDraft({ ...draft, availableOnly: event.target.checked })}
            />
            <div className="modal__actions form-grid__wide">
              <Button
                variant="secondary"
                onClick={() => {
                  onChange(blankFilters);
                  close();
                }}
              >
                {translate("filter.reset")}
              </Button>
              <Button type="submit">{translate("filter.apply")}</Button>
            </div>
          </ValidatedForm>
        )}
      </FilterPanel>
    </div>
  );
}

/** Removable chips for every filter in use. */
export function ActiveFilters({ filters, categories, onChange }) {
  const category = (categories || []).find((item) => (item.id || item.categoryId) === filters.categoryId);
  const chips = [
    filters.search && { key: "search", label: translate("store.filter.search", { value: filters.search }), clear: { search: "" } },
    filters.categoryId && { key: "categoryId", label: category?.name || translate("filter.category"), clear: { categoryId: "" } },
    filters.minimumPrice && { key: "minimumPrice", label: translate("store.filter.from", { value: filters.minimumPrice }), clear: { minimumPrice: "" } },
    filters.maximumPrice && { key: "maximumPrice", label: translate("store.filter.upTo", { value: filters.maximumPrice }), clear: { maximumPrice: "" } },
    filters.availableOnly && { key: "availableOnly", label: translate("filter.available"), clear: { availableOnly: false } },
  ].filter(Boolean);
  if (!chips.length) return null;

  return (
    <div className="active-filters" aria-label={translate("filter.applied")}>
      {chips.map((chip) => (
        <button
          type="button"
          key={chip.key}
          className="filter-chip filter-chip--applied"
          aria-label={translate("store.filter.remove", { name: chip.label })}
          onClick={() => onChange(chip.clear)}
        >
          {chip.label}
          <Icon name="close" size={14} />
        </button>
      ))}
      <button
        type="button"
        className="text-button"
        onClick={() => onChange({ search: "", ...blankFilters })}
      >
        {translate("store.filter.clearAll")}
      </button>
    </div>
  );
}
