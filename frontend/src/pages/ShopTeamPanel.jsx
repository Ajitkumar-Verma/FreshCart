import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextInput } from "../components/ui/FormField";
import { lookupPolicy } from "../constants/lookup";
import { useLookupSearch } from "../hooks/useLookupSearch";

export function ShopTeamPanel({ shops }) {
  const [shopId, setShopId] = useState("");
  const [members, setMembers] = useState([]);
  const [editing, setEditing] = useState("");
  const [query, setQuery] = useState("");
  const [selected, setSelected] = useState(null);
  const [roleName, setRoleName] = useState("Staff");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);
  const [loadingMembers, setLoadingMembers] = useState(false);
  const candidates = useLookupSearch((value) => allApi.memberships.candidates(shopId, value), query, { scopeKey: shopId, enabled: Boolean(shopId) && !editing && !selected });
  const reset = () => { setEditing(""); setSelected(null); setQuery(""); setRoleName("Staff"); };
  const load = async () => setMembers((await allApi.memberships.list(shopId)).data || []);
  useEffect(() => { setShopId((current) => shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""); }, [shops]);
  useEffect(() => {
    let active = true;
    setMembers([]); setError(""); setMessage(""); reset(); setLoadingMembers(Boolean(shopId));
    if (shopId) allApi.memberships.list(shopId).then((result) => { if (active) setMembers(result.data || []); })
      .catch((exception) => { if (active) setError(exception.message); }).finally(() => { if (active) setLoadingMembers(false); });
    return () => { active = false; };
  }, [shopId]);
  const act = async (operation, success) => {
    setBusy(true); setError(""); setMessage("");
    try { await operation(); await load(); setMessage(success); }
    catch (exception) { setError(exception.message); }
    finally { setBusy(false); }
  };
  return <div className="management-panel"><h2>Shop team</h2><p className="muted">Find an existing account by name or email, select the person, then assign their shop role.</p>
    <FormField label="Shop"><Select disabled={busy} value={shopId} onChange={(event) => setShopId(event.target.value)} options={shops.map((shop) => ({ value: shop.id, label: shop.name }))} /></FormField>
    {shopId && <form className="form-card" onSubmit={(event) => {
      event.preventDefault();
      if (!selected || busy) return;
      act(async () => {
        const body = { userId: selected.userId, roleName };
        if (editing) await allApi.memberships.update(shopId, editing, body);
        else await allApi.memberships.create(shopId, body);
        reset();
      }, editing ? "Team role updated." : "Team member added.");
    }}>
      {selected ? <div className="lookup-selection"><strong>{selected.displayName || selected.email || "Team member"}</strong><small>{selected.email}</small>{!editing && <button type="button" className="text-button" disabled={busy} onClick={() => { setSelected(null); setQuery(""); }}>Choose another account</button>}</div> : <>
        <FormField label="Find team member" hint="Enter at least 2 characters of their name or email. Existing members and the shop owner are excluded."><TextInput type="search" autoComplete="off" placeholder="For example: Aryan or aryan@example.com" maxLength={lookupPolicy.maximumQueryLength} disabled={busy} value={query} onChange={(event) => setQuery(event.target.value)} /></FormField>
        {candidates.loading && <p role="status">Searching accounts…</p>}
        {candidates.error && <p className="field__error" role="alert">{candidates.error} <button type="button" className="text-button" onClick={candidates.refresh}>Try again</button></p>}
        {!candidates.loading && candidates.canSearch && !candidates.error && !candidates.items.length && <p role="status">No matching accounts available to add. Check the spelling or ask the person to create an account.</p>}
        <div className="lookup-results" aria-label="Matching accounts">{candidates.items.map((candidate) => <button type="button" className="lookup-result" disabled={busy} key={candidate.userId} onClick={() => setSelected(candidate)}><strong>{candidate.displayName || candidate.email}</strong><small>{candidate.email}</small><span>Select account</span></button>)}</div>
        {candidates.items.length === lookupPolicy.resultLimit && <p className="muted">Showing the first {lookupPolicy.resultLimit} matches. Enter more of the name or email to narrow your search.</p>}
      </>}
      <FormField label="Shop role"><Select required disabled={busy} value={roleName} onChange={(event) => setRoleName(event.target.value)} options={[{ value: "Staff", label: "Staff" }, { value: "Manager", label: "Manager" }]} /></FormField>
      <div className="workflow-actions"><Button type="submit" disabled={busy || !selected}>{busy ? "Saving…" : editing ? "Save role" : "Add member"}</Button>{editing && <button type="button" className="text-button" disabled={busy} onClick={reset}>Cancel</button>}</div>
    </form>}
    {error && <p className="field__error" role="alert">{error}</p>}{message && <p role="status">{message}</p>}
    {loadingMembers && <p role="status">Loading team…</p>}
    {members.map((member) => <article className="user-row" key={member.id}><div><strong>{member.userDisplayName || member.userEmail || "Team member"}</strong><small>{member.userEmail}</small><small>{member.roleName}</small></div><div className="workflow-actions"><button className="text-button" disabled={busy} onClick={() => { setEditing(member.id); setSelected({ userId: member.userId, displayName: member.userDisplayName, email: member.userEmail }); setRoleName(member.roleName); }}>Edit role</button><button className="text-button danger-text" disabled={busy} onClick={() => { if (window.confirm(`Remove ${member.userDisplayName || member.userEmail || "this member"} from the shop?`)) act(async () => { await allApi.memberships.remove(shopId, member.id); if (editing === member.id) reset(); candidates.refresh(); }, "Member removed."); }}>Remove</button></div></article>)}
    {shopId && !loadingMembers && !members.length && !error && <p className="muted">No team members added.</p>}
  </div>;
}
