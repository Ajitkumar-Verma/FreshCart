import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { shopApi } from "../../apis/shopApi";
import { EntityRows } from "../../components/ui/EntityRows";
import { FormDialog } from "../../components/ui/FormDialog";
import { ProductCreateForm } from "./forms/ProductCreateForm";
import { initial } from "./managementDefaults";
import { useAction } from "../../hooks/useAction";
import { routes } from "../../constants/routes";
import { money } from "../../utils/format";
export function CatalogPanel({ shops, categories, onNavigate }) {
  const action = useAction();
  const [loading, setLoading] = useState(true),
    [error, setError] = useState("");
  const [products, setProducts] = useState([]),
    [form, setForm] = useState(initial.product);
  useEffect(() => {
    setForm((current) => ({
      ...current,
      shopId: current.shopId || shops[0]?.id || "",
      categoryId: current.categoryId || categories[0]?.id || "",
    }));
  }, [shops, categories]);
  const load = async () => {
    setLoading(true);
    setError("");
    try {
      setProducts((await allApi.products.manageList()).data || []);
    } catch (exception) {
      setError(
        exception.status === 404
          ? "The running API does not include product management. Rebuild and restart the API, then retry."
          : exception.message,
      );
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    load();
  }, []);
  const createProduct = async (event) => {
    event.preventDefault();
    const ok = await action.run(
      () =>
        shopApi.createProduct({
          ...form,
          packedOn: form.packedOn || null,
          unitQuantity: Number(form.unitQuantity),
          unitPrice: Number(form.unitPrice),
        }),
      "Product created.",
    );
    if (ok) {
      setForm({
        ...initial.product,
        shopId: form.shopId,
        categoryId: form.categoryId,
      });
      await load();
    }
  };
  return (
    <div className="catalog-management-list">
      {error && (
        <div className="catalog-load-error" role="alert">
          <p>{error}</p>
          <button
            className="button button--secondary"
            disabled={loading}
            onClick={load}
          >
            Retry loading products
          </button>
        </div>
      )}
      <EntityRows
        loading={loading}
        title="Products"
        items={products}
        label={(product) => product.name}
        detail={(product) => product.shopName || "Shop"}
        columns={[
          { key: "name", label: "Product", value: (product) => product.name },
          { key: "shop", label: "Shop", value: (product) => product.shopName },
          {
            key: "category",
            label: "Category",
            value: (product) => product.categoryName,
          },
          {
            key: "price",
            label: "Price",
            value: (product) => money(product.price, product.currencyCode),
          },
        ]}
        onEdit={(product) =>
          onNavigate(routes.managedProductPrefix + product.productId)
        }
        onDelete={async (product) => {
          await allApi.products.remove(product.productId);
          await load();
        }}
        toolbarActions={
          <FormDialog
            title="Product"
            revision={action.revision}
            busy={action.busy}
          >
            <ProductCreateForm
              categories={categories}
              errors={action.fieldErrors}
              createProduct={createProduct}
              form={form}
              setForm={setForm}
              shops={shops}
            />
          </FormDialog>
        }
      />
    </div>
  );
}
