import { translate } from "../translations";
import { Button } from "./Button";
import { Icon } from "./Icon";
import { Pager } from "./Pager";
import { Select } from "./Select";

const rowChoices = [10, 20, 50, 100];

/**
 * Search box, sort select and optional filters above a server-paged list of cards (the card counterpart of the
 * `DataTable` server mode). `list` is the object `useListQuery` returns; `sorts` is `[{ value, label }]`.
 */
export function CardListControls({ list, title, sorts = [], children }) {
  return (
    <div className="card-list-controls">
      <label className="grid-search">
        <span className="sr-only">{translate("table.search", { title })}</span>
        <Icon name="search" size={18} />
        <input
          className="input"
          type="search"
          placeholder={translate("table.search", { title: title.toLowerCase() })}
          value={list.query}
          onChange={(event) => list.setQuery(event.target.value)}
        />
      </label>
      {sorts.length > 0 && (
        <div className="card-list-controls__sort">
          <Select
            prefix={translate("table.sortBy")}
            aria-label={translate("table.sortBy")}
            value={list.sort}
            onChange={(event) => list.setSort(event.target.value, "asc")}
            options={sorts}
            placeholder={translate("table.sortDefault")}
          />
          {list.sort && (
            <Button
              variant="secondary"
              aria-label={translate(list.direction === "desc" ? "table.sortDescending" : "table.sortAscending")}
              onClick={() => list.setSort(list.sort, list.direction === "desc" ? "asc" : "desc")}
            >
              <span aria-hidden="true">{list.direction === "desc" ? "↓" : "↑"}</span>
            </Button>
          )}
        </div>
      )}
      {children}
    </div>
  );
}

/** "x-y of N", rows per page and the pager under a server-paged list of cards. Renders nothing for an empty first page. */
export function CardListFooter({ list }) {
  if (!(list.totalCount > 0 || list.page > 1)) return null;
  const from = (list.page - 1) * list.pageSize + 1;
  return (
    <div className="data-grid__footer card-list-footer">
      <small className="card-list-range">
        {list.totalCount ? translate("table.range", { from, to: from + list.items.length - 1, total: list.totalCount }) : ""}
      </small>
      <div className="grid-rows scope-field">
        <Select
          prefix={translate("table.rows")}
          aria-label={translate("table.rowsPerPage")}
          value={String(list.pageSize)}
          onChange={(event) => list.setPageSize(Number(event.target.value))}
        >
          {rowChoices.map((value) => (
            <option key={value} value={String(value)}>
              {value}
            </option>
          ))}
        </Select>
      </div>
      <Pager
        page={list.page}
        totalPages={Math.max(1, Math.ceil(list.totalCount / list.pageSize))}
        hasMore={list.hasMore}
        loading={list.loading}
        onChange={list.setPage}
      />
    </div>
  );
}
