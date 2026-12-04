import { managementColumns } from "../../constants/managementColumns";
import { Modal } from "../../components/ui/Modal";
import { EntityRows } from "../../components/ui/EntityRows";
import { ProductImageUrlForm } from "./forms/ProductImageUrlForm";
import { ProductUploadForm } from "./forms/ProductUploadForm";
import { VariantEditorForm } from "./forms/VariantEditorForm";
import { ProductCreateForm } from "./forms/ProductCreateForm";
import { ProductTaxForm } from "../TaxSettingsPanel";
import { CatalogProductEditor } from "../../features/CatalogProductEditor";
import { GalleryImageEditor } from "../../features/GalleryImageEditor";
import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { shopApi } from "../../apis/shopApi";
import { Button } from "../../components/ui/Button";
import { FormField, Select, TextInput } from "../../components/ui/FormField";
import { initial } from "./managementDefaults";
import { useAction } from "../../hooks/useAction";
import { FormDialog } from "../../components/ui/FormDialog";
export function CatalogPanel({
  shops,
  categories
}) {
  const [lookup, setLookup] = useState("");
  const action = useAction();
  const [products, setProducts] = useState([]);
  const [form, setForm] = useState(initial.product);
  const [selected, setSelected] = useState(null);
  const [variants, setVariants] = useState([]);
  const [images, setImages] = useState([]);
  const [variant, setVariant] = useState(initial.variant);
  const [variantId, setVariantId] = useState("");
  const [imageUrl, setImageUrl] = useState("");
  const [alt, setAlt] = useState("");
  const [upload, setUpload] = useState(null);
  useEffect(() => {
    if (!form.shopId && shops[0]?.id) setForm(f => ({
      ...f,
      shopId: shops[0].id
    }));
    if (!form.categoryId && categories[0]) setForm(f => ({
      ...f,
      categoryId: categories[0].id || categories[0].categoryId
    }));
  }, [shops, categories]);
  const loadProducts = async () => {
    try {
      const result = await allApi.products.list();
      setProducts((result.data || []).filter(product => shops.some(shop => shop.id === product.shopId)));
    } catch (e) {
      action.setError(e.message);
    }
  };
  useEffect(() => {
    loadProducts();
  }, [shops]);
  const selectProduct = async p => {
    setSelected(null);
    setVariant(initial.variant);
    setVariantId("");
    action.setError("");
    try {
      const productId = p.productId || p.id;
      const detail = await allApi.products.managed(productId);
      setSelected(detail.data);
      const results = await Promise.allSettled([allApi.variants.list(productId), allApi.images.list(productId)]);
      setVariants(results[0].status === "fulfilled" ? results[0].value.data || [] : []);
      setImages(results[1].status === "fulfilled" ? results[1].value.data || [] : []);
      const failure = results.find(result => result.status === "rejected");
      if (failure) action.setError(failure.reason.message);
    } catch (exception) {
      action.setError(exception.message);
    }
  };
  const createProduct = async event => {
    event.preventDefault();
    const body = {
      ...form,
      unitQuantity: Number(form.unitQuantity),
      unitPrice: Number(form.unitPrice)
    };
    const ok = await action.run(() => shopApi.createProduct(body), "Product created.");
    if (ok) {
      setForm({
        ...initial.product,
        shopId: form.shopId,
        categoryId: form.categoryId
      });
      loadProducts();
    }
  };
  const saveVariant = async event => {
    event.preventDefault();
    const productId = selected.productId || selected.id;
    const body = {
      ...variant,
      unitQuantity: Number(variant.unitQuantity),
      unitPrice: Number(variant.unitPrice),
      currencyCode: variant.currencyCode.toUpperCase()
    };
    const ok = await action.run(() => variantId ? allApi.variants.update(productId, variantId, body) : allApi.variants.create(productId, body), variantId ? "Variant updated." : "Variant created.");
    if (ok) {
      setVariant(initial.variant);
      setVariantId("");
      selectProduct(selected);
    }
  };
  const saveImage = async event => {
    event.preventDefault();
    const productId = selected.productId || selected.id;
    const formData = new FormData();
    formData.append("file", upload);
    formData.append("altText", alt);
    formData.append("sortOrder", String(images.length));
    const ok = await action.run(() => allApi.images.upload(productId, formData), "Image uploaded.");
    if (ok) {
      setUpload(null);
      setAlt("");
      selectProduct(selected);
    }
  };
  return <div className="workflow-grid"><FormDialog title="Product" revision={action.revision} busy={action.busy}><ProductCreateForm categories={categories} createProduct={createProduct} form={form} setForm={setForm} shops={shops} /></FormDialog>
    <div className="management-panel"><EntityRows title="Products" items={[...new Map(products.map(product => [product.productId, product])).values()]} label={product => product.name} detail={product => product.sku || product.unitName} onEdit={selectProduct} /><details><summary>Open an unlisted product by ID</summary><Select value={selected?.productId || selected?.id || ""} onChange={e => {
          const p = products.find(x => (x.productId || x.id) === e.target.value);
          if (p) selectProduct(p);
        }} options={[...new Map(products.map(p => [p.productId || p.id, p])).values()].map(p => ({
          value: p.productId || p.id,
          label: p.name
        }))} /><p className="muted">Select a product to edit its details, variants, and gallery.</p><FormField label="Or open a product by ID"><TextInput value={lookup} onChange={event => setLookup(event.target.value)} /></FormField><Button variant="secondary" disabled={!lookup.trim()} onClick={() => selectProduct({
          productId: lookup.trim()
        })}>Open product</Button></details></div>
    {selected && <Modal wide title={selected.name} onClose={() => setSelected(null)}><ProductTaxForm key={selected.productId || selected.id} productId={selected.productId || selected.id} name={selected.name} /><CatalogProductEditor product={selected} categories={categories} onSaved={async updated => {
        setSelected(updated);
        await loadProducts();
      }} onDeleted={async () => {
        setSelected(null);
        await loadProducts();
      }} /><div className="management-panel"><h3>Variants · {selected.name}</h3><FormDialog title="Variant" editKey={variantId} revision={action.revision} busy={action.busy} onClose={() => {
          setVariantId("");
          setVariant(initial.variant);
        }}><VariantEditorForm saveVariant={saveVariant} setVariant={setVariant} setVariantId={setVariantId} variant={variant} variantId={variantId} /></FormDialog><EntityRows items={variants} title="Variants" label={v => [v.SKU || v.sku, " \xB7 ", v.unitQuantity, v.unitName].join("")} detail={v => ["\u20B9", Number(v.unitPrice).toFixed(2), " \xB7 ", v.isActive ? "Active" : "Inactive"].join("")} onEdit={v => {
          setVariantId(v.id);
          setVariant({
            SKU: v.sku || v.SKU,
            unitName: v.unitName,
            unitQuantity: v.unitQuantity,
            unitPrice: v.unitPrice,
            currencyCode: v.currencyCode,
            isDefault: v.isDefault,
            isActive: v.isActive
          });
        }} onDelete={async v => {
          await action.run(() => allApi.variants.remove(selected.productId || selected.id, v.id), "Variant deleted.");
          selectProduct(selected);
        }} columns={managementColumns.variants} /></div>
      <div className="management-panel"><h3>Product images</h3><FormDialog title="Product image" revision={action.revision} busy={action.busy}><ProductUploadForm alt={alt} saveImage={saveImage} setAlt={setAlt} setUpload={setUpload} upload={upload} /></FormDialog><FormDialog title="Add image from URL" revision={action.revision} busy={action.busy}><ProductImageUrlForm action={action} alt={alt} imageUrl={imageUrl} images={images} selectProduct={selectProduct} selected={selected} setImageUrl={setImageUrl} /></FormDialog><div className="image-strip">{images.map(image => <GalleryImageEditor key={image.id} image={image} productId={selected.productId || selected.id} onChanged={() => selectProduct(selected)} />)}</div></div></Modal>}{action.alert}</div>;
}