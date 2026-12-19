import { useState } from "react";
import { accountApi } from "../../api/accountApi";
import { useAction } from "../../hooks/useAction";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";
import { dateTime } from "../../utils/format";
import { toast } from "../../utils/toast";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { ConfirmDialog } from "../ConfirmDialog";
import { EmptyState } from "../EmptyState";
import { Icon } from "../Icon";
import { Skeleton } from "../Skeleton";
import { StatusChip } from "../StatusChip";

/** Security tab of the profile: password, email verification and signed-in sessions. */
export function AccountSecurity({ verification, onVerificationChanged, onChangePassword }) {
  const sessions = useResource("/api/account/sessions", { errorPage: false });
  const action = useAction();
  const [ending, setEnding] = useState(null);
  const list = sessions.data || [];
  const others = list.filter((session) => !session.isCurrent);
  return (
    <div className="acct-security">
      <section className="card acct-panel">
        <header className="acct-panel__head">
          <span className="acct-panel__icon"><Icon name="lock" size={22} /></span>
          <div>
            <h2>{translate("acct.security.passwordTitle")}</h2>
            <p className="muted">{translate("acct.security.passwordText")}</p>
          </div>
        </header>
        <Button variant="secondary" onClick={onChangePassword}>{translate("acct.password.submit")}</Button>
      </section>

      <section className="card acct-panel">
        <header className="acct-panel__head">
          <span className="acct-panel__icon"><Icon name="shield" size={22} /></span>
          <div>
            <h2>{translate("acct.security.emailTitle")}</h2>
            {verification && <p className="muted">{verification.email}</p>}
          </div>
          {verification && (
            <StatusChip tone={verification.verified ? "success" : "warning"}>
              {translate(verification.verified ? "acct.security.verified" : "acct.security.notVerified")}
            </StatusChip>
          )}
        </header>
        {!verification && <Skeleton height={40} />}
        {verification && !verification.verified && (
          <>
            <p className="muted">{translate("acct.security.emailText")}</p>
            {!verification.canSend && <Alert type="warning">{translate("acct.security.emailUnavailable")}</Alert>}
            <Button
              disabled={!verification.canSend}
              loading={action.busy}
              onClick={async () => {
                if (await action.run(() => accountApi.sendVerification(), translate("acct.security.emailSent")))
                  onVerificationChanged();
              }}
            >
              {translate("acct.security.sendEmail")}
            </Button>
          </>
        )}
      </section>

      <section className="card acct-panel acct-panel--wide">
        <header className="acct-panel__head">
          <span className="acct-panel__icon"><Icon name="user" size={22} /></span>
          <div>
            <h2>{translate("acct.security.sessionsTitle")}</h2>
            <p className="muted">{translate("acct.security.sessionsText")}</p>
          </div>
          {others.length > 0 && (
            <Button variant="secondary" size="small" onClick={() => setEnding("others")}>
              {translate("acct.security.endOthers")}
            </Button>
          )}
        </header>
        {sessions.loading && !sessions.data && <Skeleton height={64} />}
        {sessions.error && <Alert type="error">{sessions.error.message}</Alert>}
        {!sessions.loading && !sessions.error && !list.length && (
          <EmptyState icon="user" hint={translate("acct.security.noSessions")} />
        )}
        <ul className="acct-sessions">
          {list.map((session, index) => (
            <li key={session.id} className={"acct-session" + (session.isCurrent ? " is-current" : "")}>
              <span className="acct-session__icon"><Icon name={session.isCurrent ? "check" : "clock"} size={18} /></span>
              <div>
                <strong>
                  {session.isCurrent
                    ? translate("acct.security.thisSession")
                    : translate("acct.security.otherSession", { number: index + 1 })}
                </strong>
                <small>{translate("acct.security.signedIn", { date: dateTime(session.createdOn) })}</small>
                <small>{translate("acct.security.renewed", { date: dateTime(session.lastRenewedOn) })}</small>
              </div>
              {!session.isCurrent && (
                <Button variant="ghost" size="small" className="danger-text" onClick={() => setEnding(session)}>
                  {translate("acct.security.endSession")}
                </Button>
              )}
            </li>
          ))}
        </ul>
      </section>

      {ending && (
        <ConfirmDialog
          title={translate(ending === "others" ? "acct.security.endOthers" : "acct.security.endSession")}
          message={translate(ending === "others" ? "acct.security.endOthersConfirm" : "acct.security.endSessionConfirm")}
          confirmLabel={translate(ending === "others" ? "acct.security.endOthers" : "acct.security.endSession")}
          onClose={() => setEnding(null)}
          onConfirm={async () => {
            if (ending === "others") await accountApi.revokeOtherSessions();
            else await accountApi.revokeSession(ending.id);
            toast.success(translate(ending === "others" ? "acct.security.othersEnded" : "acct.security.sessionEnded"));
            sessions.refresh();
          }}
        />
      )}
    </div>
  );
}
