import { useState } from "react";
import { useListQuery } from "../../hooks/useListQuery";
import { translate } from "../../translations";
import { toast } from "../../utils/toast";
import { ConfirmDialog } from "../ConfirmDialog";
import { DataTable } from "../DataTable";
import { EntityDetails } from "../EntityDetails";
import { Modal } from "../Modal";

/**
 * One management list: DataTable (cards on phones) with search, a primary Add button, and one ActionMenu per row
 * (View details, Edit, extra actions, Delete). Add, Edit, View and extra actions open in a Modal, deletes ask
 * in a ConfirmDialog. Forms are render props that receive the record (null when adding) and a `done` callback.
 *
 * Server mode: pass `pagedPath` (a paged route such as "/api/users/page") instead of `items`/`loading`. The manager then
 * owns page, page size, search, sort and the rows through `useListQuery`, and every save, delete and extra action
 * reloads the page. `pagedFilters` is a plain object of the feature's own query values (sent when not empty; a change
 * returns to page 1), `defaultSort`/`defaultDirection` the order before a header is clicked, `reloadRef` a ref the parent
 * can use to reload the list (`reloadRef.current()`). Columns declare `sortKey` (the API's sort key) to be sortable.
 * `filters` is still the Filters button element of the toolbar.
 */
export function EntityManager({
  title,
  items = [],
  columns,
  loading = false,
  pagedPath,
  pagedFilters,
  defaultSort,
  defaultDirection,
  reloadRef,
  emptyHint,
  label,
  entity = "",
  form,
  addLabel,
  formSize = "md",
  canAdd = true,
  canEdit = () => true,
  onDelete,
  canDelete = () => true,
  deleteLabel = translate("mgmt.common.delete"),
  deleteMessage,
  deletedText = translate("mgmt.common.deleted"),
  rowForms = [],
  rowActions,
  detailFields,
  renderView,
  viewSize = "md",
  context = {},
  filters,
  toolbar,
  onChanged,
}) {
  const [dialog, setDialog] = useState(null);
  const list = useListQuery(pagedPath || null, { filters: pagedFilters, sort: defaultSort, direction: defaultDirection });
  if (reloadRef) reloadRef.current = list.reload;
  const changed = async () => {
    if (pagedPath) list.reload();
    await onChanged?.();
  };
  const close = () => setDialog(null);
  const done = async () => {
    close();
    await changed();
  };
  const name = (item) => label(item) || entity;
  return (
    <div className="management-panel entity-manager">
      <DataTable
        title={title}
        items={pagedPath ? list.items : items}
        columns={columns}
        loading={pagedPath ? list.loading : loading}
        server={pagedPath ? list.server : undefined}
        emptyHint={emptyHint}
        filters={filters}
        toolbarActions={toolbar}
        onAdd={form && canAdd ? () => setDialog({ type: "form", item: null }) : undefined}
        addLabel={addLabel}
        onRowClick={(item) => setDialog({ type: "view", item })}
        actions={(item) => [
          { label: translate("mgmt.common.view"), onClick: () => setDialog({ type: "view", item }) },
          form && { label: translate("mgmt.common.edit"), hidden: !canEdit(item), onClick: () => setDialog({ type: "form", item }) },
          ...rowForms.map((entry) => ({
            label: entry.label,
            hidden: entry.show ? !entry.show(item) : false,
            onClick: () => setDialog({ type: "row", item, entry }),
          })),
          ...(rowActions?.(item) || []),
          onDelete && {
            label: deleteLabel,
            danger: true,
            hidden: !canDelete(item),
            onClick: () => setDialog({ type: "delete", item }),
          },
        ]}
      />
      {dialog?.type === "view" && (
        <Modal title={name(dialog.item)} size={renderView ? viewSize : "md"} onClose={close}>
          {renderView ? (
            renderView(dialog.item, close, changed)
          ) : (
            <EntityDetails item={{ ...dialog.item, ...context }} fields={detailFields} />
          )}
        </Modal>
      )}
      {dialog?.type === "form" && (
        <Modal
          title={
            dialog.item
              ? translate("mgmt.common.editTitle", { name: entity })
              : translate("mgmt.common.addTitle", { name: entity })
          }
          size={formSize}
          onClose={close}
        >
          {form(dialog.item, done, close)}
        </Modal>
      )}
      {dialog?.type === "row" && (
        <Modal title={dialog.entry.title?.(dialog.item) || dialog.entry.label} size={dialog.entry.size || "md"} onClose={close}>
          {dialog.entry.render(dialog.item, done, close)}
        </Modal>
      )}
      {dialog?.type === "delete" && (
        <ConfirmDialog
          title={translate("mgmt.common.deleteTitle", { action: deleteLabel, name: name(dialog.item) })}
          message={deleteMessage?.(dialog.item)}
          confirmLabel={deleteLabel}
          onClose={close}
          onConfirm={async () => {
            await onDelete(dialog.item);
            toast.success(deletedText);
            await changed();
          }}
        />
      )}
    </div>
  );
}
