import { useCallback, useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { useAction } from "../../hooks/useAction";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";
import { dateTime } from "../../utils/format";
import { toast } from "../../utils/toast";
import { Button } from "../Button";
import { ConfirmDialog } from "../ConfirmDialog";
import { EmptyState } from "../EmptyState";
import { FormField, TextArea } from "../FormField";
import { Icon } from "../Icon";
import { Modal } from "../Modal";
import { Pager } from "../Pager";
import { Select } from "../Select";
import { ValidatedForm } from "../ValidatedForm";

function Stars({ rating }) {
  const value = Math.round(Number(rating) || 0);
  return (
    <span className="stars" role="img" aria-label={translate("store.reviews.rating", { rating })}>
      {[1, 2, 3, 4, 5].map((star) => (
        <Icon key={star} name="star" size={16} className={star <= value ? "is-on" : ""} />
      ))}
    </span>
  );
}

function ReportReviewDialog({ productId, review, onClose }) {
  const action = useAction();
  const [reason, setReason] = useState("");
  const submit = async (event) => {
    event.preventDefault();
    if (await action.run(() => allApi.reviews.report(productId, review.id, { reason }), translate("store.reviews.reported"))) onClose();
  };
  return (
    <Modal title={translate("store.reviews.reportTitle")} size="sm" onClose={onClose} busy={action.busy}>
      <ValidatedForm errors={action.fieldErrors} onSubmit={submit}>
        <FormField label={translate("store.reviews.reason")}>
          <TextArea
            name="reason"
            required
            minLength={10}
            maxLength={500}
            value={reason}
            onChange={(event) => setReason(event.target.value)}
          />
        </FormField>
        <div className="modal__actions">
          <Button variant="secondary" disabled={action.busy} onClick={onClose}>{translate("common.cancel")}</Button>
          <Button type="submit" loading={action.busy}>{translate("store.reviews.send")}</Button>
        </div>
      </ValidatedForm>
    </Modal>
  );
}

const reviewPageSize = 5;
const reviewSorts = {
  newest: { sort: "createdOn", direction: "desc" },
  highest: { sort: "rating", direction: "desc" },
  lowest: { sort: "rating", direction: "asc" },
};

/** Customer reviews, paged by the API (summary, sort and a pager); report opens a form modal, deleting your own asks first. */
export function ProductReviews({ productId, user, onNavigate }) {
  const [reporting, setReporting] = useState(null);
  const [deleting, setDeleting] = useState(null);
  const [order, setOrder] = useState("newest");
  const [page, setPage] = useState(1);
  const [state, setState] = useState({ items: [], totalCount: 0, hasMore: false, loading: true });
  const [summary, setSummary] = useState({ reviewCount: 0, averageRating: 0 });
  const load = useCallback(async () => {
    setState((current) => ({ ...current, loading: true }));
    try {
      const result = (await allApi.reviews.page(productId, { page, pageSize: reviewPageSize, ...reviewSorts[order] })).data;
      setState({ items: result?.items || [], totalCount: result?.totalCount || 0, hasMore: Boolean(result?.hasMore), loading: false });
      setSummary((await allApi.reviews.summary(productId)).data || { reviewCount: 0, averageRating: 0 });
    } catch {
      setState((current) => ({ ...current, loading: false }));
    }
  }, [productId, page, order]);
  useEffect(() => {
    load();
  }, [load]);
  const reviews = state.items;
  const average = Number(summary.averageRating) || 0;

  return (
    <section className="detail-card" aria-labelledby="reviews-title">
      <div className="detail-card__heading">
        <h2 id="reviews-title">{translate("store.reviews.title")}</h2>
        {summary.reviewCount > 0 && (
          <span className="review-summary">
            <Stars rating={average} />
            <strong>{average.toFixed(1)}</strong>
            <span className="muted">({summary.reviewCount})</span>
          </span>
        )}
      </div>
      {state.totalCount > 1 && (
        <Select
          prefix={translate("store.reviews.sortBy")}
          aria-label={translate("store.reviews.sortBy")}
          value={order}
          onChange={(event) => {
            setOrder(event.target.value);
            setPage(1);
          }}
          options={Object.keys(reviewSorts).map((key) => ({ value: key, label: translate("store.reviews.sort." + key) }))}
        />
      )}
      {!state.loading && reviews.length === 0 && <EmptyState icon="star" hint={translate("store.reviews.none")} />}
      <div className="review-list">
        {reviews.map((review) => (
          <article className="review-row" key={review.id}>
            <div className="review-row__head">
              <Stars rating={review.rating} />
              <small className="muted">{dateTime(review.createdOn)}</small>
            </div>
            <p>{review.comment || translate("store.reviews.noComment")}</p>
            {user?.userId === review.userId ? (
              <button type="button" className="text-button danger-text" onClick={() => setDeleting(review)}>
                {translate("store.reviews.delete")}
              </button>
            ) : (
              <button
                type="button"
                className="text-button"
                onClick={() => (user ? setReporting(review) : onNavigate(routes.signIn))}
              >
                {translate("store.reviews.report")}
              </button>
            )}
          </article>
        ))}
      </div>
      {(state.hasMore || page > 1) && (
        <Pager page={page} totalPages={Math.max(1, Math.ceil(state.totalCount / reviewPageSize))} hasMore={state.hasMore} loading={state.loading} onChange={setPage} />
      )}
      {reporting && <ReportReviewDialog productId={productId} review={reporting} onClose={() => setReporting(null)} />}
      {deleting && (
        <ConfirmDialog
          title={translate("store.reviews.deleteTitle")}
          message={translate("store.reviews.deleteMessage")}
          confirmLabel={translate("store.reviews.delete")}
          onClose={() => setDeleting(null)}
          onConfirm={async () => {
            await allApi.reviews.removeMine(productId, deleting.id);
            if (reviews.length === 1 && page > 1) setPage(page - 1);
            else load();
            toast.success(translate("store.reviews.deleted"));
          }}
        />
      )}
    </section>
  );
}
