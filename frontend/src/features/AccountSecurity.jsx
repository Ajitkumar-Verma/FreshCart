import { useEffect, useState } from "react";
import { accountApi } from "../apis/accountApi";
import { dateTime } from "../utils/format";
import { Button } from "../components/ui/Button";
import { toast } from "./toast";

export function AccountSecurity({ section = "email" }) {
  const [verification, setVerification] = useState(null),
    [sessions, setSessions] = useState([]);
  const [busy, setBusy] = useState(false),
    [loading, setLoading] = useState(true),
    [error, setError] = useState("");
  const load = async () => {
    setLoading(true);
    setError("");
    try {
      if (section === "email")
        setVerification((await accountApi.verification()).data);
      else setSessions((await accountApi.sessions()).data);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    load();
  }, [section]);
  const act = async (action, message) => {
    setBusy(true);
    try {
      await action();
      await load();
      toast.success(message);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="form-card">
      {loading && <p role="status">Loading account security…</p>}
      {section === "email" && verification && (
        <>
          <p>
            {verification.email}:{" "}
            <strong>
              {verification.verified ? "Verified" : "Not verified"}
            </strong>
          </p>
          {!verification.verified && (
            <>
              <p className="muted">
                Verify your email to confirm ownership. The verification link
                expires after one hour.
              </p>
              <Button
                disabled={busy || !verification.canSend}
                onClick={() =>
                  act(
                    accountApi.sendVerification,
                    "Verification email sent. Check your inbox.",
                  )
                }
              >
                Send verification email
              </Button>
              {!verification.canSend && (
                <p className="muted">
                  Email verification is not available yet. Please contact
                  support.
                </p>
              )}
            </>
          )}
        </>
      )}
      {section === "sessions" && (
        <>
          <p className="muted">
            Review your signed-in sessions. Ending another session blocks its
            access immediately.
          </p>
          {sessions.map((session, index) => (
            <div className="selection-summary" key={session.id}>
              <p>
                <strong>
                  {session.isCurrent
                    ? "This session"
                    : "Other session " + (index + 1)}
                </strong>
                <br />
                Signed in {dateTime(session.createdOn)}
                <br />
                Last renewed {dateTime(session.lastRenewedOn)}
              </p>
              {!session.isCurrent && (
                <Button
                  variant="secondary"
                  disabled={busy}
                  onClick={() =>
                    act(
                      () => accountApi.revokeSession(session.id),
                      "Session ended.",
                    )
                  }
                >
                  End session
                </Button>
              )}
            </div>
          ))}
          {!loading && !sessions.length && !error && (
            <p>No active sign-ins to display.</p>
          )}
          {sessions.some((session) => !session.isCurrent) && (
            <Button
              disabled={busy}
              onClick={() =>
                act(accountApi.revokeOtherSessions, "All other sessions ended.")
              }
            >
              Sign out other sessions
            </Button>
          )}
        </>
      )}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      <div className="account-form-actions">
        <Button variant="secondary" disabled={busy || loading} onClick={load}>
          Refresh information
        </Button>
      </div>
    </section>
  );
}
