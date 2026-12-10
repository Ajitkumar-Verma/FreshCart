import { useEffect, useState } from "react";
import { productAlertsApi } from "../../apis/productAlertsApi";
import { Button } from "../ui/Button";
import { Modal } from "../ui/Modal";
import { FormField, TextInput } from "../ui/FormField";
import { routes } from "../../constants/routes";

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
            const saved = data.find(
              (item) => item.productVariantId === variantId,
            );
            setStock(saved?.stockAlert || false);
            setPrice(saved?.priceAlert || false);
            setTarget(
              saved?.targetPrice != null ? String(saved.targetPrice) : "",
            );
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
  return (
    <>
      <Button
        variant="secondary"
        disabled={!variantId}
        onClick={() => (userId ? setOpen(true) : onNavigate(routes.signIn))}
      >
        Stock and price alerts
      </Button>
      {open && (
        <Modal
          title={`Alerts · ${label}`}
          onClose={() => {
            if (!busy) {
              setOpen(false);
              onDismiss?.();
            }
          }}
        >
          <form
            className="form-card"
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
                await onSaved?.();
                setOpen(false);
              } catch (exception) {
                setError(exception.message);
              } finally {
                setBusy(false);
              }
            }}
          >
            <fieldset disabled={busy || !ready}>
              <label className="check-row">
                <input
                  type="checkbox"
                  checked={stock}
                  onChange={(event) => setStock(event.target.checked)}
                />
                Notify me when stock returns
              </label>
              <label className="check-row">
                <input
                  type="checkbox"
                  checked={price}
                  onChange={(event) => setPrice(event.target.checked)}
                />
                Notify me about price drops
              </label>
              {price && (
                <FormField
                  label="Optional target price"
                  hint="Leave blank for future price drops. A new target must be below the current price; alerts occur when the price crosses down to it."
                >
                  <TextInput
                    type="number"
                    min="0"
                    max="99999999.99"
                    step="0.01"
                    value={target}
                    onChange={(event) => setTarget(event.target.value)}
                  />
                </FormField>
              )}
              <p>
                Updates appear in your notification bell. Availability is
                checked periodically across active shop branches; delivery and
                stock are confirmed at checkout. At most one notification per
                pack per day is sent. Uncheck both options to turn alerts off.
              </p>
              <Button disabled={busy || !ready}>Save alert preferences</Button>
            </fieldset>
            {error && (
              <p role="alert" className="field__error">
                {error}
              </p>
            )}
          </form>
        </Modal>
      )}
    </>
  );
}
