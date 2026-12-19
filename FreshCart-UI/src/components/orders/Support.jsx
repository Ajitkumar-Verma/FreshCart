import { useEffect, useRef, useState } from "react";
import { allApi } from "../../api/allApi";
import { authStorage } from "../../api/freshcartApi";
import { qualityResolutions } from "../../config/quality";
import { QualityIssueForm } from "../../forms/QualityIssueForm";
import { useFormSubmit } from "../../hooks/useFormSubmit";
import { useListQuery } from "../../hooks/useListQuery";
import { translate } from "../../translations";
import { saveFile } from "../../utils/fileContent";
import { dateTime } from "../../utils/format";
import { toast } from "../../utils/toast";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { CardListControls, CardListFooter } from "../CardListControls";
import { EmptyState } from "../EmptyState";
import { FormField, Select, TextArea, TextInput } from "../FormField";
import { Modal } from "../Modal";
import { ModalFormActions } from "../ModalFormActions";
import { StatusFilter } from "../operations/StatusFilter";
import { Skeleton } from "../Skeleton";
import { StatusChip } from "../StatusChip";
import { ValidatedForm } from "../ValidatedForm";
import { QualityCaseReview } from "./QualityCaseReview";

export function OrderSupport({ orderId, shipments = [], allowCreate = true }) {
  return <SupportCases key={orderId} orderId={orderId} shipments={shipments} allowCreate={allowCreate} />;
}

export function ShopSupport({ shops }) {
  const [shopId, setShopId] = useState(shops[0]?.id || "");
  useEffect(() => {
    if (!shops.some((shop) => shop.id === shopId)) setShopId(shops[0]?.id || "");
  }, [shops, shopId]);
  return (
    <div className="management-panel">
      <h2>{translate("acct.support.shopTitle")}</h2>
      <p className="muted">{translate("acct.support.shopText")}</p>
      <FormField label={translate("product.shop")}>
        <Select value={shopId} onChange={(event) => setShopId(event.target.value)} options={shops.map((shop) => ({ value: shop.id, label: shop.name }))} />
      </FormField>
      {shopId && <SupportCases key={shopId} shopId={shopId} />}
    </div>
  );
}

function SupportCaseForm({ orderId, shipments, onSaved, onCancel }) {
  const [form, setForm] = useState({ subject: "", message: "", shopOrderId: "" });
  const action = useFormSubmit();
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        action.submit(async () => {
          const result = await allApi.support.create(orderId, { ...form, shopOrderId: form.shopOrderId || null });
          toast.success(translate("acct.support.created"));
          await onSaved(result.data.case.id);
        });
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("acct.support.who")}>
          <Select
            name="shopOrderId"
            value={form.shopOrderId}
            placeholder={translate("acct.support.platform")}
            onChange={(event) => setForm({ ...form, shopOrderId: event.target.value })}
            options={shipments.map((shipment) => ({ value: shipment.shopOrderId, label: shipment.shopName || translate("acct.support.shipment") }))}
          />
        </FormField>
        <FormField label={translate("acct.support.subject")}>
          <TextInput name="subject" required minLength={3} maxLength={200} value={form.subject} onChange={(event) => setForm({ ...form, subject: event.target.value })} />
        </FormField>
        <FormField label={translate("acct.support.how")}>
          <TextArea name="message" required minLength={5} maxLength={2000} value={form.message} onChange={(event) => setForm({ ...form, message: event.target.value })} />
        </FormField>
      </fieldset>
      <ModalFormActions busy={action.busy} busyLabel={translate("acct.support.creating")} label={translate("acct.support.create")} error={action.error} onCancel={onCancel} />
    </ValidatedForm>
  );
}

