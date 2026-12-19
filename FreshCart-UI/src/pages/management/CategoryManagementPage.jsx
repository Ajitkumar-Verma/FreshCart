import { useEffect, useRef, useState } from "react";
import { allApi } from "../../api/allApi";
import { EmptyState } from "../../components/EmptyState";
import { EntityManager } from "../../components/operations/EntityManager";
import { StatusChip } from "../../components/StatusChip";
import { CategoryForm } from "../../forms/CategoryForm";
import { useAction } from "../../hooks/useAction";
import { translate } from "../../translations";

export function CategoryManagementPage({ roles = [], onChanged }) {
  const isAdmin = roles.includes("PlatformAdmin");
  const action = useAction();
  const reload = useRef(null);
  // The parent-category dropdown of the form needs every category, so it keeps the full (unpaged) management list.
  const [options, setOptions] = useState([]);
  const loadOptions = async () => {
    try {
      setOptions((await allApi.categories.manage()).data || []);
    } catch {
      setOptions([]);
    }
  };
  useEffect(() => {
    if (isAdmin) loadOptions();
  }, [isAdmin]);
  const changed = async () => {
    await loadOptions();
    await onChanged?.();
  };
  const run = async (operation, text) => {
    if (await action.run(operation, text)) {
      reload.current?.();
      await changed();
    }
  };
  if (!isAdmin) return <EmptyState title={translate("mgmt.categories.adminOnly")} hint={translate("mgmt.categories.adminOnlyHint")} icon="lock" />;
  const state = (category) =>
    category.isDeleted ? "deleted" : category.isActive ? "active" : "inactive";
  const tone = { deleted: "danger", active: "success", inactive: "neutral" };
  return (
    <EntityManager
      title={translate("mgmt.categories.title")}
      entity={translate("mgmt.categories.entity")}
      addLabel={translate("mgmt.categories.add")}
      pagedPath="/api/categories/management/page"
      defaultSort="order"
      defaultDirection="asc"
      reloadRef={reload}
      emptyHint={translate("mgmt.categories.none")}
      label={(category) => category.name}
      columns={[
        { key: "name", sortKey: "name", label: translate("mgmt.categories.name"), value: (c) => c.name },
        { key: "slug", sortKey: "slug", label: translate("mgmt.categories.slug"), value: (c) => c.slug },
        { key: "order", sortKey: "order", label: translate("mgmt.categories.order"), value: (c) => c.sortOrder },
        {
          key: "status",
          sortKey: "status",
          label: translate("mgmt.common.statusFilter"),
          value: (c) => translate("mgmt.categories." + state(c)),
          render: (c) => <StatusChip tone={tone[state(c)]}>{translate("mgmt.categories." + state(c))}</StatusChip>,
        },
      ]}
      detailFields={[
        { label: "Name", value: (c) => c.name },
        { label: "URL slug", value: (c) => c.slug },
        { label: "Status", value: (c) => translate("mgmt.categories." + state(c)) },
      ]}
      canEdit={(category) => !category.isDeleted}
      form={(category, done, close) => <CategoryForm categories={options} item={category} onSaved={async () => { await changed(); done(); }} onCancel={close} />}
      canDelete={(category) => !category.isDeleted}
      onDelete={(category) => allApi.categories.remove(category.id)}
      deleteMessage={(category) => translate("mgmt.categories.deleteMessage", { name: category.name })}
      deletedText={translate("mgmt.categories.removed")}
      rowActions={(category) => [
        {
          label: translate("mgmt.categories.restore"),
          hidden: !category.isDeleted,
          onClick: () => run(() => allApi.categories.restore(category.id), translate("mgmt.categories.restored")),
        },
        {
          label: translate(category.isActive ? "mgmt.common.deactivate" : "mgmt.categories.activate"),
          hidden: category.isDeleted,
          onClick: () =>
            run(
              () => allApi.categories.setActivation(category.id, !category.isActive),
              translate(category.isActive ? "mgmt.common.deactivated" : "mgmt.categories.activated"),
            ),
        },
      ]}
      onChanged={changed}
    />
  );
}
