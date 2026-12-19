import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { EmptyState } from "../../components/EmptyState";
import { StatusChip } from "../../components/StatusChip";
import { EntityManager } from "../../components/operations/EntityManager";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { StatusFilter } from "../../components/operations/StatusFilter";
import { InventoryThreshold } from "../../forms/InventoryThreshold";
import { StockAdjustmentForm } from "../../forms/StockAdjustmentForm";
import { StockCreateForm } from "../../forms/StockCreateForm";
import { translate } from "../../translations";

const quantity = (item) => item.quantityOnHand ?? item.quantity ?? 0;
const low = (item) => Number(quantity(item)) <= Number(item.reorderLevel || 0);

export function InventoryPanel({ shops }) {
  const [shopId, setShopId] = useState("");
  const [branches, setBranches] = useState([]);
  const [variants, setVariants] = useState([]);
  const [loading, setLoading] = useState(false);
  const [filter, setFilter] = useState("");
  useEffect(() => {
    setShopId((current) => (shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""));
  }, [shops]);
  const load = async () => {
    if (!shopId) return;
    setLoading(true);
    try {
      const [branchList, productList] = await Promise.all([
        allApi.branches.list(shopId),
        allApi.products.list(`shopId=${encodeURIComponent(shopId)}`),
      ]);
      const products = [...new Map((productList.data || []).map((product) => [product.productId, product])).values()];
      const groups = await Promise.all(
        products.map(async (product) => {
          const result = await allApi.variants.list(product.productId);
          return (result.data || []).map((variant) => ({ ...variant, productName: product.name }));
        }),
      );
      setBranches(branchList.data || []);
      setVariants(groups.flat());
    } catch {
      setVariants([]);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    setBranches([]);
    setVariants([]);
    load();
  }, [shopId]);
  if (!shops.length) return <EmptyState hint={translate("mgmt.scope.noShops")} icon="store" />;
  const branchName = (item) => branches.find((branch) => branch.id === item.shopBranchId)?.name || translate("mgmt.inventory.dispatchBranch");
  const name = (item) => item.productName || item.variantName;
  return (
    <EntityManager
      title={translate("mgmt.inventory.title")}
      entity={translate("mgmt.inventory.entity")}
      addLabel={translate("mgmt.inventory.add")}
      pagedPath={shopId ? `/api/shops/${shopId}/inventory/page` : undefined}
      pagedFilters={{ lowStockOnly: filter === "low" }}
      defaultSort="product"
      defaultDirection="asc"
      emptyHint={
        !branches.length && shopId && !loading
          ? translate("mgmt.scope.noBranches")
          : !variants.length && shopId && !loading
            ? translate("mgmt.inventory.noVariantsHint")
            : translate("mgmt.inventory.none")
      }
      label={name}
      toolbar={<ScopeSelect shops={shops} value={shopId} onChange={setShopId} />}
      filters={
        <StatusFilter
          value={filter}
          onChange={setFilter}
          options={[{ value: "low", label: translate("mgmt.inventory.lowOnly") }]}
        />
      }
      columns={[
        { key: "product", sortKey: "product", label: translate("mgmt.inventory.product"), value: name },
        { key: "branch", sortKey: "branch", label: translate("mgmt.scope.branch"), value: branchName },
        { key: "onHand", sortKey: "onHand", label: translate("mgmt.inventory.onHand"), value: quantity },
        { key: "reorder", sortKey: "reorderLevel", label: translate("mgmt.inventory.reorder"), value: (item) => item.reorderLevel },
        {
          key: "state",
          sortKey: "status",
          label: translate("mgmt.common.statusFilter"),
          value: (item) => translate(low(item) ? "mgmt.inventory.low" : "mgmt.inventory.ok"),
          render: (item) => (
            <StatusChip tone={low(item) ? "warning" : "success"}>{translate(low(item) ? "mgmt.inventory.low" : "mgmt.inventory.ok")}</StatusChip>
          ),
        },
      ]}
      context={{ branchName: undefined }}
      detailFields={[
        { label: "Name", value: name },
        { label: "Branch", value: branchName },
        { label: "Current stock", value: quantity },
        { label: "Reorder level", value: (item) => item.reorderLevel },
      ]}
      canAdd={Boolean(shopId)}
      form={(item, done, close) => <StockCreateForm shopId={shopId} branches={branches} variants={variants} onSaved={done} onCancel={close} />}
      canEdit={() => false}
      rowForms={[
        {
          label: translate("mgmt.inventory.adjustAction"),
          title: (item) => translate("mgmt.inventory.adjustTitle", { name: name(item) }),
          size: "sm",
          render: (item, done, close) => <StockAdjustmentForm shopId={shopId} item={item} onSaved={done} onCancel={close} />,
        },
        {
          label: translate("mgmt.inventory.thresholdAction"),
          title: (item) => translate("mgmt.inventory.thresholdTitle", { name: name(item) }),
          size: "sm",
          render: (item, done, close) => <InventoryThreshold shopId={shopId} item={item} onSaved={done} onCancel={close} />,
        },
      ]}
    />
  );
}
