import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { taxApi } from "../apis/taxApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextInput } from "../components/ui/FormField";

export function ProductTaxForm({ productId, name }) {
  const [form, setForm] = useState({ gstRate: "0", hsnCode: "" });
  const [busy, setBusy] = useState(true);
  const [loaded, setLoaded] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  useEffect(() => {
    let active = true;
    setBusy(true);
    setLoaded(false);
    setError("");
    setMessage("");
    taxApi
      .product(productId)
      .then(({ data }) => {
        if (active) {
          setForm({
            gstRate: String(data.gstRate),
            hsnCode: data.hsnCode || "",
          });
          setLoaded(true);
        }
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      })
      .finally(() => {
        if (active) setBusy(false);
      });
    return () => {
      active = false;
    };
  }, [productId]);
  return (
    <form
      className="form-card"
      onSubmit={async (event) => {
        event.preventDefault();
        if (busy || !loaded) return;
        setBusy(true);
        setError("");
        setMessage("");
        try {
          await taxApi.saveProduct(productId, {
            gstRate: Number(form.gstRate),
            hsnCode: form.hsnCode.trim() || null,
          });
          setMessage(
            "GST settings saved. Existing order bills stay unchanged.",
          );
        } catch (exception) {
          setError(exception.message);
        } finally {
          setBusy(false);
        }
      }}
    >
      <h3>Product GST · {name}</h3>
      <p className="muted">
        Selling prices already include GST. Enter the verified rate and
        classification for this product; all its variants use these settings.
      </p>
      <FormField label="GST rate (%)">
        <TextInput
          required
          disabled={busy || !loaded}
          type="number"
          min="0"
          max="100"
          step="0.01"
          value={form.gstRate}
          onChange={(event) =>
            setForm({ ...form, gstRate: event.target.value })
          }
        />
      </FormField>
      <FormField
        label="HSN code"
        hint="Use 4, 6 or 8 digits. Required for a non-zero GST rate."
      >
        <TextInput
          required={Number(form.gstRate) > 0}
          disabled={busy || !loaded}
          inputMode="numeric"
          pattern="[0-9]{4}([0-9]{2})?([0-9]{2})?"
          maxLength={8}
          value={form.hsnCode}
          onChange={(event) =>
            setForm({ ...form, hsnCode: event.target.value })
          }
        />
      </FormField>
      <Button disabled={busy || !loaded} type="submit">
        {busy ? "Loading / saving…" : "Save product GST"}
      </Button>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {message && <p role="status">{message}</p>}
    </form>
  );
}

function BranchTaxForm({ shopId, branchId, name }) {
  const [form, setForm] = useState({
    gstin: "",
    deliveryGstRate: "0",
    deliverySacCode: "",
  });
  const [busy, setBusy] = useState(true);
  const [loaded, setLoaded] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  useEffect(() => {
    let active = true;
    setBusy(true);
    setLoaded(false);
    setError("");
    setMessage("");
    taxApi
      .branch(shopId, branchId)
      .then(({ data }) => {
        if (active) {
          setForm({
            gstin: data.gstin || "",
            deliveryGstRate: String(data.deliveryGstRate),
            deliverySacCode: data.deliverySacCode || "",
          });
          setLoaded(true);
        }
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      })
      .finally(() => {
        if (active) setBusy(false);
      });
    return () => {
      active = false;
    };
  }, [shopId, branchId]);
  return (
    <form
      className="form-card"
      onSubmit={async (event) => {
        event.preventDefault();
        if (busy || !loaded) return;
        setBusy(true);
        setError("");
        setMessage("");
        try {
          await taxApi.saveBranch(shopId, branchId, {
            gstin: form.gstin.trim() || null,
            deliveryGstRate: Number(form.deliveryGstRate),
            deliverySacCode: form.deliverySacCode.trim() || null,
          });
          setMessage("Seller and delivery GST settings saved.");
        } catch (exception) {
          setError(exception.message);
        } finally {
          setBusy(false);
        }
      }}
    >
      <h3>Seller GST · {name}</h3>
      <p className="muted">
        Use the registration for this dispatch branch. Its GSTIN state code is
        compared with the delivery address state. Delivery fees also include any
        configured GST.
      </p>
      <FormField label="Seller GSTIN">
        <TextInput
          disabled={busy || !loaded}
          maxLength={15}
          pattern="[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]"
          value={form.gstin}
          onChange={(event) =>
            setForm({ ...form, gstin: event.target.value.toUpperCase() })
          }
        />
      </FormField>
      <FormField label="GST included in delivery fee (%)">
        <TextInput
          required
          disabled={busy || !loaded}
          type="number"
          min="0"
          max="100"
          step="0.01"
          value={form.deliveryGstRate}
          onChange={(event) =>
            setForm({ ...form, deliveryGstRate: event.target.value })
          }
        />
      </FormField>
      <FormField label="Delivery SAC code">
        <TextInput
          required={Number(form.deliveryGstRate) > 0}
          disabled={busy || !loaded}
          pattern="[0-9]{6}"
          inputMode="numeric"
          maxLength={6}
          value={form.deliverySacCode}
          onChange={(event) =>
            setForm({ ...form, deliverySacCode: event.target.value })
          }
        />
      </FormField>
      <Button disabled={busy || !loaded} type="submit">
        {busy ? "Loading / saving…" : "Save seller GST"}
      </Button>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {message && <p role="status">{message}</p>}
    </form>
  );
}

