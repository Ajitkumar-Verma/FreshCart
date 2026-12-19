import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { Button } from "../../components/Button";
import { ConfirmDialog } from "../../components/ConfirmDialog";
import { EmptyState } from "../../components/EmptyState";
import { Modal } from "../../components/Modal";
import { EntityManager } from "../../components/operations/EntityManager";
import { PageHeader } from "../../components/operations/PageHeader";
import { ActiveChip, activeText } from "../../components/operations/StatusBadges";
import { routes } from "../../config/routes";
import { CatalogProductEditor } from "../../forms/CatalogProductEditor";
import { GalleryImageEditor } from "../../forms/GalleryImageEditor";
import { ProductImageUrlForm } from "../../forms/ProductImageUrlForm";
import { ProductUploadForm } from "../../forms/ProductUploadForm";
import { VariantEditorForm } from "../../forms/VariantEditorForm";
import { translate } from "../../translations";
import { assetUrl, money } from "../../utils/format";
import { toast } from "../../utils/toast";
import { ProductTaxForm } from "./TaxSettingsPanel";

const sections = ["overview", "details", "variants", "tax", "images"];
const sectionKey = { overview: "sectionOverview", details: "sectionDetails", variants: "sectionVariants", tax: "sectionTax", images: "sectionImages" };
const optionKey = { details: "optDetails", variants: "optVariants", tax: "optTax", images: "optImages" };

function ProductImages({ productId, images, reload }) {
  const [dialog, setDialog] = useState(null);
  const close = () => setDialog(null);
  const done = async () => {
    close();
    await reload();
  };
  return (
    <div className="management-panel">
      <div className="mgmt-toolbar">
        <Button icon="plus" onClick={() => setDialog({ type: "upload" })}>
          {translate("mgmt.images.upload")}
        </Button>
        <Button variant="secondary" onClick={() => setDialog({ type: "url" })}>
          {translate("mgmt.images.fromUrl")}
        </Button>
      </div>
      {images.length ? (
        <ul className="image-grid">
          {images.map((image) => (
            <li className="image-grid__item" key={image.id}>
              <img src={assetUrl(image.imageUrl)} alt={image.altText || translate("mgmt.images.product")} loading="lazy" width="240" height="180" />
              <div className="image-grid__actions">
                <Button variant="secondary" size="small" onClick={() => setDialog({ type: "edit", image })}>
                  {translate("mgmt.common.edit")}
                </Button>
                <Button variant="danger" size="small" onClick={() => setDialog({ type: "remove", image })}>
                  {translate("mgmt.images.remove")}
                </Button>
              </div>
            </li>
          ))}
        </ul>
      ) : (
        <EmptyState hint={translate("mgmt.images.none")} icon="inbox" />
      )}
      {dialog?.type === "upload" && (
        <Modal title={translate("mgmt.images.upload")} size="sm" onClose={close}>
          <ProductUploadForm productId={productId} count={images.length} onSaved={done} onCancel={close} />
        </Modal>
      )}
      {dialog?.type === "url" && (
        <Modal title={translate("mgmt.images.fromUrl")} size="sm" onClose={close}>
          <ProductImageUrlForm productId={productId} count={images.length} onSaved={done} onCancel={close} />
        </Modal>
      )}
      {dialog?.type === "edit" && (
        <Modal title={translate("mgmt.images.editTitle")} size="sm" onClose={close}>
          <GalleryImageEditor productId={productId} image={dialog.image} onSaved={done} onCancel={close} />
        </Modal>
      )}
      {dialog?.type === "remove" && (
        <ConfirmDialog
          title={translate("mgmt.images.removeTitle")}
          message={translate("mgmt.images.removeMessage")}
          confirmLabel={translate("mgmt.images.remove")}
          onClose={close}
          onConfirm={async () => {
            await allApi.images.remove(productId, dialog.image.id);
            toast.success(translate("mgmt.images.removed"));
            await reload();
          }}
        />
      )}
    </div>
  );
}

