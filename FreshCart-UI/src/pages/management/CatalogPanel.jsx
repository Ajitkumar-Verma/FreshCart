import { useState } from "react";
import { allApi } from "../../api/allApi";
import { EntityManager } from "../../components/operations/EntityManager";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { ProductCreateForm } from "../../forms/ProductCreateForm";
import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { money } from "../../utils/format";

export function CatalogPanel({ shops, categories, onNavigate }) {
  const [shopId, setShopId] = useState("");
  const open = (product, section) => onNavigate(routes.managedProductPrefix + product.productId + (section ? ":" + section : ""));
  return (
    <EntityManager
      title={translate("mgmt.products.title")}
      entity={translate("mgmt.products.entity")}
      addLabel={translate("mgmt.products.add")}
      formSize="lg"
      pagedPath="/api/products/managed/page"
      pagedFilters={{ shopId }}
      defaultSort="name"
      defaultDirection="asc"
      emptyHint={translate("mgmt.products.none")}
      label={(product) => product.name}
      toolbar={shops.length > 1 && <ScopeSelect shops={shops} value={shopId} onChange={setShopId} allowAll />}
      columns={[
        { key: "name", sortKey: "name", label: translate("product.name"), value: (p) => p.name },
        { key: "shop", sortKey: "shop", label: translate("product.shop"), value: (p) => p.shopName },
        { key: "category", sortKey: "category", label: translate("product.category"), value: (p) => p.categoryName },
        { key: "price", sortKey: "price", label: translate("mgmt.products.price"), value: (p) => money(p.price, p.currencyCode) },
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
    />
  );
}
