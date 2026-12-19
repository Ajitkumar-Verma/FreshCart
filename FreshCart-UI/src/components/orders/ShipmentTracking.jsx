import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { translate } from "../../translations";
import { dateTime } from "../../utils/format";
import { Button } from "../Button";
import { FormField, TextArea, TextInput } from "../FormField";
import { Icon } from "../Icon";
import { ValidatedForm } from "../ValidatedForm";

export function ShipmentTrackingView({ tracking }) {
  if (!tracking) return null;
  const safeUrl = /^https?:\/\//i.test(tracking.trackingUrl || "") ? tracking.trackingUrl : null;
  return (
    <section className="ord-tracking">
      <h4><Icon name="truck" size={18} /> {translate("acct.track.title")}</h4>
      {tracking.carrierName && <p>{translate("acct.track.carrier", { name: tracking.carrierName })}</p>}
      {tracking.trackingReference && <p>{translate("acct.track.reference", { value: tracking.trackingReference })}</p>}
      {safeUrl && (
        <a href={safeUrl} target="_blank" rel="noopener noreferrer">{translate("acct.track.open")}</a>
      )}
      {tracking.deliveryException && <p role="status">{translate("acct.track.update", { value: tracking.deliveryException })}</p>}
      {tracking.deliveryConfirmation && <p>{translate("acct.track.confirmation", { value: tracking.deliveryConfirmation })}</p>}
      {tracking.updatedOn && <small className="muted">{translate("acct.track.updated", { date: dateTime(tracking.updatedOn) })}</small>}
    </section>
  );
}

const blank = { carrierName: "", trackingReference: "", trackingUrl: "", deliveryException: "", deliveryConfirmation: "" };

/** Shop action: record manual tracking for a shipment (inline form on the shop desk). */
export function ShipmentTrackingEditor({ shopId, shipment, initial }) {
  const [form, setForm] = useState(blank);
  const [saved, setSaved] = useState(initial);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  useEffect(() => {
    setForm(Object.fromEntries(Object.keys(blank).map((key) => [key, initial?.[key] || ""])));
    setSaved(initial);
  }, [initial]);
  const cancelled = shipment.status === 6;
  const set = (key) => (event) => setForm({ ...form, [key]: event.target.value });
  return (
    <div>
      <ShipmentTrackingView tracking={saved} />
      <ValidatedForm
        className="form-card"
        onSubmit={async (event) => {
          event.preventDefault();
          if (busy) return;
          setBusy(true);
          setError("");
          setMessage("");
          try {
            const { data } = await allApi.shopOrders.saveTracking(shopId, shipment.id, form);
            setSaved(data);
            setMessage(translate("acct.track.saved"));
          } catch (exception) {
            setError(exception.message);
          } finally {
            setBusy(false);
          }
        }}
      >
        <h4>{translate("acct.track.manual")}</h4>
        <FormField label={translate("acct.track.carrierLabel")}>
          <TextInput name="carrierName" disabled={busy || cancelled} maxLength={120} value={form.carrierName} onChange={set("carrierName")} />
        </FormField>
        <FormField label={translate("acct.track.referenceLabel")}>
          <TextInput name="trackingReference" disabled={busy || cancelled} maxLength={160} value={form.trackingReference} onChange={set("trackingReference")} />
        </FormField>
        <FormField label={translate("acct.track.urlLabel")}>
          <TextInput name="trackingUrl" disabled={busy || cancelled} type="url" inputMode="url" maxLength={1500} value={form.trackingUrl} onChange={set("trackingUrl")} />
        </FormField>
        <FormField label={translate("acct.track.exceptionLabel")}>
          <TextArea name="deliveryException" disabled={busy || cancelled} maxLength={1000} value={form.deliveryException} onChange={set("deliveryException")} />
        </FormField>
        <FormField label={translate("acct.track.confirmationLabel")} hint={translate("acct.track.confirmationHint")}>
          <TextInput name="deliveryConfirmation" disabled={busy || shipment.status !== 5} maxLength={250} value={form.deliveryConfirmation} onChange={set("deliveryConfirmation")} />
        </FormField>
        {error && <p className="field__error" role="alert">{error}</p>}
        {message && <p role="status">{message}</p>}
        <Button disabled={cancelled} loading={busy} type="submit">{translate("acct.track.save")}</Button>
      </ValidatedForm>
    </div>
  );
}
