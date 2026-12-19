import { useRef, useState } from "react";
import { allApi } from "../../api/allApi";
import { EntityManager } from "../../components/operations/EntityManager";
import { ShopStatusChip, shopStatusText } from "../../components/operations/StatusBadges";
import { StatusFilter } from "../../components/operations/StatusFilter";
import { PlatformFeeForm } from "../../forms/PlatformFeeForm";
import { ShopEditorForm } from "../../forms/ShopEditorForm";
import { useAction } from "../../hooks/useAction";
import { translate } from "../../translations";

export function ShopsPanel({ isAdmin, reload }) {
  const action = useAction();
  const [status, setStatus] = useState("");
  const reloadList = useRef(null);
  const setShopStatus = async (shop, next) => {
    await action.run(() => allApi.shops.status(shop.id, { status: next }), translate("mgmt.shops.statusUpdated"));
    reloadList.current?.();
    reload();
  };
  return (
    <EntityManager
      title={translate("mgmt.shops.title")}
      entity={translate("mgmt.shops.entity")}
      addLabel={translate("mgmt.shops.add")}
      pagedPath="/api/shops/mine/page"
      pagedFilters={{ status }}
      reloadRef={reloadList}
      emptyHint={translate("mgmt.shops.none")}
      label={(shop) => shop.name}
      columns={[
        { key: "name", sortKey: "name", label: translate("mgmt.shops.name"), value: (shop) => shop.name },
        { key: "slug", sortKey: "slug", label: translate("mgmt.shops.slug"), value: (shop) => shop.slug },
        {
          key: "status",
          sortKey: "status",
          label: translate("mgmt.common.statusFilter"),
          value: (shop) => shopStatusText(shop.status),
          render: (shop) => <ShopStatusChip status={shop.status} />,
        },
      ]}
      detailFields={[
        { label: "Name", value: (shop) => shop.name },
        { label: "URL slug", value: (shop) => shop.slug },
        { label: "Status", value: (shop) => shopStatusText(shop.status) },
        { label: "Description", value: (shop) => shop.description },
        ...(isAdmin
          ? [{ label: "Platform fee", value: (shop) => (shop.platformFeePercent != null ? shop.platformFeePercent + "%" : null) }]
          : []),
      ]}
      form={(shop, done, close) => <ShopEditorForm item={shop} onSaved={done} onCancel={close} />}
      onDelete={(shop) => allApi.shops.remove(shop.id)}
      deleteMessage={(shop) => translate("mgmt.shops.deleteMessage", { name: shop.name })}
      deletedText={translate("mgmt.shops.deleted")}
      rowForms={
        isAdmin
          ? [
              {
                label: translate("mgmt.shops.platformFee"),
                title: (shop) => translate("mgmt.shops.platformFee") + " · " + shop.name,
                size: "sm",
                render: (shop, done, close) => <PlatformFeeForm shop={shop} onSaved={done} onCancel={close} />,
              },
            ]
          : []
      }
      rowActions={(shop) =>
        isAdmin
          ? [
              { label: translate("mgmt.shops.approve"), hidden: shop.status === 1, onClick: () => setShopStatus(shop, 1) },
              { label: translate("mgmt.shops.suspend"), hidden: shop.status === 2, onClick: () => setShopStatus(shop, 2) },
            ]
          : []
      }
      filters={
        <StatusFilter
          value={status}
          onChange={setStatus}
          options={[0, 1, 2].map((value) => ({ value: String(value), label: shopStatusText(value) }))}
        />
      }
      onChanged={reload}
    />
  );
}
