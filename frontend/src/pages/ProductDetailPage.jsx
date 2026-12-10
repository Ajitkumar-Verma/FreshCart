import { ProductGallery } from "../components/catalog/ProductGallery";
import { ProductAlertControl } from "../components/catalog/ProductAlertControl";
import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { authStorage } from "../apis/httpClient";
import { customerApi } from "../apis/customerApi";
import { Button } from "../components/ui/Button";
import {
  FormField,
  Select,
  TextArea,
  TextInput,
} from "../components/ui/FormField";
import { purchaseQuantityLimits } from "../constants/commerce";
import { routes } from "../constants/routes";
import { assetUrl, dateTime, money } from "../utils/format";
export function ProductDetailPage({ productId, onNavigate, onBuyNow }) {
  const [product, setProduct] = useState(null);
  const [variants, setVariants] = useState([]);
  const [variantId, setVariantId] = useState("");
  const [quantity, setQuantity] = useState("1");
  const [images, setImages] = useState([]);
  const [reviews, setReviews] = useState([]);
  const [lists, setLists] = useState([]);
  const [listId, setListId] = useState("");
  const [reportId, setReportId] = useState("");
  const [reason, setReason] = useState("");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);
  const [loading, setLoading] = useState(true);
  const user = authStorage.read();
  useEffect(() => {
    let active = true;
    setLoading(true);
    setError("");
    setProduct(null);
    Promise.all([
      allApi.products.get(productId),
      allApi.variants.list(productId),
      allApi.images.list(productId),
      allApi.reviews.list(productId),
    ])
      .then(([detail, options, gallery, ratings]) => {
        if (!active) return;
        setProduct(detail.data);
        setVariants(options.data || []);
        setVariantId(detail.data.productVariantId);
        setImages(gallery.data || []);
        setReviews(ratings.data || []);
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [productId]);
  useEffect(() => {
    if (!user?.userId) {
      setLists([]);
      return;
    }
    let active = true;
    allApi.wishlists
      .list()
      .then((result) => {
        if (active) {
          setLists(result.data || []);
          setListId(result.data?.[0]?.id || "");
        }
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      });
    return () => {
      active = false;
    };
  }, [user?.userId]);
  const act = async (operation, success) => {
    setBusy(true);
    setError("");
    setMessage("");
    try {
      await operation();
      setMessage(success);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  const validQuantity =
    Number.isInteger(Number(quantity)) &&
    Number(quantity) >= 1 &&
    Number(quantity) <= purchaseQuantityLimits.maximum;
  const selected = variants.find((variant) => variant.id === variantId);
  return (
    <section className="section product-detail-page">
      <button
        className="text-button"
        onClick={() => onNavigate(routes.products)}
      >
        ← Back to products
      </button>
      {loading && <p role="status">Loading product…</p>}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {message && <p role="status">{message}</p>}
      {product && variantId && (
        <ProductAlertControl
          key={variantId}
          variantId={variantId}
          label={`${product.name} · ${selected?.unitQuantity ?? product.unitQuantity} ${selected?.unitName || product.unitName} · ${money(selected?.unitPrice ?? product.price, selected?.currencyCode || product.currencyCode)}`}
          userId={user?.userId}
          onNavigate={onNavigate}
        />
      )}
      {product && (
        <>
          <div className="product-detail-layout">
            <ProductGallery images={images} product={product} />
            <div className="detail-copy">
              <p className="eyebrow">FRESH FROM YOUR LOCAL SHOP</p>
              <h1>{product.name}</h1>
              <p className="preserve-lines">
                {product.description || "Fresh produce from a local shop."}
              </p>
              <h3>Fresh from a local shop</h3>
              <p className="muted">
                Choose a pack and quantity. Confirm branch availability,
                delivery and offers at checkout.
              </p>
            </div>
            <aside className="detail-purchase">
              <FormField label="Choose a pack">
                <Select
                  value={variantId}
                  onChange={(event) => setVariantId(event.target.value)}
                  options={variants
                    .filter((variant) => variant.isActive)
                    .map((variant) => ({
                      value: variant.id,
                      label: `${variant.unitQuantity} ${variant.unitName} · ${money(variant.unitPrice, variant.currencyCode)}`,
                    }))}
                />
              </FormField>
              {product.taxConfigured && (
                <p className="muted">
                  Price includes GST ({product.gstRate}%).
                  {product.hsnCode && ` HSN: ${product.hsnCode}.`}
                </p>
              )}
              <FormField label="Quantity">
                <TextInput
                  type="number"
                  min="1"
                  max={purchaseQuantityLimits.maximum}
                  step="1"
                  required
                  value={quantity}
                  onChange={(event) => setQuantity(event.target.value)}
                />
              </FormField>
              <strong className="detail-purchase__price">
                {money(
                  selected?.unitPrice ?? product.price,
                  selected?.currencyCode || product.currencyCode,
                )}
              </strong>
              <div
                className="product-purchase-actions"
                role="group"
                aria-label="Product purchase actions"
              >
                <Button
                  disabled={busy || !variantId || !validQuantity}
                  onClick={() =>
                    act(
                      () =>
                        customerApi.addCartItem(variantId, {
                          quantity: Number(quantity),
                        }),
                      "",
                    )
                  }
                >
                  Add to cart
                </Button>
                <Button
                  disabled={busy || !variantId || !validQuantity}
                  onClick={() => onBuyNow(variantId, Number(quantity))}
                >
                  Buy now
                </Button>
                <Button
                  variant="secondary"
                  onClick={() => onNavigate(routes.cart)}
                >
                  View cart
                </Button>
              </div>
            </aside>
          </div>
          <div className="management-panel">
            <h2>Save for later</h2>
            {user && lists.length ? (
              <div className="form-grid">
                <FormField label="Wishlist">
                  <Select
                    value={listId}
                    onChange={(event) => setListId(event.target.value)}
                    options={lists.map((list) => ({
                      value: list.id,
                      label: list.name,
                    }))}
                  />
                </FormField>
                <Button
                  variant="secondary"
                  disabled={busy || !listId}
                  onClick={() =>
                    act(
                      () => allApi.wishlists.add(listId, productId),
                      "Saved to your wishlist.",
                    )
                  }
                >
                  Save product
                </Button>
              </div>
            ) : (
              <p>Create a wishlist to save this product.</p>
            )}
            <button
              className="text-button"
              onClick={() => onNavigate(routes.wishlists)}
            >
              Manage wishlists
            </button>
          </div>
          <div className="management-panel">
            <h2>Customer reviews</h2>
            {reviews.map((review) => (
              <article className="review-row" key={review.id}>
                <strong>{review.rating} / 5</strong>
                <p>{review.comment || "No comment"}</p>
                <small>{dateTime(review.createdOn)}</small>
                <div className="workflow-actions">
                  {user?.userId === review.userId ? (
                    <button
                      className="text-button danger-text"
                      disabled={busy}
                      onClick={() => {
                        if (window.confirm("Delete your review?"))
                          act(async () => {
                            await allApi.reviews.removeMine(
                              productId,
                              review.id,
                            );
                            setReviews((current) =>
                              current.filter((item) => item.id !== review.id),
                            );
                          }, "Review deleted.");
                      }}
                    >
                      Delete my review
                    </button>
                  ) : (
                    <button
                      className="text-button"
                      onClick={() =>
                        user
                          ? setReportId(review.id)
                          : onNavigate(routes.signIn)
                      }
                    >
                      Report review
                    </button>
                  )}
                </div>
                {reportId === review.id && (
                  <form
                    className="form-card"
                    onSubmit={(event) => {
                      event.preventDefault();
                      act(async () => {
                        await allApi.reviews.report(productId, review.id, {
                          reason,
                        });
                        setReportId("");
                        setReason("");
                      }, "Review reported.");
                    }}
                  >
                    <FormField label="Reason for report">
                      <TextArea
                        required
                        minLength={10}
                        maxLength={500}
                        value={reason}
                        onChange={(event) => setReason(event.target.value)}
                      />
                    </FormField>
                    <Button disabled={busy} type="submit">
                      Send report
                    </Button>
                  </form>
                )}
              </article>
            ))}
            {!reviews.length && (
              <p className="muted">
                No reviews yet. You can review purchased products from a
                delivered order.
              </p>
            )}
          </div>
        </>
      )}
    </section>
  );
}