function SupportCases({ orderId, shopId, shipments = [], allowCreate = false }) {
  const [orderCases, setCases] = useState([]),
    [selected, setSelected] = useState(""),
    [dialog, setDialog] = useState(""),
    [orderError, setError] = useState(""),
    [orderLoading, setLoading] = useState(!shopId),
    [status, setStatus] = useState("");
  // A shop's cases grow, so the API searches, filters, sorts and pages them; one order's cases are a short list.
  const paged = useListQuery(shopId ? "/api/shops/" + shopId + "/support/page" : null, { filters: { status }, errorPage: false });
  const cases = shopId ? paged.items : orderCases;
  const loading = shopId ? paged.loading : orderLoading;
  const error = shopId ? paged.error?.message || "" : orderError;
  const narrowed = shopId && (Boolean(paged.query) || status !== "");
  const load = async () => {
    if (shopId) {
      paged.reload();
      return;
    }
    setLoading(true);
    setError("");
    try {
      const result = await allApi.support.order(orderId);
      setCases(result.data);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    if (!shopId) load();
  }, [orderId, shopId]);
  return (
    <section className="stack">
      <div className="row ord-modal-head">
        <Button variant="secondary" size="small" icon="refresh" disabled={loading} onClick={load}>{translate("acct.support.refresh")}</Button>
        {allowCreate && orderId && (
          <>
            <Button size="small" icon="plus" onClick={() => setDialog("case")}>{translate("acct.support.new")}</Button>
            <Button size="small" variant="secondary" icon="alert" onClick={() => setDialog("quality")}>{translate("acct.quality.open")}</Button>
          </>
        )}
      </div>
      {shopId && (paged.totalCount > 0 || narrowed) && (
        <CardListControls
          list={paged}
          title={translate("acct.support.shopTitle")}
          sorts={[
            { value: "createdOn", label: translate("mgmt.queue.created") },
            { value: "subject", label: translate("acct.support.subject") },
            { value: "order", label: translate("mgmt.queue.order") },
            { value: "status", label: translate("mgmt.shopOrders.status") },
          ]}
        >
          <StatusFilter
            value={status}
            onChange={setStatus}
            options={[
              { value: "0", label: translate("acct.support.open") },
              { value: "1", label: translate("acct.support.closed") },
            ]}
          />
        </CardListControls>
      )}
      {loading && !cases.length && <Skeleton height={72} />}
      {error && <Alert type="error">{error}</Alert>}
      {!loading && !cases.length && !error && (
        <EmptyState icon={narrowed ? "search" : "inbox"} hint={translate(narrowed ? "table.noMatches" : "acct.support.none")} />
      )}
      {cases.map((item) => (
        <button type="button" className="card ord-case" key={item.id} onClick={() => setSelected(item.id)}>
          <span className="ord-case__top">
            <strong>{item.subject}</strong>
            <StatusChip tone={item.status === 0 ? "info" : "neutral"}>{translate(item.status === 0 ? "acct.support.open" : "acct.support.closed")}</StatusChip>
          </span>
          <small className="muted">{item.orderNumber} · {item.shopName || translate("acct.support.platformShort")}</small>
          {item.issueType && (
            <small className="muted">
              {translate("acct.quality.type." + item.issueType)} · {item.affectedQuantity} {item.unitName} ·{" "}
              {qualityResolutions.includes(item.resolution) ? translate("acct.quality.resolution." + item.resolution) : translate("acct.quality.awaiting")}
            </small>
          )}
        </button>
      ))}
      {shopId && <CardListFooter list={paged} />}
      {selected && (
        <Modal title={cases.find((item) => item.id === selected)?.subject || translate("acct.support.conversation")} onClose={() => setSelected("")}>
          <SupportThread key={selected} id={selected} onChanged={load} />
        </Modal>
      )}
      {dialog === "case" && (
        <Modal title={translate("acct.support.new")} size="sm" onClose={() => setDialog("")}>
          <SupportCaseForm
            orderId={orderId}
            shipments={shipments}
            onCancel={() => setDialog("")}
            onSaved={async (id) => {
              setDialog("");
              await load();
              setSelected(id);
            }}
          />
        </Modal>
      )}
      {dialog === "quality" && (
        <Modal title={translate("acct.quality.title")} size="sm" onClose={() => setDialog("")}>
          <QualityIssueForm
            orderId={orderId}
            onCancel={() => setDialog("")}
            onSaved={async (id) => {
              setDialog("");
              await load();
              setSelected(id);
            }}
          />
        </Modal>
      )}
    </section>
  );
}

