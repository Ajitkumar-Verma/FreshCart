import { useMemo, useState } from "react";
import { translate } from "../translations";
import { displayText } from "../utils/presentation";
import { ActionMenu } from "./ActionMenu";
import { Button } from "./Button";
import { EmptyState } from "./EmptyState";
import { Icon } from "./Icon";
import { Skeleton } from "./Skeleton";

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
  filters,
  emptyHint,
  getKey = (item) => item.id || item.productId || item.productVariantId,
}) {
  const [query, setQuery] = useState(""),
    [sort, setSort] = useState({ key: "", direction: 1 });
  const visible = useMemo(() => {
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
  }, [items, query, sort, columns]);
  const first = columns[0];
  return (
    <div className="data-grid data-table">
      <div className="data-grid__toolbar">
        <div className="data-grid__title">
          <h3>{title}</h3>
          <small>
            {translate("table.records", { shown: visible.length, total: items.length })}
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
              onChange={(event) => setQuery(event.target.value)}
            />
          </label>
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
                    sort.key === column.key
                      ? sort.direction === 1
                        ? "ascending"
                        : "descending"
                      : "none"
                  }
                >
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
                  {loading ? (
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
    </div>
  );
}
