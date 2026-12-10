import { managementColumns } from "../../constants/managementColumns";
import { EntityRows } from "../../components/ui/EntityRows";
import { StockAdjustmentForm } from "./forms/StockAdjustmentForm";
import { StockCreateForm } from "./forms/StockCreateForm";
import { InventoryThreshold } from "../../features/InventoryThreshold";
import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { Select } from "../../components/ui/FormField";
import { useAction } from "../../hooks/useAction";
import { FormDialog } from "../../components/ui/FormDialog";
export function InventoryPanel({ shops }) {
  const action = useAction();
  const [shopId, setShopId] = useState(shops[0]?.id || "");
  const [items, setItems] = useState([]);
  const [branches, setBranches] = useState([]);
  const [variants, setVariants] = useState([]);
  const [branchId, setBranchId] = useState("");
  const [variantId, setVariantId] = useState("");
  const [adjustments, setAdjustments] = useState({});
  useEffect(() => {
    if (!shopId && shops[0]) setShopId(shops[0].id);
  }, [shops]);
  const load = async () => {
    if (!shopId) return;
    try {
      const [stock, branchList, productList] = await Promise.all([
        allApi.inventory.list(shopId),
        allApi.branches.list(shopId),
        allApi.products.list(`shopId=${encodeURIComponent(shopId)}`),
      ]);
      const products = [
        ...new Map(
          (productList.data || []).map((product) => [
            product.productId,
            product,
          ]),
        ).values(),
      ];
      const variantGroups = await Promise.all(
        products.map(async (product) => {
          const result = await allApi.variants.list(product.productId);
          return (result.data || []).map((variant) => ({
            ...variant,
            productName: product.name,
          }));
        }),
      );
      setItems(stock.data || []);
      setBranches(branchList.data || []);
      setVariants(variantGroups.flat());
    } catch (e) {
      action.setError(e.message);
    }
  };
  useEffect(() => {
    load();
  }, [shopId]);
  return (
    <div className="management-panel">
      <div className="panel-heading">
        <h3>Stock control</h3>
        <Select
          value={shopId}
          onChange={(e) => {
            setShopId(e.target.value);
            setBranchId("");
            setVariantId("");
          }}
          options={shops.map((s) => ({
            value: s.id,
            label: s.name,
          }))}
          placeholder="Choose shop"
        />
      </div>

      {!branches.length && shopId && (
        <p className="muted">
          Create and activate a branch before adding inventory.
        </p>
      )}
      {!variants.length && shopId && (
        <p className="muted">
          No active product variants are available for this shop yet. Create an
          active product first.
        </p>
      )}
      <EntityRows
        items={items}
        title="Inventory"
        label={(item) => [item.productName || item.variantName].join("")}
        detail={(item) =>
          [
            branches.find((branch) => branch.id === item.shopBranchId)?.name ||
              "Dispatch branch",
            " \xB7 Current: ",
            item.quantityOnHand ?? item.quantity ?? 0,
          ].join("")
        }
        extra={(item) => (
          <>
            <InventoryThreshold shopId={shopId} item={item} onSaved={load} />
            <FormDialog
              title="Adjust stock"
              revision={action.revision}
              busy={action.busy}
            >
              <StockAdjustmentForm
                action={action}
                adjustments={adjustments}
                item={item}
                load={load}
                setAdjustments={setAdjustments}
                shopId={shopId}
              />
            </FormDialog>
          </>
        )}
        columns={managementColumns.inventory}
        toolbarActions={
          <FormDialog
            title="Stock row"
            revision={action.revision}
            busy={action.busy}
          >
            <StockCreateForm
              action={action}
              branchId={branchId}
              branches={branches}
              load={load}
              setBranchId={setBranchId}
              setVariantId={setVariantId}
              shopId={shopId}
              variantId={variantId}
              variants={variants}
            />
          </FormDialog>
        }
      />
      {action.alert}
    </div>
  );
}