function SupportThread({ id, onChanged }) {
  const [detail, setDetail] = useState(null),
    [body, setBody] = useState(""),
    [file, setFile] = useState(null),
    [error, setError] = useState(""),
    [busy, setBusy] = useState(false);
  const fileInput = useRef(null);
  const action = useFormSubmit();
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
  const reply = () =>
    action.submit(async () => {
      let sent = false;
      try {
        if (file && (file.size > 5 * 1024 * 1024 || !["image/png", "image/jpeg", "application/pdf"].includes(file.type)))
          throw new Error(translate("acct.support.fileInvalid"));
        const result = await allApi.support.reply(id, { body });
        sent = true;
        setDetail(result.data);
        setBody("");
        if (file) {
          const own = result.data.messages.find((message) => message.authorUserId === authStorage.read()?.userId);
          if (!own) throw new Error(translate("acct.support.refreshFirst"));
          setDetail((await allApi.support.attach(id, own.id, file)).data);
        }
        setFile(null);
        if (fileInput.current) fileInput.current.value = "";
        await onChanged();
      } catch (exception) {
        throw new Error((sent ? translate("acct.support.attachFailed") + " " : "") + exception.message);
      }
    });
  const changeStatus = async () => {
    setBusy(true);
    setError("");
    try {
      setDetail((await allApi.support.status(id, detail.case.status === 0 ? 1 : 0)).data);
      await onChanged();
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  const messages = detail?.messages || [];
  const me = authStorage.read()?.userId;
  return (
    <section className="stack">
      {!detail && !error && <Skeleton height={120} />}
      <QualityCaseReview
        item={detail?.case}
        onSaved={async (data) => {
          setDetail(data);
          await onChanged();
        }}
      />
      {messages.map((message) => (
        <article key={message.id} className={"ord-message" + (message.authorUserId === me ? " is-mine" : "")}>
          <header>
            <strong>{message.authorName}</strong>
            <small className="muted">{message.authorRole} · {dateTime(message.createdOn)}</small>
          </header>
          <p className="preserve-lines">{message.body}</p>
          {detail.attachments
            .filter((attachment) => attachment.messageId === message.id)
            .map((attachment) => (
              <button
                type="button"
                className="text-button"
                key={attachment.id}
                onClick={async () => {
                  try {
                    saveFile((await allApi.support.download(id, attachment.id)).data);
                  } catch (exception) {
                    setError(exception.message);
                  }
                }}
              >
                {translate("acct.support.download", {
                  type: attachment.contentType === "application/pdf" ? "PDF" : translate("acct.support.image"),
                  size: Math.ceil(attachment.size / 1024),
                })}
              </button>
            ))}
        </article>
      ))}
      {detail && (!detail.case.canResolve || detail.case.status !== 0) && (
        <Button variant="secondary" disabled={busy} onClick={changeStatus}>
          {translate(detail.case.status === 0 ? "acct.support.closeCase" : "acct.support.reopen")}
        </Button>
      )}
      {detail?.case.status === 0 && (
        <ValidatedForm
          errors={action.fieldErrors}
          onSubmit={(event) => {
            event.preventDefault();
            reply();
          }}
        >
          <fieldset className="dialog-fieldset" disabled={action.busy}>
            <FormField label={translate("acct.support.reply")}>
              <TextArea name="body" required maxLength={2000} value={body} onChange={(event) => setBody(event.target.value)} />
            </FormField>
            <FormField label={translate("acct.support.attachment")} hint={translate("acct.support.attachmentHint")}>
              <input className="input" name="attachment" type="file" ref={fileInput} accept="image/png,image/jpeg,application/pdf" onChange={(event) => setFile(event.target.files?.[0] || null)} />
            </FormField>
          </fieldset>
          {action.error && <Alert type="error">{action.error}</Alert>}
          <Button type="submit" loading={action.busy}>{translate("acct.support.send")}</Button>
        </ValidatedForm>
      )}
      {error && <Alert type="error">{error}</Alert>}
    </section>
  );
}
