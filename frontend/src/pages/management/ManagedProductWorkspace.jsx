import { routes } from "../../constants/routes";
import { managementColumns } from "../../constants/managementColumns";
import { EntityRows } from "../../components/ui/EntityRows";
import { ProductImageUrlForm } from "./forms/ProductImageUrlForm";
import { ProductUploadForm } from "./forms/ProductUploadForm";
import { VariantEditorForm } from "./forms/VariantEditorForm";
import { ProductTaxForm } from "../TaxSettingsPanel";
import { CatalogProductEditor } from "../../features/CatalogProductEditor";
import { GalleryImageEditor } from "../../features/GalleryImageEditor";
import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { initial } from "./managementDefaults";
import { useAction } from "../../hooks/useAction";
import { FormDialog } from "../../components/ui/FormDialog";
export function ManagedProductWorkspace({
  shops,
  categories,
  productId,
  section = "overview",
  onNavigate,
}) {
  const action = useAction();
  const [selected, setSelected] = useState(null);
  const [variants, setVariants] = useState([]);
  const [images, setImages] = useState([]);
  const [variant, setVariant] = useState(initial.variant);
  const [variantId, setVariantId] = useState("");
  const [imageUrl, setImageUrl] = useState("");
  const [alt, setAlt] = useState("");
  const [upload, setUpload] = useState(null);
  const selectProduct = async (p) => {
    setSelected(null);
    setVariant(initial.variant);
    setVariantId("");
    action.setError("");
    try {
      const productId = p.productId || p.id;
      const detail = await allApi.products.managed(productId);
      setSelected(detail.data);
      const results = await Promise.allSettled([
        allApi.variants.list(productId),
        allApi.images.list(productId),
      ]);
      setVariants(
        results[0].status === "fulfilled" ? results[0].value.data || [] : [],
      );
      setImages(
        results[1].status === "fulfilled" ? results[1].value.data || [] : [],
      );
      const failure = results.find((result) => result.status === "rejected");
      if (failure) action.setError(failure.reason.message);
    } catch (exception) {
      action.setError(exception.message);
      setLoadError(
        "This product could not be loaded. Return to the product list and try again.",
      );
    }
  };
  const saveVariant = async (event) => {
    event.preventDefault();
    const productId = selected.productId || selected.id;
    const body = {
      ...variant,
      unitQuantity: Number(variant.unitQuantity),
      unitPrice: Number(variant.unitPrice),
      currencyCode: variant.currencyCode.toUpperCase(),
    };
    const ok = await action.run(
      () =>
        variantId
          ? allApi.variants.update(productId, variantId, body)
          : allApi.variants.create(productId, body),
      variantId ? "Variant updated." : "Variant created.",
    );
    if (ok) {
      setVariant(initial.variant);
      setVariantId("");
      selectProduct(selected);
    }
  };
  const saveImage = async (event) => {
    event.preventDefault();
    const productId = selected.productId || selected.id;
    const formData = new FormData();
    formData.append("file", upload);
    formData.append("altText", alt);
    formData.append("sortOrder", String(images.length));
    const ok = await action.run(
      () => allApi.images.upload(productId, formData),
      "Image uploaded.",
    );
    if (ok) {
      setUpload(null);
      setAlt("");
      selectProduct(selected);
    }
  };
  const [loadError, setLoadError] = useState("");
  const go = (next) =>
    onNavigate(routes.managedProductPrefix + productId + ":" + next);
  useEffect(() => {
    selectProduct({
      productId,
    });
  }, [productId]);
  return (
    <div className="managed-product-workspace">
      {!selected ? (
        <p role="status">{loadError || "Loading product…"}</p>
      ) : (
        <>
          <div className="section-heading">
            <div>
              <p className="eyebrow">PRODUCT MANAGEMENT</p>
              <h1>{selected.name}</h1>
              <p className="muted">
                {shops.find((shop) => shop.id === selected.shopId)?.name}
              </p>
            </div>
            <button
              className="button button--secondary"
              onClick={() => onNavigate(routes.adminProducts)}
            >
              All products
            </button>
          </div>
          <nav className="workspace-nav" aria-label="Product sections">
            {[
              ["overview", "Overview"],
              ["details", "Details"],
              ["variants", "Packs & prices"],
              ["tax", "GST"],
              ["images", "Images"],
            ].map(([key, label]) => (
              <button
                key={key}
                className={section === key ? "tab--active" : ""}
                onClick={() => go(key)}
              >
                {label}
              </button>
            ))}
          </nav>
          {section === "overview" && (
            <div className="workspace-options">
              <button
                className="workspace-option"
                onClick={() => go("details")}
              >
                <strong>Product details</strong>
                <span>Name, category and description</span>
              </button>
              <button
                className="workspace-option"
                onClick={() => go("variants")}
              >
                <strong>Packs & prices</strong>
                <span>Manage sellable variants</span>
              </button>
              <button className="workspace-option" onClick={() => go("tax")}>
                <strong>GST settings</strong>
                <span>Included tax rate and HSN</span>
              </button>
              <button className="workspace-option" onClick={() => go("images")}>
                <strong>Product images</strong>
                <span>Upload, sort and edit the gallery</span>
              </button>
            </div>
          )}
          {section === "tax" && (
            <ProductTaxForm
              key={selected.productId || selected.id}
              productId={selected.productId || selected.id}
              name={selected.name}
            />
          )}
          {section === "details" && (
            <CatalogProductEditor
              product={selected}
              categories={categories}
              onSaved={async (updated) => {
                setSelected(updated);
              }}
              onDeleted={async () => {
                onNavigate(routes.adminProducts);
              }}
            />
          )}
          {section === "variants" && (
            <div className="management-panel">
              <h3>Variants · {selected.name}</h3>
              <EntityRows
                items={variants}
                title="Variants"
                label={(v) =>
                  [v.SKU || v.sku, " \xB7 ", v.unitQuantity, v.unitName].join(
                    "",
                  )
                }
                detail={(v) =>
                  [
                    "\u20B9",
                    Number(v.unitPrice).toFixed(2),
                    " \xB7 ",
                    v.isActive ? "Active" : "Inactive",
                  ].join("")
                }
                onEdit={(v) => {
                  setVariantId(v.id);
                  setVariant({
                    SKU: v.sku || v.SKU,
                    unitName: v.unitName,
                    unitQuantity: v.unitQuantity,
                    unitPrice: v.unitPrice,
                    currencyCode: v.currencyCode,
                    isDefault: v.isDefault,
                    isActive: v.isActive,
                  });
                }}
                onDelete={async (v) => {
                  await action.run(
                    () =>
                      allApi.variants.remove(
                        selected.productId || selected.id,
                        v.id,
                      ),
                    "Variant deleted.",
                  );
                  selectProduct(selected);
                }}
                columns={managementColumns.variants}
                toolbarActions={
                  <FormDialog
                    title="Variant"
                    editKey={variantId}
                    revision={action.revision}
                    busy={action.busy}
                    onClose={() => {
                      setVariantId("");
                      setVariant(initial.variant);
                    }}
                  >
                    <VariantEditorForm
                      saveVariant={saveVariant}
                      setVariant={setVariant}
                      setVariantId={setVariantId}
                      variant={variant}
                      variantId={variantId}
                    />
                  </FormDialog>
                }
              />
            </div>
          )}
          {section === "images" && (
            <div className="management-panel">
              <h3>Product images</h3>
              <FormDialog
                title="Product image"
                revision={action.revision}
                busy={action.busy}
              >
                <ProductUploadForm
                  alt={alt}
                  saveImage={saveImage}
                  setAlt={setAlt}
                  setUpload={setUpload}
                  upload={upload}
                />
              </FormDialog>
              <FormDialog
                title="Add image from URL"
                revision={action.revision}
                busy={action.busy}
              >
                <ProductImageUrlForm
                  action={action}
                  alt={alt}
                  imageUrl={imageUrl}
                  images={images}
                  selectProduct={selectProduct}
                  selected={selected}
                  setImageUrl={setImageUrl}
                />
              </FormDialog>
              <div className="image-strip">
                {images.map((image) => (
                  <GalleryImageEditor
                    key={image.id}
                    image={image}
                    productId={selected.productId || selected.id}
                    onChanged={() => selectProduct(selected)}
                  />
                ))}
              </div>
            </div>
          )}
        </>
      )}
      {action.alert}
    </div>
  );
}
