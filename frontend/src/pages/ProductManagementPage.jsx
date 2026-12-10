import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { ManagedProductWorkspace } from "./management/ManagedProductWorkspace";
export function ProductManagementPage({ productId, section, onNavigate }) {
  const [data, setData] = useState(null),
    [error, setError] = useState("");
  useEffect(() => {
    let active = true;
    Promise.all([allApi.shops.mine(), allApi.categories.list()])
      .then(([shops, categories]) => {
        if (active)
          setData({
            shops: shops.data || [],
            categories: categories.data || [],
          });
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      });
    return () => {
      active = false;
    };
  }, []);
  return (
    <section className="section">
      {data ? (
        <ManagedProductWorkspace
          productId={productId}
          section={section}
          onNavigate={onNavigate}
          shops={data.shops}
          categories={data.categories}
        />
      ) : (
        <p role={error ? "alert" : "status"}>
          {error || "Loading product management…"}
        </p>
      )}
    </section>
  );
}
