import { useEffect, useState } from "react";
import { EmptyState } from "../../components/EmptyState";
import { EntityManager } from "../../components/operations/EntityManager";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { ActiveChip, activeText } from "../../components/operations/StatusBadges";
import { StatusFilter } from "../../components/operations/StatusFilter";
import { BranchEditorForm } from "../../forms/BranchEditorForm";
import { translate } from "../../translations";

export function BranchesPanel({ shops }) {
  const [shopId, setShopId] = useState("");
  const [status, setStatus] = useState("");
  useEffect(() => {
    setShopId((current) => (shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""));
  }, [shops]);
  if (!shops.length) return <EmptyState hint={translate("mgmt.scope.noShops")} icon="store" />;
  return (
    <EntityManager
      key={shopId}
      title={translate("mgmt.branches.title")}
      entity={translate("mgmt.branches.entity")}
      addLabel={translate("mgmt.branches.add")}
      pagedPath={shopId ? `/api/shops/${shopId}/branches/page` : null}
      pagedFilters={{ isActive: status }}
      emptyHint={translate("mgmt.branches.none")}
      label={(branch) => branch.name}
      toolbar={<ScopeSelect shops={shops} value={shopId} onChange={setShopId} />}
      filters={
        <StatusFilter
          value={status}
          onChange={setStatus}
          options={[
            { value: "true", label: activeText(true) },
            { value: "false", label: activeText(false) },
          ]}
        />
      }
      columns={[
        { key: "name", sortKey: "name", label: translate("mgmt.branches.name"), value: (branch) => branch.name },
        { key: "city", sortKey: "city", label: translate("mgmt.branches.city"), value: (branch) => branch.city },
        { key: "address", sortKey: "address", label: translate("mgmt.branches.address"), value: (branch) => branch.addressLine },
        { key: "postalCode", sortKey: "postalCode", label: translate("mgmt.branches.postalCode"), value: (branch) => branch.postalCode },
        {
          key: "isActive",
          sortKey: "isActive",
          label: translate("mgmt.common.statusFilter"),
          value: (branch) => activeText(branch.isActive),
          render: (branch) => <ActiveChip active={branch.isActive} />,
        },
      ]}
      context={{ shopName: shops.find((shop) => shop.id === shopId)?.name }}
      form={(branch, done, close) => <BranchEditorForm shopId={shopId} item={branch} onSaved={done} onCancel={close} />}
      canAdd={Boolean(shopId)}
      onDelete={(branch) => allApi.branches.remove(shopId, branch.id)}
      deleteLabel={translate("mgmt.common.deactivate")}
      deletedText={translate("mgmt.common.deactivated")}
      deleteMessage={(branch) => translate("mgmt.branches.deleteMessage", { name: branch.name })}
    />
  );
}
