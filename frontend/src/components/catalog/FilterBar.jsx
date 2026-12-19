import { translate } from "../../translations";
import { useEffect, useState } from "react";
import { FilterDialog } from "../ui/FilterDialog";
import { FormField, Select, TextInput, Checkbox } from "../ui/FormField";
export function FilterBar({ filters, categories, onChange }) {
  const [draft, setDraft] = useState(filters);
  useEffect(() => setDraft(filters), [filters]);
  return (
    <div className="catalog-toolbar">
      <label className="catalog-search">
        <span className="sr-only">{translate("filter.search")}</span>
        <TextInput
          type="search"
          value={filters.search}
          onChange={(event) => onChange({ search: event.target.value })}
          placeholder={translate("filter.placeholder")}
        />
      </label>
      <FilterDialog
        label={translate("filter.label")}
        active={Boolean(
          filters.categoryId ||
            filters.minimumPrice ||
            filters.maximumPrice ||
            filters.availableOnly,
        )}
      >
        <form
          className="form-grid"
          onSubmit={(event) => {
            event.preventDefault();
            onChange({
              categoryId: draft.categoryId,
              minimumPrice: draft.minimumPrice,
              maximumPrice: draft.maximumPrice,
              availableOnly: draft.availableOnly,
            });
          }}
        >
          <FormField label={translate("filter.category")}>
            <Select
              value={draft.categoryId}
              onChange={(event) =>
                setDraft({ ...draft, categoryId: event.target.value })
              }
              options={(categories || []).map((item) => ({
                value: item.id || item.categoryId,
                label: item.name,
              }))}
              placeholder={translate("filter.allCategories")}
            />
          </FormField>
          <FormField label={translate("filter.minimum")}>
            <TextInput
              type="number"
              min="0"
              max={draft.maximumPrice || undefined}
              value={draft.minimumPrice}
              onChange={(event) =>
                setDraft({ ...draft, minimumPrice: event.target.value })
              }
            />
          </FormField>
          <FormField label={translate("filter.maximum")}>
            <TextInput
              type="number"
              min={draft.minimumPrice || 0}
              value={draft.maximumPrice}
              onChange={(event) =>
                setDraft({ ...draft, maximumPrice: event.target.value })
              }
            />
          </FormField>
          <Checkbox
            label={translate("filter.available")}
            checked={draft.availableOnly}
            onChange={(event) =>
              setDraft({ ...draft, availableOnly: event.target.checked })
            }
          />
          <div className="workflow-actions">
            <button className="button button--primary">{translate("filter.apply")}</button>
            <button
              type="button"
              className="button button--secondary"
              onClick={() =>
                onChange({
                  categoryId: "",
                  minimumPrice: "",
                  maximumPrice: "",
                  availableOnly: false,
                })
              }
            >
              Reset
            </button>
          </div>
        </form>
      </FilterDialog>
    </div>
  );
}
