import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextInput } from "../components/ui/FormField";

export function ShopTeamPanel({ shops }) {
  const [shopId, setShopId] = useState("");
  const [members, setMembers] = useState([]);
  const [editing, setEditing] = useState("");
  const [form, setForm] = useState({ userId: "", roleName: "Staff" });
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);
  const load = async () => setMembers((await allApi.memberships.list(shopId)).data || []);
  useEffect(() => { setShopId((current) => shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""); }, [shops]);
  useEffect(() => {
    let active = true;
    setMembers([]); setError(""); setEditing(""); setForm({ userId: "", roleName: "Staff" });
    if (shopId) allApi.memberships.list(shopId).then((result) => { if (active) setMembers(result.data || []); }).catch((exception) => { if (active) setError(exception.message); });
    return () => { active = false; };
  }, [shopId]);
  const act = async (operation, success) => {
    setBusy(true); setError(""); setMessage("");
    try { await operation(); await load(); setMessage(success); }
    catch (exception) { setError(exception.message); }
    finally { setBusy(false); }
  };
  return <div className="management-panel"><h2>Shop team</h2><p className="muted">Shop owners, managers, and platform administrators can manage team membership. Ask the team member for the account ID shown in their profile.</p>
    <FormField label="Shop"><Select disabled={busy} value={shopId} onChange={(event) => setShopId(event.target.value)} options={shops.map((shop) => ({ value: shop.id, label: shop.name }))} /></FormField>
    {shopId && <form className="form-grid" onSubmit={(event) => { event.preventDefault(); act(async () => { if (editing) await allApi.memberships.update(shopId, editing, form); else await allApi.memberships.create(shopId, form); setEditing(""); setForm({ userId: "", roleName: "Staff" }); }, editing ? "Team role updated." : "Team member added."); }}><FormField label="Member account ID"><TextInput required disabled={Boolean(editing) || busy} pattern="[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}" value={form.userId} onChange={(event) => setForm({ ...form, userId: event.target.value })} /></FormField><FormField label="Shop role"><Select required value={form.roleName} onChange={(event) => setForm({ ...form, roleName: event.target.value })} options={[{ value: "Staff", label: "Staff" }, { value: "Manager", label: "Manager" }]} /></FormField><div className="workflow-actions"><Button type="submit" disabled={busy}>{busy ? "Saving…" : editing ? "Save role" : "Add member"}</Button>{editing && <button type="button" className="text-button" onClick={() => { setEditing(""); setForm({ userId: "", roleName: "Staff" }); }}>Cancel</button>}</div></form>}
    {error && <p className="field__error" role="alert">{error}</p>}{message && <p role="status">{message}</p>}
    {members.map((member) => <article className="user-row" key={member.id}><div><strong>{member.roleName}</strong><small className="break-word">Account {member.userId}</small></div><div className="workflow-actions"><button className="text-button" disabled={busy} onClick={() => { setEditing(member.id); setForm({ userId: member.userId, roleName: member.roleName }); }}>Edit role</button><button className="text-button danger-text" disabled={busy} onClick={() => { if (window.confirm("Remove this member from the shop?")) act(() => allApi.memberships.remove(shopId, member.id), "Member removed."); }}>Remove</button></div></article>)}
    {shopId && !members.length && !error && <p className="muted">No team members added.</p>}
  </div>;
}
