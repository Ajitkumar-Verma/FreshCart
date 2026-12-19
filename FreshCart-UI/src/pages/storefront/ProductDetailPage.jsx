import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { authStorage } from "../../api/httpClient";
import { customerApi } from "../../api/customerApi";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { ProductAlertControl } from "../../components/catalog/ProductAlertControl";
import { ProductFacts } from "../../components/catalog/ProductFacts";
import { ProductGallery } from "../../components/catalog/ProductGallery";
import { ProductReviews } from "../../components/catalog/ProductReviews";
import { SaveToWishlistDialog } from "../../components/catalog/SaveToWishlistDialog";
import { Icon } from "../../components/Icon";
import { FormField, Select } from "../../components/FormField";
import { QuantityStepper } from "../../components/QuantityStepper";
import { Skeleton } from "../../components/Skeleton";
import { StatusChip } from "../../components/StatusChip";
import { purchaseQuantityLimits } from "../../config/commerce";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";
import { money } from "../../utils/format";
import { toast } from "../../utils/toast";

function DetailSkeleton() {
  return (
    <div className="product-detail-layout" aria-busy="true" aria-hidden="true">
      <Skeleton height="auto" radius="var(--radius-xl)" className="detail-skeleton__media" />
      <div className="detail-copy">
        <Skeleton width="30%" height={14} />
        <Skeleton width="80%" height={34} />
        <Skeleton width="100%" height={14} />
        <Skeleton width="90%" height={14} />
        <Skeleton width="40%" height={36} />
      </div>
    </div>
  );
}

export function ProductDetailPage({ productId, onNavigate, onBuyNow }) {
  const [product, setProduct] = useState(null);
  const [variants, setVariants] = useState([]);
  const [variantId, setVariantId] = useState("");
  const [quantity, setQuantity] = useState(1);
  const [images, setImages] = useState([]);
  const [reviews, setReviews] = useState([]);
  const [lists, setLists] = useState([]);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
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
        if (active) setLists(result.data || []);
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      });
    return () => {
      active = false;
    };
  }, [user?.userId]);
  const validQuantity =
    Number.isInteger(Number(quantity)) &&
    Number(quantity) >= 1 &&
    Number(quantity) <= purchaseQuantityLimits.maximum;
  const selected = variants.find((variant) => variant.id === variantId);
  const unitPrice = selected?.unitPrice ?? product?.price;
  const currencyCode = selected?.currencyCode || product?.currencyCode;
  const addToCart = async () => {
    setBusy(true);
    try {
      await customerApi.addCartItem(variantId, { quantity: Number(quantity) });
      toast.success(translate("store.cart.added", { name: product.name }));
    } catch {
      /* The request layer reports the failure. */
    } finally {
      setBusy(false);
    }
  };
  const purchaseButtons = (
    <>
      <Button icon="cart" disabled={busy || !variantId || !validQuantity} loading={busy} onClick={addToCart}>
        {translate("catalog.add")}
      </Button>
      <Button
        variant="purchase"
        disabled={busy || !variantId || !validQuantity}
        onClick={() => onBuyNow(variantId, Number(quantity))}
      >
        {translate("catalog.buy")}
      </Button>
    </>
  );
  return (
    <section className="section product-detail-page">
      <nav className="breadcrumb" aria-label={translate("store.breadcrumb")}>
        <button type="button" className="text-button" onClick={() => onNavigate(routes.products)}>
          <Icon name="arrowLeft" size={16} /> {translate("store.detail.back")}
        </button>
      </nav>
      {loading && <DetailSkeleton />}
      {error && (
        <Alert type="error">
          {error}{" "}
          <button type="button" className="text-button" onClick={() => onNavigate(routes.products)}>
            {translate("store.category.browseAll")}
          </button>
        </Alert>
      )}
      {product && (
        <>
          <div className="product-detail-layout">
            <ProductGallery images={images} product={product} />
            <div className="detail-copy">
              <div className="detail-copy__chips">
                {product.categoryName && <StatusChip tone="success" dot={false}>{product.categoryName}</StatusChip>}
                {product.shopName && <StatusChip tone="info" dot={false}>{product.shopName}</StatusChip>}
                <StatusChip tone={product.isAvailable === false ? "danger" : "success"}>
                  {translate(product.isAvailable === false ? "catalog.unavailable" : "catalog.available")}
                </StatusChip>
              </div>
              <h1>{product.name}</h1>
              <p className="detail-copy__price">
                <strong>{money(unitPrice, currencyCode)}</strong>
                {selected && <span className="muted">/ {selected.unitQuantity} {selected.unitName}</span>}
              </p>
              {product.taxConfigured && (
                <p className="muted">
                  {translate("store.detail.gst", { rate: product.gstRate })}
                  {product.hsnCode && " " + translate("store.detail.hsn", { code: product.hsnCode })}
                </p>
              )}
              <p className="preserve-lines">{product.description || translate("store.detail.fallback")}</p>
              <p className="muted">{translate("store.detail.help")}</p>
            </div>
            <aside className="detail-purchase" aria-label={translate("store.detail.purchase")}>
              <FormField label={translate("store.detail.pack")}>
                <Select
                  name="productVariantId"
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
              <div className="field">
                <span className="field__label">{translate("store.detail.quantity")}</span>
                <QuantityStepper
                  name={product.name}
                  value={quantity}
                  onChange={setQuantity}
                  max={purchaseQuantityLimits.maximum}
                  disabled={busy}
                />
              </div>
              <div className="detail-purchase__total">
                <span className="muted">{translate("store.detail.total")}</span>
                <strong>{money(Number(unitPrice || 0) * Number(quantity || 0), currencyCode)}</strong>
              </div>
              <div className="detail-actions" role="group" aria-label={translate("store.detail.actions")}>
                {purchaseButtons}
              </div>
              <div className="detail-purchase__links">
                <Button variant="ghost" size="small" onClick={() => onNavigate(routes.cart)}>
                  <Icon name="cart" size={16} /> {translate("store.detail.viewCart")}
                </Button>
                <Button
                  variant="ghost"
                  size="small"
                  onClick={() => (user ? setSaving(true) : onNavigate(routes.signIn))}
                >
                  <Icon name="heart" size={16} /> {translate("store.detail.save")}
                </Button>
                {variantId && (
                  <ProductAlertControl
                    key={variantId}
                    variantId={variantId}
                    label={`${product.name} · ${selected?.unitQuantity ?? product.unitQuantity} ${selected?.unitName || product.unitName} · ${money(unitPrice, currencyCode)}`}
                    userId={user?.userId}
                    onNavigate={onNavigate}
                  />
                )}
              </div>
            </aside>
          </div>
          <ProductFacts product={product} />
          <ProductReviews
            productId={productId}
            reviews={reviews}
            user={user}
            onNavigate={onNavigate}
            onRemoved={(id) => setReviews((current) => current.filter((item) => item.id !== id))}
          />
        </>
      )}
      {product && (
        <div className="sticky-actions detail-bar" role="group" aria-label={translate("store.detail.actions")}>
          <div className="detail-bar__total">
            <small className="muted">{translate("store.detail.total")}</small>
            <strong>{money(Number(unitPrice || 0) * Number(quantity || 0), currencyCode)}</strong>
          </div>
          {purchaseButtons}
        </div>
      )}
      {saving && (
        <SaveToWishlistDialog
          productId={productId}
          productName={product?.name || ""}
          lists={lists}
          onClose={() => setSaving(false)}
          onNavigate={onNavigate}
        />
      )}
    </section>
  );
}
