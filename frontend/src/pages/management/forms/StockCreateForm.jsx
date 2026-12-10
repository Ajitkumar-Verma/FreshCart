import { allApi } from "../../../apis/allApi";
import { Button } from "../../../components/ui/Button";
import { Select } from "../../../components/ui/FormField";
export function StockCreateForm({
  action,
  branchId,
  branches,
  load,
  setBranchId,
  setVariantId,
  shopId,
  variantId,
  variants,
}) {
  return (
    <form
      className="inventory-create"
      onSubmit={async (e) => {
        e.preventDefault();
        if (
          await action.run(
            () => allApi.inventory.create(shopId, branchId, variantId),
            "Inventory row created.",
          )
        ) {
          setBranchId("");
          setVariantId("");
          load();
        }
      }}
    >
      <Select
        required
        value={branchId}
        onChange={(e) => setBranchId(e.target.value)}
        options={branches.map((b) => ({
          value: b.id,
          label: b.name,
        }))}
        placeholder={branches.length ? "Choose branch" : "No active branches"}
      />
      <Select
        required
        value={variantId}
        onChange={(e) => setVariantId(e.target.value)}
        options={variants.map((variant) => ({
          value: variant.id,
          label: `${variant.productName} · ${variant.sku || variant.SKU} · ${variant.unitQuantity} ${variant.unitName}`,
        }))}
        placeholder={
          variants.length
            ? "Choose product variant"
            : "No active product variants"
        }
      />
      <Button type="submit" disabled={!shopId || !branchId || !variantId}>
        Create stock row
      </Button>
    </form>
  );
}
