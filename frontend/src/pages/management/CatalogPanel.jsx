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
  const [products, setProducts] = useState([]), [form, setForm] = useState(initial.product);
  useEffect(() => { setForm((current) => ({ ...current, shopId: current.shopId || shops[0]?.id || "", categoryId: current.categoryId || categories[0]?.id || "" })); }, [shops, categories]);
  const load = async () => { try { setProducts((await allApi.products.manageList()).data || []); } catch {} };
  useEffect(() => { load(); }, []);
  const createProduct = async (event) => { event.preventDefault(); const ok = await action.run(() => shopApi.createProduct({ ...form, unitQuantity: Number(form.unitQuantity), unitPrice: Number(form.unitPrice) }), "Product created."); if (ok) { setForm({ ...initial.product, shopId: form.shopId, categoryId: form.categoryId }); await load(); } };
  return <EntityRows title="Products" items={products} label={(product) => product.name} detail={(product) => product.shopName || "Shop"} columns={[{ key: "name", label: "Product", value: (product) => product.name }, { key: "shop", label: "Shop", value: (product) => product.shopName }, { key: "category", label: "Category", value: (product) => product.categoryName }, { key: "price", label: "Price", value: (product) => money(product.price, product.currencyCode) }]} onEdit={(product) => onNavigate(routes.managedProductPrefix + product.productId)} onDelete={async (product) => { await allApi.products.remove(product.productId); await load(); }} toolbarActions={<FormDialog title="Product" revision={action.revision} busy={action.busy}><ProductCreateForm categories={categories} createProduct={createProduct} form={form} setForm={setForm} shops={shops} /></FormDialog>} />;
}