export function ManagedProductWorkspace({ shops, categories, productId, section = "overview", onNavigate }) {
  const [selected, setSelected] = useState(null);
  const [variants, setVariants] = useState([]);
  const [images, setImages] = useState([]);
  const [loadError, setLoadError] = useState(false);
  const load = async () => {
    try {
      const detail = await allApi.products.managed(productId);
      setSelected(detail.data);
      const [variantResult, imageResult] = await Promise.allSettled([allApi.variants.list(productId), allApi.images.list(productId)]);
      setVariants(variantResult.status === "fulfilled" ? variantResult.value.data || [] : []);
      setImages(imageResult.status === "fulfilled" ? imageResult.value.data || [] : []);
    } catch {
      setLoadError(true);
    }
  };
  useEffect(() => {
    setSelected(null);
    setLoadError(false);
    load();
  }, [productId]);
  const go = (next) => onNavigate(routes.managedProductPrefix + productId + ":" + next);
  if (loadError)
    return (
      <EmptyState title={translate("mgmt.products.loadFailed")} icon="alert">
        <Button onClick={() => onNavigate(routes.adminProducts)}>{translate("mgmt.products.back")}</Button>
      </EmptyState>
    );
  if (!selected) return <p role="status">{translate("mgmt.products.loading")}</p>;
  const current = sections.includes(section) ? section : "overview";
  return (
    <div className="managed-product-workspace">
      <PageHeader
        eyebrow={shops.find((shop) => shop.id === selected.shopId)?.name}
        title={selected.name}
        actions={
          <Button variant="secondary" icon="arrowLeft" onClick={() => onNavigate(routes.adminProducts)}>
            {translate("mgmt.products.back")}
          </Button>
        }
      />
      <nav className="workspace-nav" aria-label={translate("mgmt.products.sections")}>
        {sections.map((key) => (
          <button key={key} type="button" className={current === key ? "tab--active" : ""} aria-current={current === key ? "page" : undefined} onClick={() => go(key)}>
            {translate("mgmt.products." + sectionKey[key])}
          </button>
        ))}
      </nav>
      {current === "overview" && (
        <div className="workspace-options">
          {sections.slice(1).map((key) => (
            <button type="button" className="workspace-option" key={key} onClick={() => go(key)}>
              <strong>{translate("mgmt.products." + sectionKey[key])}</strong>
              <span>{translate("mgmt.products." + optionKey[key])}</span>
            </button>
          ))}
        </div>
      )}
      {current === "tax" && <ProductTaxForm key={productId} productId={productId} name={selected.name} />}
      {current === "details" && (
        <CatalogProductEditor
          product={selected}
          categories={categories}
          onSaved={(updated) => setSelected(updated)}
          onDeleted={() => onNavigate(routes.adminProducts)}
        />
      )}
      {current === "variants" && (
        <EntityManager
          title={translate("mgmt.variants.title")}
          entity={translate("mgmt.variants.entity")}
          addLabel={translate("mgmt.variants.add")}
          items={variants}
          emptyHint={translate("mgmt.variants.none")}
          label={(variant) => [variant.sku || variant.SKU, [variant.unitQuantity, variant.unitName].join(" ")].join(" · ")}
          columns={[
            { key: "sku", label: translate("mgmt.variants.sku"), value: (v) => v.sku || v.SKU },
            { key: "pack", label: translate("mgmt.variants.pack"), value: (v) => v.unitQuantity + " " + v.unitName },
            { key: "price", label: translate("mgmt.variants.price"), value: (v) => money(v.unitPrice, v.currencyCode) },
            { key: "isActive", label: translate("mgmt.common.statusFilter"), value: (v) => activeText(v.isActive), render: (v) => <ActiveChip active={v.isActive} /> },
          ]}
          form={(variant, done, close) => <VariantEditorForm productId={productId} item={variant} onSaved={done} onCancel={close} />}
          onDelete={(variant) => allApi.variants.remove(productId, variant.id)}
          deletedText={translate("mgmt.variants.deleted")}
          deleteMessage={(variant) => translate("mgmt.variants.deleteMessage", { name: variant.sku || variant.SKU })}
          onChanged={load}
        />
      )}
      {current === "images" && <ProductImages productId={productId} images={images} reload={load} />}
    </div>
  );
}
