import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, TextInput, TextArea } from "../components/ui/FormField";
import { dateTime } from "../utils/format";

export function ShipmentTrackingView({ tracking }) {
  if (!tracking) return null;
  const safeUrl = /^https?:\/\//i.test(tracking.trackingUrl || "")
    ? tracking.trackingUrl
    : null;
  return (
    <section className="management-panel">
      <h4>Shipment tracking</h4>
      {tracking.carrierName && <p>Carrier: {tracking.carrierName}</p>}
      {tracking.trackingReference && (
        <p>Reference: {tracking.trackingReference}</p>
      )}
      {safeUrl && (
        <a href={safeUrl} target="_blank" rel="noopener noreferrer">
          Open carrier tracking
        </a>
      )}
      {tracking.deliveryException && (
        <p role="status">Delivery update: {tracking.deliveryException}</p>
      )}
      {tracking.deliveryConfirmation && (
        <p>Delivery confirmation: {tracking.deliveryConfirmation}</p>
      )}
      {tracking.updatedOn && (
        <small>
          Updated {dateTime(tracking.updatedOn)} · Recorded by the shop
        </small>
      )}
    </section>
  );
}

const blank = {
  carrierName: "",
  trackingReference: "",
  trackingUrl: "",
  deliveryException: "",
  deliveryConfirmation: "",
};

export function ShipmentTrackingEditor({ shopId, shipment, initial }) {
  const [form, setForm] = useState(blank);
  const [saved, setSaved] = useState(initial);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  useEffect(() => {
    setForm(
      Object.fromEntries(
        Object.keys(blank).map((key) => [key, initial?.[key] || ""]),
      ),
    );
    setSaved(initial);
  }, [initial]);
  return (
    <div>
      <ShipmentTrackingView tracking={saved} />
      <form
        className="form-card"
        onSubmit={async (event) => {
          event.preventDefault();
          if (busy) return;
          setBusy(true);
          setError("");
          setMessage("");
          try {
            const { data } = await allApi.shopOrders.saveTracking(
              shopId,
              shipment.id,
              form,
            );
            setSaved(data);
            setMessage("Tracking saved. The customer has been notified.");
          } catch (exception) {
            setError(exception.message);
          } finally {
            setBusy(false);
          }
        }}
      >
        <h4>Update manual tracking</h4>
        <FormField label="Carrier / delivery service">
          <TextInput
            disabled={busy || shipment.status === 6}
            maxLength={120}
            value={form.carrierName}
            onChange={(event) =>
              setForm({ ...form, carrierName: event.target.value })
            }
          />
        </FormField>
        <FormField label="Tracking reference">
          <TextInput
            disabled={busy || shipment.status === 6}
            maxLength={160}
            value={form.trackingReference}
            onChange={(event) =>
              setForm({ ...form, trackingReference: event.target.value })
            }
          />
        </FormField>
        <FormField label="Tracking URL">
          <TextInput
            disabled={busy || shipment.status === 6}
            type="url"
            maxLength={1500}
            value={form.trackingUrl}
            onChange={(event) =>
              setForm({ ...form, trackingUrl: event.target.value })
            }
          />
        </FormField>
        <FormField label="Delivery exception / customer update">
          <TextArea
            disabled={busy || shipment.status === 6}
            maxLength={1000}
            value={form.deliveryException}
            onChange={(event) =>
              setForm({ ...form, deliveryException: event.target.value })
            }
          />
        </FormField>
        <FormField
          label="Delivery confirmation"
          hint="Available after the shipment is marked Delivered."
        >
          <TextInput
            disabled={busy || shipment.status !== 5}
            maxLength={250}
            value={form.deliveryConfirmation}
            onChange={(event) =>
              setForm({ ...form, deliveryConfirmation: event.target.value })
            }
          />
        </FormField>
        <Button disabled={busy || shipment.status === 6} type="submit">
          {busy ? "Saving…" : "Save tracking"}
        </Button>
        {error && (
          <p className="field__error" role="alert">
            {error}
          </p>
        )}
        {message && <p role="status">{message}</p>}
      </form>
    </div>
  );
}
