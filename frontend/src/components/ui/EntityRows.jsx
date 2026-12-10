import { useState } from "react";
import { DataGrid } from "./DataGrid";
import { Modal } from "./Modal";
import { ConfirmDialog } from "./ConfirmDialog";
import { EntityDetails } from "./EntityDetails";
export function EntityRows({
  items,
  title,
  label,
  detail,
  onEdit,
  onDelete,
  extra,
  rowActions,
  columns,
  toolbarActions,
  filters,
  detailFields,
  context = {},
  loading = false,
}) {
  const [view, setView] = useState(null),
    [remove, setRemove] = useState(null),
    [more, setMore] = useState(null);
  return (
    <div className="management-panel">
      <DataGrid
        loading={loading}
        toolbarActions={toolbarActions}
        filters={filters}
        title={title}
        items={items}
        columns={
          columns || [
            { key: "name", label: "Name", value: label },
            { key: "details", label: "Details", value: detail },
          ]
        }
        onRowClick={onEdit || setView}
        actions={(item) => [
          { label: "View details", onClick: () => setView(item) },
          onEdit && {
            label: "Edit",
            disabled: item.isDeleted,
            onClick: () => onEdit(item),
          },
          extra && { label: "More actions", onClick: () => setMore(item) },
          ...(rowActions?.(item) || []),
          onDelete && {
            label: "Delete",
            disabled: item.isDeleted,
            danger: true,
            onClick: () => setRemove(item),
          },
        ]}
      />
      {view && (
        <Modal title={label(view)} onClose={() => setView(null)}>
          <EntityDetails item={{ ...view, ...context }} fields={detailFields} />
        </Modal>
      )}
      {more && (
        <Modal title={"Actions · " + label(more)} onClose={() => setMore(null)}>
          {extra(more)}
        </Modal>
      )}
      {remove && (
        <ConfirmDialog
          title={"Delete " + label(remove) + "?"}
          onClose={() => setRemove(null)}
          onConfirm={() => onDelete(remove)}
        />
      )}
    </div>
  );
}
