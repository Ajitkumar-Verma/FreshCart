import { useEffect, useRef, useState } from "react";
import { allApi } from "../apis/allApi";
import { authStorage } from "../apis/freshcartApi";
import { Button } from "../components/ui/Button";
import {
  FormField,
  Select,
  TextInput,
  TextArea,
} from "../components/ui/FormField";
import { dateTime, downloadBlob } from "../utils/format";
import { QualityIssueForm } from "../components/orders/QualityIssueForm";
import { QualityCaseReview } from "../components/orders/QualityCaseReview";
import { qualityIssueTypes, qualityResolutions } from "../constants/quality";

export function OrderSupport({ orderId, shipments = [], allowCreate = true }) {
  return (
    <SupportCases
      key={orderId}
      orderId={orderId}
      shipments={shipments}
      allowCreate={allowCreate}
    />
  );
}
export function ShopSupport({ shops }) {
  const [shopId, setShopId] = useState(shops[0]?.id || "");
  useEffect(() => {
    if (!shops.some((shop) => shop.id === shopId))
      setShopId(shops[0]?.id || "");
  }, [shops, shopId]);
  return (
    <div className="management-panel">
      <h2>Customer support</h2>
      <p className="muted">
        Cases assigned to this shop’s shipments. Whole-order cases go to
        platform support.
      </p>
      <FormField label="Shop">
        <Select
          value={shopId}
          onChange={(e) => setShopId(e.target.value)}
          options={shops.map((s) => ({ value: s.id, label: s.name }))}
        />
      </FormField>
      {shopId && <SupportCases key={shopId} shopId={shopId} />}
    </div>
  );
}
function SupportCases({
  orderId,
  shopId,
  shipments = [],
  allowCreate = false,
}) {
  const [cases, setCases] = useState([]),
    [selected, setSelected] = useState("");
  const [form, setForm] = useState({
    subject: "",
    message: "",
    shopOrderId: "",
  });
  const [error, setError] = useState(""),
    [busy, setBusy] = useState(false),
    [loading, setLoading] = useState(true);
  const load = async () => {
    setLoading(true);
    setError("");
    try {
      const result = await (shopId
        ? allApi.support.shop(shopId)
        : allApi.support.order(orderId));
      setCases(result.data);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    load();
  }, [orderId, shopId]);
  const create = async (event) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    try {
      const result = await allApi.support.create(orderId, {
        ...form,
        shopOrderId: form.shopOrderId || null,
      });
      setForm({ subject: "", message: "", shopOrderId: "" });
      await load();
      setSelected(result.data.case.id);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="form-card">
      <h3>Order support</h3>
      <button className="text-button" disabled={loading || busy} onClick={load}>
        Refresh cases
      </button>
      {loading && <p role="status">Loading support cases…</p>}
      {!loading && !cases.length && !error && (
        <p className="muted">No support cases yet.</p>
      )}
      {allowCreate && orderId && (
        <QualityIssueForm
          orderId={orderId}
          onSaved={async (id) => {
            await load();
            setSelected(id);
          }}
        />
      )}
      {cases.map((item) => (
        <button
          className="lookup-result"
          key={item.id}
          onClick={() => setSelected(item.id)}
        >
          <strong>{item.subject}</strong>
          <small>
            {item.orderNumber} · {item.shopName || "Platform support"} ·{" "}
            {item.status === 0 ? "Open" : "Closed"}
          </small>
          {item.issueType && (
            <small>
              {qualityIssueTypes[item.issueType]} · {item.affectedQuantity}{" "}
              {item.unitName} ·{" "}
              {qualityResolutions[item.resolution] || "Awaiting review"}
            </small>
          )}
        </button>
      ))}
      {selected && (
        <SupportThread key={selected} id={selected} onChanged={load} />
      )}
      {allowCreate && (
        <form onSubmit={create}>
          <h4>Ask for help</h4>
          <FormField label="Who should help?">
            <Select
              value={form.shopOrderId}
              onChange={(e) =>
                setForm({ ...form, shopOrderId: e.target.value })
              }
              options={[
                { value: "", label: "Platform support · whole order" },
                ...shipments.map((s) => ({
                  value: s.shopOrderId,
                  label: s.shopName || "Shop shipment",
                })),
              ]}
            />
          </FormField>
          <FormField label="Subject">
            <TextInput
              required
              minLength={3}
              maxLength={200}
              value={form.subject}
              onChange={(e) => setForm({ ...form, subject: e.target.value })}
            />
          </FormField>
          <FormField label="How can we help?">
            <TextArea
              required
              minLength={5}
              maxLength={2000}
              value={form.message}
              onChange={(e) => setForm({ ...form, message: e.target.value })}
            />
          </FormField>
          <Button disabled={busy} type="submit">
            {busy ? "Creating…" : "Create support case"}
          </Button>
        </form>
      )}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
    </section>
  );
}
function SupportThread({ id, onChanged }) {
  const [detail, setDetail] = useState(null),
    [body, setBody] = useState(""),
    [file, setFile] = useState(null);
  const [error, setError] = useState(""),
    [busy, setBusy] = useState(false);
  const fileInput = useRef(null);
  const load = async () => {
    setError("");
    try {
      setDetail((await allApi.support.get(id)).data);
    } catch (exception) {
      setError(exception.message);
    }
  };
  useEffect(() => {
    load();
  }, [id]);
  const reply = async (event) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    let sent = false;
    try {
      if (
        file &&
        (file.size > 5 * 1024 * 1024 ||
          !["image/png", "image/jpeg", "application/pdf"].includes(file.type))
      )
        throw new Error("Choose a PNG, JPEG or PDF up to 5 MB.");
      const result = await allApi.support.reply(id, { body });
      sent = true;
      setDetail(result.data);
      setBody("");
      if (file) {
        const own = result.data.messages.find(
          (message) => message.authorUserId === authStorage.read()?.userId,
        );
        if (!own)
          throw new Error("Refresh the case before attaching the file.");
        setDetail((await allApi.support.attach(id, own.id, file)).data);
      }
      setFile(null);
      if (fileInput.current) fileInput.current.value = "";
      await onChanged();
    } catch (exception) {
      setError(
        (sent
          ? "Your reply was saved. The attachment could not be added: "
          : "") + exception.message,
      );
    } finally {
      setBusy(false);
    }
  };
  const changeStatus = async () => {
    setBusy(true);
    setError("");
    try {
      setDetail(
        (await allApi.support.status(id, detail.case.status === 0 ? 1 : 0))
          .data,
      );
      await onChanged();
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  const messages = detail?.messages || [];
  return (
    <section className="selection-summary">
      <h4>{detail?.case.subject || "Support conversation"}</h4>
      <button className="text-button" disabled={busy} onClick={load}>
        Refresh conversation
      </button>
      <QualityCaseReview
        item={detail?.case}
        onSaved={async (data) => {
          setDetail(data);
          await onChanged();
        }}
      />
      {messages.map((message) => (
        <article key={message.id} className="form-card">
          <strong>
            {message.authorName} · {message.authorRole}
          </strong>
          <small>{dateTime(message.createdOn)}</small>
          <p style={{ whiteSpace: "pre-wrap", overflowWrap: "anywhere" }}>
            {message.body}
          </p>
          {detail.attachments
            .filter((a) => a.messageId === message.id)
            .map((a) => (
              <button
                className="text-button"
                key={a.id}
                onClick={async () => {
                  try {
                    downloadBlob(
                      await allApi.support.download(id, a.id),
                      a.fileName,
                    );
                  } catch (exception) {
                    setError(exception.message);
                  }
                }}
              >
                Download {a.contentType === "application/pdf" ? "PDF" : "image"}{" "}
                ({Math.ceil(a.size / 1024)} KB)
              </button>
            ))}
        </article>
      ))}
      {detail && (
        <>
          {(!detail.case.canResolve || detail.case.status !== 0) && (
            <Button variant="secondary" disabled={busy} onClick={changeStatus}>
              {detail.case.status === 0 ? "Close case" : "Reopen case"}
            </Button>
          )}
          {detail.case.status === 0 && (
            <form onSubmit={reply}>
              <FormField label="Reply">
                <TextArea
                  required
                  maxLength={2000}
                  value={body}
                  onChange={(e) => setBody(e.target.value)}
                />
              </FormField>
              <FormField
                label="Optional attachment"
                hint="PNG, JPEG or PDF, up to 5 MB. Files are private to this case."
              >
                <input
                  type="file"
                  ref={fileInput}
                  accept="image/png,image/jpeg,application/pdf"
                  onChange={(e) => setFile(e.target.files?.[0] || null)}
                />
              </FormField>
              <Button disabled={busy} type="submit">
                {busy ? "Sending…" : "Send reply"}
              </Button>
            </form>
          )}
        </>
      )}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
    </section>
  );
}
