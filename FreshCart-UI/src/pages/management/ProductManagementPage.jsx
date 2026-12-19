import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { EmptyState } from "../../components/EmptyState";
import { translate } from "../../translations";
import { ManagedProductWorkspace } from "./ManagedProductWorkspace";

export function ProductManagementPage({ productId, section, onNavigate }) {
  const [data, setData] = useState(null);
  const [failed, setFailed] = useState(false);
  useEffect(() => {
    let active = true;
    Promise.all([allApi.shops.mine(), allApi.categories.list()])
      .then(([shops, categories]) => {
        if (active) setData({ shops: shops.data || [], categories: categories.data || [] });
      })
      .catch(() => active && setFailed(true));
    return () => {
      active = false;
    };
  }, []);
  return (
    <section className="section mgmt-screen">
      {data ? (
        <ManagedProductWorkspace
          productId={productId}
          section={section}
          onNavigate={onNavigate}
          shops={data.shops}
          categories={data.categories}
        />
      ) : failed ? (
        <EmptyState title={translate("mgmt.products.loadFailed")} icon="alert" />
      ) : (
        <p role="status">{translate("mgmt.products.loading")}</p>
      )}
    </section>
  );
}
