import { EntityRows } from "../../components/ui/EntityRows";
import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { FormField, Select } from "../../components/ui/FormField";
export function ReviewVisibilityPanel() {
  const [products, setProducts] = useState([]);
  const [productId, setProductId] = useState("");
  const [reviews, setReviews] = useState([]);
  const [error, setError] = useState("");
  useEffect(() => {
    allApi.products
      .list()
      .then((r) =>
        setProducts([
          ...new Map((r.data || []).map((p) => [p.productId, p])).values(),
        ]),
      )
      .catch((e) => setError(e.message));
  }, []);
  useEffect(() => {
    if (productId)
      allApi.reviews
        .list(productId)
        .then((r) => setReviews(r.data || []))
        .catch((e) => setError(e.message));
  }, [productId]);
  return (
    <div className="management-panel">
      <h4>Review visibility</h4>
      <FormField label="Product">
        <Select
          value={productId}
          onChange={(e) => setProductId(e.target.value)}
          options={products.map((p) => ({
            value: p.productId,
            label: p.name,
          }))}
          placeholder="Choose product"
        />
      </FormField>
      {error && <p className="field__error">{error}</p>}
      <EntityRows
        items={reviews}
        title="Records"
        label={(r) =>
          [r.rating, " stars \xB7 ", r.comment || "No comment"].join("")
        }
        detail={(r) => [r.isPublished ? "Published" : "Hidden"].join("")}
        extra={(r) => (
          <>
            <button
              className="text-button"
              onClick={async () => {
                try {
                  await allApi.reviews.moderate(
                    productId,
                    r.id,
                    !r.isPublished,
                  );
                  setReviews((items) =>
                    items.map((x) =>
                      x.id === r.id
                        ? {
                            ...x,
                            isPublished: !r.isPublished,
                          }
                        : x,
                    ),
                  );
                } catch (e) {
                  setError(e.message);
                }
              }}
            >
              {r.isPublished ? "Hide review" : "Publish review"}
            </button>
          </>
        )}
      />
    </div>
  );
}
