import { useEffect, useState } from "react";
import { productAlertsApi } from "../../api/productAlertsApi";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";
import { toast } from "../../utils/toast";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { Checkbox, FormField, TextInput } from "../FormField";
import { Modal } from "../Modal";
import { ValidatedForm } from "../ValidatedForm";

export function ProductAlertControl({
  variantId,
  label,
  userId,
  onNavigate,
  onSaved,
  autoOpen = false,
  onDismiss,
}) {
  const [open, setOpen] = useState(autoOpen),
    [stock, setStock] = useState(false),
    [price, setPrice] = useState(false),
    [target, setTarget] = useState("");
  const [ready, setReady] = useState(false);
  const [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  useEffect(() => {
    let active = true;
    if (!userId) {
      setOpen(false);
      setStock(false);
      setPrice(false);
      setTarget("");
      setReady(false);
      setBusy(false);
      return () => {
        active = false;
      };
    }
    if (open && userId) {
      setBusy(true);
      setError("");
      setReady(false);
      setStock(false);
      setPrice(false);
      setTarget("");
      productAlertsApi
        .list()
        .then(({ data }) => {
          if (active) {
            const saved = data.find((item) => item.productVariantId === variantId);
            setStock(saved?.stockAlert || false);
            setPrice(saved?.priceAlert || false);
            setTarget(saved?.targetPrice != null ? String(saved.targetPrice) : "");
            setReady(true);
          }
        })
        .catch((exception) => {
          if (active) setError(exception.message);
        })
        .finally(() => {
          if (active) setBusy(false);
        });
    }
    return () => {
      active = false;
    };
  }, [open, userId, variantId]);
  const close = () => {
    if (!busy) {
      setOpen(false);
      onDismiss?.();
    }
  };
  return (
    <>
      <Button
        variant="secondary"
        icon="bell"
        disabled={!variantId}
        onClick={() => (userId ? setOpen(true) : onNavigate(routes.signIn))}
      >
        {translate("store.alerts.open")}
      </Button>
      {open && (
        <Modal title={translate("store.alerts.title", { label })} onClose={close} busy={busy}>
          <ValidatedForm
            onSubmit={async (event) => {
              event.preventDefault();
              if (busy || !ready) return;
              setBusy(true);
              setError("");
              try {
                await productAlertsApi.set(variantId, {
                  stockAlert: stock,
                  priceAlert: price,
                  targetPrice: price && target !== "" ? Number(target) : null,
                });
                toast.success(translate("store.alerts.saved"));
                await onSaved?.();
                setOpen(false);
              } catch (exception) {
                setError(exception.message);
              } finally {
                setBusy(false);
              }
            }}
          >
            <fieldset className="dialog-fieldset" disabled={busy || !ready}>
              <Checkbox label={translate("store.alerts.stock")} checked={stock} onChange={(event) => setStock(event.target.checked)} />
              <Checkbox label={translate("store.alerts.price")} checked={price} onChange={(event) => setPrice(event.target.checked)} />
              {price && (
                <FormField label={translate("store.alerts.target")} hint={translate("store.alerts.targetHint")}>
                  <TextInput
                    name="targetPrice"
                    type="number"
                    inputMode="decimal"
                    min="0"
                    max="99999999.99"
                    step="0.01"
                    value={target}
                    onChange={(event) => setTarget(event.target.value)}
                  />
                </FormField>
              )}
              <p className="muted">{translate("store.alerts.note")}</p>
            </fieldset>
            {error && <Alert type="error">{error}</Alert>}
            <div className="modal__actions">
              <Button variant="secondary" disabled={busy} onClick={close}>{translate("common.cancel")}</Button>
              <Button type="submit" loading={busy} disabled={!ready}>{translate("store.alerts.submit")}</Button>
            </div>
          </ValidatedForm>
        </Modal>
      )}
    </>
  );
}