export function TaxSettingsPanel({ shops }) {
  const [shopId, setShopId] = useState(shops[0]?.id || "");
  const [branches, setBranches] = useState([]);
  const [branchId, setBranchId] = useState("");
  const [products, setProducts] = useState([]);
  const [productId, setProductId] = useState("");
  const [error, setError] = useState("");
  useEffect(() => {
    setShopId((current) =>
      shops.some((shop) => shop.id === current) ? current : shops[0]?.id || "",
    );
  }, [shops]);
  useEffect(() => {
    let active = true;
    setBranches([]);
    setProducts([]);
    setBranchId("");
    setProductId("");
    setError("");
    if (shopId)
      Promise.all([
        allApi.branches.list(shopId),
        allApi.products.list(`shopId=${encodeURIComponent(shopId)}`),
      ])
        .then(([branchList, productList]) => {
          if (active) {
            setBranches(branchList.data || []);
            setProducts([
              ...new Map(
                (productList.data || []).map((product) => [
                  product.productId,
                  product,
                ]),
              ).values(),
            ]);
          }
        })
        .catch((exception) => {
          if (active) setError(exception.message);
        });
    return () => {
      active = false;
    };
  }, [shopId]);
  return (
    <div className="management-panel">
      <h2>GST settings</h2>
      <p className="muted">
        Configure verified tax rates and seller registration before selling
        taxable products. Prices include GST; checkout extracts it after
        discounts.
      </p>
      <FormField label="Shop">
        <Select
          value={shopId}
          onChange={(event) => setShopId(event.target.value)}
          options={shops.map((shop) => ({ value: shop.id, label: shop.name }))}
        />
      </FormField>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      <div className="workflow-grid">
        <div>
          <FormField label="Dispatch branch">
            <Select
              value={branchId}
              onChange={(event) => setBranchId(event.target.value)}
              options={branches.map((branch) => ({
                value: branch.id,
                label: branch.name,
              }))}
            />
          </FormField>
          {branchId && (
            <BranchTaxForm
              key={branchId}
              shopId={shopId}
              branchId={branchId}
              name={branches.find((branch) => branch.id === branchId)?.name}
            />
          )}
        </div>
        <div>
          <FormField label="Product">
            <Select
              value={productId}
              onChange={(event) => setProductId(event.target.value)}
              options={products.map((product) => ({
                value: product.productId,
                label: product.name,
              }))}
            />
          </FormField>
          {productId && (
            <ProductTaxForm
              key={productId}
              productId={productId}
              name={
                products.find((product) => product.productId === productId)
                  ?.name
              }
            />
          )}
          <p className="muted">
            Products not yet visible in the storefront can be configured from
            Products & media after opening the product.
          </p>
        </div>
      </div>
    </div>
  );
}
