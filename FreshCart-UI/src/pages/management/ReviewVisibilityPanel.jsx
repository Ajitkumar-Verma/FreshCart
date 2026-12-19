import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { StatusChip } from "../../components/StatusChip";
import { EntityManager } from "../../components/operations/EntityManager";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { useAction } from "../../hooks/useAction";
import { translate } from "../../translations";
import { dateTime } from "../../utils/format";

/** Hide or publish the reviews of one product. */
export function ReviewVisibilityPanel() {
  const action = useAction();
  const [products, setProducts] = useState([]);
  const [productId, setProductId] = useState("");
  const [reviews, setReviews] = useState([]);
  const [loading, setLoading] = useState(false);
  useEffect(() => {
    allApi.products
      .list()
      .then((result) => setProducts([...new Map((result.data || []).map((product) => [product.productId, product])).values()]))
      .catch(() => {});
  }, []);
  const load = async () => {
    if (!productId) return setReviews([]);
    setLoading(true);
    try {
      setReviews((await allApi.reviews.list(productId)).data || []);
    } catch {
      setReviews([]);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    setReviews([]);
    load();
  }, [productId]);
  const stateText = (review) => translate(review.isPublished ? "mgmt.reviews.published" : "mgmt.reviews.hidden");
  return (
    <EntityManager
      title={translate("mgmt.reviews.title")}
      entity={translate("mgmt.reviews.entity")}
      items={reviews}
      loading={loading}
      emptyHint={translate(productId ? "mgmt.reviews.none" : "mgmt.reviews.pickProduct")}
      label={(review) => translate("mgmt.reviews.stars", { rating: review.rating })}
      toolbar={
        <ScopeSelect
          label={translate("mgmt.reviews.product")}
          shops={products.map((product) => ({ id: product.productId, name: product.name }))}
          value={productId}
          onChange={setProductId}
          placeholder={translate("mgmt.reviews.chooseProduct")}
        />
      }
      columns={[
        { key: "rating", label: translate("mgmt.reviews.rating"), value: (review) => translate("mgmt.reviews.stars", { rating: review.rating }) },
        { key: "comment", label: translate("mgmt.reviews.comment"), value: (review) => review.comment || translate("mgmt.reviews.noComment") },
        { key: "date", label: translate("mgmt.queue.created"), value: (review) => (review.createdOn ? dateTime(review.createdOn) : "") },
        {
          key: "state",
          label: translate("mgmt.common.statusFilter"),
          value: stateText,
          render: (review) => <StatusChip tone={review.isPublished ? "success" : "neutral"}>{stateText(review)}</StatusChip>,
        },
      ]}
      detailFields={[
        { label: "Description", value: (review) => review.comment },
        { label: "Status", value: stateText },
      ]}
      rowActions={(review) => [
        {
          label: translate(review.isPublished ? "mgmt.reviews.hide" : "mgmt.reviews.publish"),
          onClick: async () => {
            const ok = await action.run(
              () => allApi.reviews.moderate(productId, review.id, !review.isPublished),
              translate("mgmt.reviews.updated"),
            );
            if (ok) load();
          },
        },
      ]}
      onChanged={load}
    />
  );
}
