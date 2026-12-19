import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { Button } from "../../components/Button";
import { EntityManager } from "../../components/operations/EntityManager";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { ProductCreateForm } from "../../forms/ProductCreateForm";
import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { money } from "../../utils/format";

export function CatalogPanel({ shops, categories, onNavigate }) {
  const [loading, setLoading] = useState(true);
  const [failed, setFailed] = useState(false);
  const [products, setProducts] = useState([]);
  const [shopId, setShopId] = useState("");
  const load = async () => {
    setLoading(true);
    setFailed(false);
    try {
      setProducts((await allApi.products.manageList()).data || []);
    } catch {
      setFailed(true);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    load();
  }, []);
  const open = (product, section) => onNavigate(routes.managedProductPrefix + product.productId + (section ? ":" + section : ""));
  const shown = shopId ? products.filter((product) => product.shopId === shopId || product.shopName === shops.find((shop) => shop.id === shopId)?.name) : products;
  return (
    <EntityManager
      title={translate("mgmt.products.title")}
      entity={translate("mgmt.products.entity")}
      addLabel={translate("mgmt.products.add")}
      formSize="lg"
      items={shown}
      loading={loading}
      emptyHint={failed ? translate("mgmt.products.failed") : translate("mgmt.products.none")}
      label={(product) => product.name}
      toolbar={
        <>
          {shops.length > 1 && <ScopeSelect shops={shops} value={shopId} onChange={setShopId} allowAll />}
          {failed && (
            <Button variant="secondary" icon="refresh" onClick={load}>
              {translate("mgmt.common.retry")}
            </Button>
          )}
        </>
      }
      columns={[
        { key: "name", label: translate("product.name"), value: (p) => p.name },
        { key: "shop", label: translate("product.shop"), value: (p) => p.shopName },
        { key: "category", label: translate("product.category"), value: (p) => p.categoryName },
        { key: "price", label: translate("mgmt.products.price"), value: (p) => money(p.price, p.currencyCode) },
      ]}
      form={(product, done, close) => <ProductCreateForm categories={categories} shops={shops} onSaved={done} onCancel={close} />}
      canEdit={() => false}
      rowActions={(product) => [
        { label: translate("mgmt.products.editDetails"), onClick: () => open(product, "details") },
        { label: translate("mgmt.products.packs"), onClick: () => open(product, "variants") },
        { label: translate("mgmt.products.images"), onClick: () => open(product, "images") },
      ]}
      onDelete={(product) => allApi.products.remove(product.productId)}
      deleteMessage={(product) => translate("mgmt.products.deleteMessage", { name: product.name })}
      deletedText={translate("mgmt.products.deleted")}
      onChanged={load}
    />
  );
}
