import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { taxApi } from "../../api/taxApi";
import { EmptyState } from "../../components/EmptyState";
import { FormField, TextInput } from "../../components/FormField";
import { EntityManager } from "../../components/operations/EntityManager";
import { FormActions } from "../../components/operations/FormActions";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { ValidatedForm } from "../../components/ValidatedForm";
import { useFormAction } from "../../hooks/useFormAction";
import { useFormValues } from "../../hooks/useFormValues";
import { translate } from "../../translations";

/** Loads a settings record once, then renders the form with its values. */
function useSettings(load) {
  const [state, setState] = useState({ loading: true, data: null, error: "" });
  useEffect(() => {
    let active = true;
    load()
      .then(({ data }) => active && setState({ loading: false, data, error: "" }))
      .catch((exception) => active && setState({ loading: false, data: null, error: exception.message }));
    return () => {
      active = false;
    };
  }, []);
  return state;
}

function ProductTaxFields({ productId, name, data, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({ gstRate: String(data.gstRate), hsnCode: data.hsnCode || "" });
  const save = async () => {
    const ok = await action.run(
      () => taxApi.saveProduct(productId, { gstRate: Number(values.gstRate), hsnCode: values.hsnCode.trim() || null }),
      translate("mgmt.tax.productSaved"),
    );
    if (ok) onSaved?.();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <p className="muted">{translate("mgmt.tax.productIntro", { name })}</p>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.tax.gstRate")}>
          <TextInput required type="number" inputMode="decimal" min="0" max="100" step="0.01" {...bind("gstRate")} />
        </FormField>
        <FormField label={translate("mgmt.tax.hsn")} hint={translate("mgmt.tax.hsnHint")}>
          <TextInput
            required={Number(values.gstRate) > 0}
            inputMode="numeric"
            pattern="[0-9]{4}([0-9]{2})?([0-9]{2})?"
            maxLength={8}
            {...bind("hsnCode")}
          />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.tax.saveProduct")} />
    </ValidatedForm>
  );
}

export function ProductTaxForm({ productId, name, onSaved, onCancel }) {
  const { loading, data, error } = useSettings(() => taxApi.product(productId));
  if (loading) return <p role="status">{translate("common.loading")}</p>;
  if (error) return <p className="field__error" role="alert">{error}</p>;
  return <ProductTaxFields productId={productId} name={name} data={data} onSaved={onSaved} onCancel={onCancel} />;
}

function BranchTaxFields({ shopId, branchId, name, data, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, set, bind } = useFormValues({
    gstin: data.gstin || "",
    deliveryGstRate: String(data.deliveryGstRate),
    deliverySacCode: data.deliverySacCode || "",
  });
  const save = async () => {
    const ok = await action.run(
      () =>
        taxApi.saveBranch(shopId, branchId, {
          gstin: values.gstin.trim() || null,
          deliveryGstRate: Number(values.deliveryGstRate),
          deliverySacCode: values.deliverySacCode.trim() || null,
        }),
      translate("mgmt.tax.branchSaved"),
    );
    if (ok) onSaved?.();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <p className="muted">{translate("mgmt.tax.branchIntro", { name })}</p>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.tax.gstin")}>
          <TextInput
            maxLength={15}
            pattern="[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]"
            {...bind("gstin")}
            onChange={(event) => set("gstin", event.target.value.toUpperCase())}
          />
        </FormField>
        <FormField label={translate("mgmt.tax.deliveryRate")}>
          <TextInput required type="number" inputMode="decimal" min="0" max="100" step="0.01" {...bind("deliveryGstRate")} />
        </FormField>
        <FormField label={translate("mgmt.tax.sac")}>
          <TextInput required={Number(values.deliveryGstRate) > 0} pattern="[0-9]{6}" inputMode="numeric" maxLength={6} {...bind("deliverySacCode")} />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.tax.saveBranch")} />
    </ValidatedForm>
  );
}

function BranchTaxForm(props) {
  const { loading, data, error } = useSettings(() => taxApi.branch(props.shopId, props.branchId));
  if (loading) return <p role="status">{translate("common.loading")}</p>;
  if (error) return <p className="field__error" role="alert">{error}</p>;
  return <BranchTaxFields {...props} data={data} />;
}

export function TaxSettingsPanel({ shops }) {
  const [shopId, setShopId] = useState("");
  const [branches, setBranches] = useState([]);
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(false);
  useEffect(() => {
    setShopId((current) => (shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""));
  }, [shops]);
  useEffect(() => {
    let active = true;
    setBranches([]);
    setProducts([]);
    if (!shopId) return undefined;
    setLoading(true);
    Promise.all([allApi.branches.list(shopId), allApi.products.list(`shopId=${encodeURIComponent(shopId)}`)])
      .then(([branchList, productList]) => {
        if (!active) return;
        setBranches(branchList.data || []);
        setProducts([...new Map((productList.data || []).map((product) => [product.productId, product])).values()]);
      })
      .catch(() => {})
      .finally(() => active && setLoading(false));
    return () => {
      active = false;
    };
  }, [shopId]);
  if (!shops.length) return <EmptyState hint={translate("mgmt.scope.noShops")} icon="store" />;
  const scope = <ScopeSelect shops={shops} value={shopId} onChange={setShopId} />;
  return (
    <div className="mgmt-stack">
      <p className="muted">{translate("mgmt.tax.intro")}</p>
      <EntityManager
        title={translate("mgmt.tax.branches")}
        entity={translate("mgmt.tax.branchEntity")}
        items={branches}
        loading={loading}
        emptyHint={translate("mgmt.scope.noBranches")}
        label={(branch) => branch.name}
        toolbar={scope}
        columns={[
          { key: "name", label: translate("mgmt.branches.name"), value: (b) => b.name },
          { key: "city", label: translate("mgmt.branches.city"), value: (b) => b.city },
          { key: "postalCode", label: translate("mgmt.branches.postalCode"), value: (b) => b.postalCode },
        ]}
        rowForms={[
          {
            label: translate("mgmt.tax.editGst"),
            title: (branch) => translate("mgmt.tax.branchTitle", { name: branch.name }),
            render: (branch, done, close) => (
              <BranchTaxForm key={branch.id} shopId={shopId} branchId={branch.id} name={branch.name} onSaved={done} onCancel={close} />
            ),
          },
        ]}
      />
      <EntityManager
        title={translate("mgmt.tax.products")}
        entity={translate("mgmt.products.entity")}
        items={products}
        loading={loading}
        emptyHint={translate("mgmt.products.none")}
        label={(product) => product.name}
        getKey={(product) => product.productId}
        columns={[
          { key: "name", label: translate("product.name"), value: (p) => p.name },
          { key: "category", label: translate("product.category"), value: (p) => p.categoryName },
        ]}
        rowForms={[
          {
            label: translate("mgmt.tax.editGst"),
            title: (product) => translate("mgmt.tax.productTitle", { name: product.name }),
            render: (product, done, close) => (
              <ProductTaxForm key={product.productId} productId={product.productId} name={product.name} onSaved={done} onCancel={close} />
            ),
          },
        ]}
      />
    </div>
  );
}
