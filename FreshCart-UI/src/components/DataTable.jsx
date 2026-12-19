import { useMemo, useState } from "react";
import { translate } from "../translations";
import { displayText } from "../utils/presentation";
import { ActionMenu } from "./ActionMenu";
import { Button } from "./Button";
import { EmptyState } from "./EmptyState";
import { Icon } from "./Icon";
import { Pager } from "./Pager";
import { Select } from "./Select";
import { Skeleton } from "./Skeleton";

const rowChoices = [10, 20, 50, 100];

/**
 * Header sort control of a server-paged column: first click ascending, second descending, third back to the default
 * order. Only columns that declare `sortKey` get it.
 */
function nextSort(server, key) {
  if (server.sort !== key) return [key, "asc"];
  return server.direction === "asc" ? [key, "desc"] : ["", ""];
}

export function DataTable({
  title,
  items = [],
  columns,
  actions,
  onRowClick,
  onAdd,
  addLabel = translate("table.addNew"),
  toolbarActions,
  loading = false,
  server,
  filters,
  emptyHint,
  getKey = (item) => item.id || item.productId || item.productVariantId,
}) {
  const [clientQuery, setQuery] = useState(""),
    [sort, setSort] = useState({ key: "", direction: 1 });
  // Server mode: the parent owns the search text, the sort, the page and the rows; nothing is filtered or sorted here.
  const query = server ? server.query || "" : clientQuery;
  const isLoading = server ? server.loading : loading;
  const visible = useMemo(() => {
    if (server) return items;
    const matches = items.filter((item) =>
      columns.some((column) =>
        displayText(column.value(item))
          .toLowerCase()
          .includes(query.toLowerCase()),
      ),
    );
    if (sort.key) {
      const column = columns.find((entry) => entry.key === sort.key);
      if (column)
        matches.sort(
          (a, b) =>
            String(column.value(a) ?? "").localeCompare(
              String(column.value(b) ?? ""),
              undefined,
              { numeric: true },
            ) * sort.direction,
        );
    }
    return matches;
  }, [items, query, sort, columns, server]);
  const first = columns[0];
  const total = server?.totalCount ?? 0;
  const firstRow = visible.length ? (server?.page - 1) * server?.pageSize + 1 : 0;
  const sortable = server ? columns.filter((column) => column.sortKey) : [];
  const totalPages = server ? Math.max(1, Math.ceil(total / server.pageSize)) : 0;
  return (
    <div className="data-grid data-table">
      <div className="data-grid__toolbar">
        <div className="data-grid__title">
          <h3>{title}</h3>
          <small>
            {server
              ? total
                ? translate("table.range", { from: firstRow, to: firstRow + visible.length - 1, total })
                : translate("table.records", { shown: 0, total: 0 })
              : translate("table.records", { shown: visible.length, total: items.length })}
          </small>
        </div>
        <div className="data-grid__controls">
          <label className="grid-search">
            <span className="sr-only">{translate("table.search", { title })}</span>
            <Icon name="search" size={18} />
            <input
              className="input"
              type="search"
              placeholder={translate("table.search", { title: title.toLowerCase() })}
              value={query}
              onChange={(event) => (server ? server.onQueryChange(event.target.value) : setQuery(event.target.value))}
            />
          </label>
          {sortable.length > 0 && (
            <div className="grid-sort">
              <Select
                prefix={translate("table.sortBy")}
                aria-label={translate("table.sortBy")}
                value={server.sort}
                onChange={(event) => server.onSortChange(event.target.value, "asc")}
                options={sortable.map((column) => ({ value: column.sortKey, label: column.label }))}
                placeholder={translate("table.sortDefault")}
              />
              {server.sort && (
                <Button
                  variant="secondary"
                  aria-label={translate(server.direction === "desc" ? "table.sortDescending" : "table.sortAscending")}
                  onClick={() => server.onSortChange(server.sort, server.direction === "desc" ? "asc" : "desc")}
                >
                  <span aria-hidden="true">{server.direction === "desc" ? "↓" : "↑"}</span>
                </Button>
              )}
            </div>
          )}
          {filters}
          {toolbarActions}
          {onAdd && (
            <Button icon="plus" onClick={onAdd}>
              {addLabel}
            </Button>
          )}
        </div>
      </div>
      <div className="data-grid__scroll">
        <table>
          <caption className="sr-only">{title}</caption>
          <thead>
            <tr>
              {columns.map((column) => (
                <th
                  key={column.key}
                  scope="col"
                  style={{ width: column.width || undefined }}
                  aria-sort={
                    server
                      ? column.sortKey && server.sort === column.sortKey
                        ? server.direction === "desc"
                          ? "descending"
                          : "ascending"
                        : "none"
                      : sort.key === column.key
                        ? sort.direction === 1
                          ? "ascending"
                          : "descending"
                        : "none"
                  }
                >
                  {server ? (
                    column.sortKey ? (
                      <button type="button" onClick={() => server.onSortChange(...nextSort(server, column.sortKey))}>
                        {column.label}{" "}
                        <span aria-hidden="true">
                          {server.sort === column.sortKey ? (server.direction === "desc" ? "↓" : "↑") : "↕"}
                        </span>
                      </button>
                    ) : (
                      column.label
                    )
                  ) : (
                    <button
                      type="button"
                      onClick={() =>
                        setSort({
                          key: column.key,
                          direction: sort.key === column.key ? -sort.direction : 1,
                        })
                      }
                    >
                      {column.label}{" "}
                      <span aria-hidden="true">
                        {sort.key === column.key
                          ? sort.direction === 1
                            ? "↑"
                            : "↓"
                          : "↕"}
                      </span>
                    </button>
                  )}
                </th>
              ))}
              {actions && (
                <th scope="col" className="grid-actions-heading">
                  <span className="sr-only">{translate("table.actions")}</span>
                </th>
              )}
            </tr>
          </thead>
          <tbody>
            {visible.map((item) => (
              <tr
                key={getKey(item)}
                className={onRowClick ? "data-grid__row--interactive" : ""}
                onClick={(event) => {
                  if (!event.target.closest("button,input,select,a"))
                    onRowClick?.(item);
                }}
              >
                {columns.map((column, index) => (
                  <td
                    key={column.key}
                    data-label={column.label}
                    className={index === 0 ? "cell-primary" : ""}
                    title={displayText(column.value(item))}
                  >
                    {index === 0 && onRowClick ? (
                      <button
                        type="button"
                        className="grid-name"
                        onClick={() => onRowClick(item)}
                      >
                        {column.render
                          ? column.render(item)
                          : displayText(column.value(item))}
                      </button>
                    ) : column.render ? (
                      column.render(item)
                    ) : (
                      displayText(column.value(item))
                    )}
                  </td>
                ))}
                {actions && (
                  <td className="grid-actions cell-menu">
                    <ActionMenu
                      label={displayText(first.value(item))}
                      actions={actions(item)}
                    />
                  </td>
                )}
              </tr>
            ))}
            {!visible.length && (
              <tr className="data-grid__empty">
                <td colSpan={columns.length + (actions ? 1 : 0)}>
                  {isLoading ? (
                    <div className="data-grid__loading" role="status">
                      <Skeleton height={14} width="60%" />
                      <Skeleton height={14} width="85%" />
                      <Skeleton height={14} width="45%" />
                      <span className="sr-only">{translate("common.loading")}</span>
                    </div>
                  ) : query ? (
                    <EmptyState title={translate("table.noMatches")} icon="search" />
                  ) : (
                    <EmptyState hint={emptyHint} />
                  )}
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
      {server && (total > 0 || server.page > 1) && (
        <div className="data-grid__footer">
          <div className="grid-rows scope-field">
            <Select
              prefix={translate("table.rows")}
              aria-label={translate("table.rowsPerPage")}
              value={String(server.pageSize)}
              onChange={(event) => server.onPageSizeChange(Number(event.target.value))}
            >
              {rowChoices.map((value) => (
                <option key={value} value={String(value)}>
                  {value}
                </option>
              ))}
            </Select>
          </div>
          <Pager
            page={server.page}
            totalPages={totalPages}
            hasMore={server.hasMore}
            loading={server.loading}
            onChange={server.onPageChange}
          />
        </div>
      )}
    </div>
  );
}
