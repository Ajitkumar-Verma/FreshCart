import { useEffect, useState } from "react";
import { accountApi } from "../apis/accountApi";
import { Button } from "../components/ui/Button";
import { routes } from "../constants/routes";

export function EmailVerificationPage({ onNavigate }) {
  const [ticket] = useState(() => {
    const query = new URLSearchParams(window.location.search);
    return {
      email: query.get("verifyEmail") || "",
      token: query.get("verificationToken") || "",
    };
  });
  const [busy, setBusy] = useState(false),
    [done, setDone] = useState(false),
    [error, setError] = useState("");
  useEffect(() => {
    const url = new URL(window.location.href);
    url.searchParams.delete("verifyEmail");
    url.searchParams.delete("verificationToken");
    url.hash = routes.verifyEmail;
    window.history.replaceState({}, "", url);
  }, []);
  const verify = async () => {
    setBusy(true);
    setError("");
    try {
      await accountApi.verifyEmail(ticket);
      setDone(true);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="section narrow">
      <div className="form-card">
        <h1>Verify your email</h1>
        {done ? (
          <p role="status">
            Your email is verified. You can return to your account.
          </p>
        ) : (
          <>
            <p>
              Confirm the address{" "}
              {ticket.email || "from your verification email"}.
            </p>
            <Button
              disabled={busy || !ticket.token || !ticket.email}
              onClick={verify}
            >
              {busy ? "Verifying…" : "Verify email"}
            </Button>
            {!ticket.token && (
              <p>
                Open a fresh verification link from your email, or request one
                from your profile.
              </p>
            )}
          </>
        )}
        {error && (
          <p role="alert" className="field__error">
            {error}
          </p>
        )}
        <button
          className="text-button"
          onClick={() => onNavigate(routes.profile)}
        >
          Go to account
        </button>
      </div>
    </section>
  );
}
