import { translate } from "../../translations/index.js";

/** Horizontally scrolling category chips. value is the selected category id ("" = all). */
export function CategoryChips({ categories = [], value = "", onChange }) {
  if (!categories.length) return null;
  return (
    <div className="chip-scroller" role="group" aria-label={translate("filter.category")}>
      <button
        type="button"
        className={"filter-chip" + (value === "" ? " is-active" : "")}
        aria-pressed={value === ""}
        onClick={() => onChange("")}
      >
        {translate("filter.allCategories")}
      </button>
      {categories.map((category) => {
        const id = category.id || category.categoryId;
        return (
          <button
            type="button"
            key={id}
            className={"filter-chip" + (value === id ? " is-active" : "")}
            aria-pressed={value === id}
            onClick={() => onChange(value === id ? "" : id)}
          >
            {category.name}
          </button>
        );
      })}
    </div>
  );
}
