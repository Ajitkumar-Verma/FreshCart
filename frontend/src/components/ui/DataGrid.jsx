import { useMemo, useState } from "react";
import { ActionMenu } from "./ActionMenu";
import { displayText } from "../../utils/presentation";
export function DataGrid({
  title,
  items = [],
  columns,
  actions,
  onRowClick,
  onAdd,
  toolbarActions,
  loading = false,
  filters,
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
  return (
    <div className="data-grid">
      <div className="data-grid__toolbar">
        <div className="data-grid__title">
          <h3>{title}</h3>
          <small>
            {visible.length} of {items.length} records
          </small>
        </div>
        <div className="data-grid__controls">
          <label className="grid-search">
            <span className="sr-only">Search {title}</span>
            <input
              className="input"
              type="search"
              placeholder={"Search " + title.toLowerCase()}
              value={query}
              onChange={(event) => setQuery(event.target.value)}
            />
          </label>
          {filters}
          {toolbarActions}
          {onAdd && (
            <button
              type="button"
              className="button button--primary"
              onClick={onAdd}
            >
              + Add new
            </button>
          )}
        </div>
      </div>
      <div className="data-grid__scroll">
        <table>
          <caption className="sr-only">{title}</caption>
          <colgroup>
            {columns.map((column) => (
              <col
                key={column.key}
                style={{ width: column.width || undefined }}
              />
            ))}
            {actions && <col style={{ width: 64 }} />}
          </colgroup>
          <thead>
            <tr>
              {columns.map((column) => (
                <th
                  key={column.key}
                  scope="col"
                  aria-sort={
                    sort.key === column.key
                      ? sort.direction === 1
                        ? "ascending"
                        : "descending"
                      : "none"
                  }
                >
                  <button
                    onClick={() =>
                      setSort({
                        key: column.key,
                        direction:
                          sort.key === column.key ? -sort.direction : 1,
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
                  Actions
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
                  <td key={column.key} title={displayText(column.value(item))}>
                    {index === 0 && onRowClick ? (
                      <button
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
                  <td className="grid-actions">
                    <ActionMenu
                      label={displayText(columns[0].value(item))}
                      actions={actions(item)}
                    />
                  </td>
                )}
              </tr>
            ))}
            {!visible.length && (
              <tr className="data-grid__empty">
                <td colSpan={columns.length + (actions ? 1 : 0)}>
                  <span role="status">
                    {loading
                      ? "Loading records…"
                      : query
                        ? "No records match your search."
                        : "No records yet."}
                  </span>
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}
