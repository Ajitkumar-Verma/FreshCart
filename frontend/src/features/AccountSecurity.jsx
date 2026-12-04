import { useEffect, useState } from "react";
import { accountApi } from "../apis/accountApi";
import { dateTime } from "../utils/format";
import { Button } from "../components/ui/Button";

export function AccountSecurity({ email }) {
  const [verification, setVerification] = useState(null);
  const [sessions, setSessions] = useState([]);
  const [busy, setBusy] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const load = async () => {
    setLoading(true); setError("");
    try { const [state, list] = await Promise.all([accountApi.verification(), accountApi.sessions()]); setVerification(state.data); setSessions(list.data); }
    catch (exception) { setError(exception.message); }
    finally { setLoading(false); }
  };
  useEffect(() => { load(); }, [email]);
  const act = async (action, text) => {
    setBusy(true); setError(""); setMessage("");
    try { await action(); await load(); setMessage(text); } catch (exception) { setError(exception.message); }
    finally { setBusy(false); }
  };
  return <section className="form-card security-card"><h2>Email and sessions</h2>
    {loading && <p role="status">Loading account security…</p>}
    {verification && <><p>{verification.email}: <strong>{verification.verified ? "Verified" : "Not verified"}</strong></p>
      {!verification.verified && <><p className="muted">Verify your email so you can confirm ownership of this address. The link expires after one hour.</p>
        <Button disabled={busy || !verification.canSend} onClick={() => act(accountApi.sendVerification, "Verification email sent. Check your inbox.")}>Send verification email</Button>
        {!verification.canSend && <p className="muted">An administrator must configure email verification before a link can be sent.</p>}</>}</>}
    <h3>Active sign-ins</h3><p className="muted">Each entry represents a separate sign-in. Ending a session blocks its access and refresh credentials immediately.</p>
    {sessions.map((session, index) => <div className="selection-summary" key={session.id}><p><strong>{session.isCurrent ? "This session" : "Other session " + (index + 1)}</strong><br />Signed in {dateTime(session.createdOn)}<br />Last renewed {dateTime(session.lastRenewedOn)}</p>
      {!session.isCurrent && <Button disabled={busy} onClick={() => act(() => accountApi.revokeSession(session.id), "Session ended.")}>End session</Button>}</div>)}
    {sessions.some((s) => !s.isCurrent) && <Button disabled={busy} onClick={() => act(accountApi.revokeOtherSessions, "All other sessions ended.")}>Sign out other sessions</Button>}
    {message && <p role="status">{message}</p>}{error && <p className="field__error" role="alert">{error}</p>}<button className="text-button" disabled={busy || loading} onClick={load}>Refresh security information</button>
  </section>;
}
