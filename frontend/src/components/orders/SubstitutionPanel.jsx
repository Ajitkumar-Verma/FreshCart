import { useEffect, useState } from "react";
import { httpClient } from "../../apis/httpClient";
import { allApi } from "../../apis/allApi";
import { money } from "../../utils/format";
import { Button } from "../ui/Button";

export function SubstitutionPanel({ shipmentId, items = [], shopId, currency = "INR" }) {
  const [proposals, setProposals] = useState([]), [products, setProducts] = useState([]);
  const [variants, setVariants] = useState([]), [itemId, setItemId] = useState("");
  const [productId, setProductId] = useState(""), [variantId, setVariantId] = useState("");
  const [reason, setReason] = useState(""), [busy, setBusy] = useState(false), [error, setError] = useState("");
  const url = `/api/shipments/${shipmentId}/substitutions`;
  const load = async () => setProposals((await httpClient.get(url, { suppressErrorToast: true })).data || []);
  useEffect(() => { load().catch(exception => setError(exception.message)); }, [shipmentId]);
  useEffect(() => { if (shopId) allApi.products.list(new URLSearchParams({ shopId }).toString()).then(result => setProducts(result.data || [])).catch(() => {}); }, [shopId]);
  useEffect(() => { setVariantId(""); setVariants([]); if (productId) allApi.variants.list(productId).then(result => setVariants(result.data || [])).catch(() => {}); }, [productId]);
  const act = async operation => { setBusy(true); setError(""); try { await operation(); await load(); } catch (exception) { setError(exception.message); } finally { setBusy(false); } };
  return <section className="substitution-panel"><h3>Product alternatives</h3><p className="muted">Alternatives currently use the same unit price, pack and GST classification. The original purchase record is retained; approved replacements are recorded below.</p>{error && <p className="field__error" role="alert">{error}</p>}
    {proposals.map(proposal => <article className="card" key={proposal.id}><strong>{proposal.originalProductName} → {proposal.productName}</strong><p>{proposal.quantity} {proposal.unitName} · {money(proposal.unitPrice, currency)} each</p><p>{proposal.reason}</p><p role="status">{["Waiting for customer", "Approved — replacement stock allocated", "Declined"][proposal.status]}</p>{!shopId && proposal.status === 0 && <div className="workflow-actions no-print"><Button disabled={busy} onClick={() => act(() => httpClient.put(`${url}/${proposal.id}/decision`, { approve: true }, { suppressErrorToast: true }))}>Approve alternative</Button><Button variant="secondary" disabled={busy} onClick={() => act(() => httpClient.put(`${url}/${proposal.id}/decision`, { approve: false }, { suppressErrorToast: true }))}>Decline</Button></div>}</article>)}
    {shopId && items.some(item => item.substitutionPreference > 0) && <details><summary>Propose an alternative</summary><form className="form-card" onSubmit={event => { event.preventDefault(); act(() => httpClient.post(url, { orderItemId: itemId, productVariantId: variantId, reason }, { suppressErrorToast: true })); }}><label>Original item<select required className="input" value={itemId} onChange={event => setItemId(event.target.value)}><option value="">Select item</option>{items.filter(item => item.substitutionPreference > 0).map(item => <option value={item.id} key={item.id}>{item.productName}</option>)}</select></label><label>Alternative product<select required className="input" value={productId} onChange={event => setProductId(event.target.value)}><option value="">Select product</option>{products.map(product => <option key={product.id} value={product.id}>{product.name}</option>)}</select></label><label>Pack<select required className="input" value={variantId} onChange={event => setVariantId(event.target.value)}><option value="">Select pack</option>{variants.map(variant => <option key={variant.id} value={variant.id}>{variant.unitName} · {money(variant.unitPrice, variant.currencyCode)}</option>)}</select></label><label>Reason<textarea required maxLength={500} className="input" value={reason} onChange={event => setReason(event.target.value)} /></label><Button disabled={busy || !variantId || !itemId}>Send proposal</Button></form></details>}
    {!proposals.length && <p className="muted">No alternatives proposed.</p>}
  </section>;
}
