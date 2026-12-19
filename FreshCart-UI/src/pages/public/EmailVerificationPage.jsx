import { useEffect, useState } from "react";
import { accountApi } from "../../api/accountApi";
import { Alert } from "../../components/Alert";
import { AuthShell } from "../../components/auth/AuthShell";
import { Button } from "../../components/Button";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";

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
    <AuthShell
      eyebrow={translate("store.verify.eyebrow")}
      title={translate("store.verify.title")}
      subtitle={done ? undefined : translate("store.verify.confirm", { email: ticket.email || translate("store.verify.fromEmail") })}
      footer={
        <button type="button" className="text-button" onClick={() => onNavigate(routes.profile)}>
          {translate("store.verify.account")}
        </button>
      }
    >
      {done ? (
        <Alert type="success">{translate("store.verify.done")}</Alert>
      ) : (
        <>
          {!ticket.token && <Alert type="warning">{translate("store.verify.missing")}</Alert>}
          {error && <Alert type="error">{error}</Alert>}
          <Button
            size="large"
            fullWidth
            loading={busy}
            disabled={!ticket.token || !ticket.email}
            onClick={verify}
          >
            {translate(busy ? "store.verify.verifying" : "store.verify.submit")}
          </Button>
        </>
      )}
    </AuthShell>
  );
}
