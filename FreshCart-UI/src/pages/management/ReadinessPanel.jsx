import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { Button } from "../../components/Button";
import { EmptyState } from "../../components/EmptyState";
import { Skeleton } from "../../components/Skeleton";
import { StatusChip } from "../../components/StatusChip";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { translate } from "../../translations";

const known = [
  "key_storage",
  "identity_indexes",
  "email_verification",
  "database",
  "schema",
  "online_payment",
  "webhook",
  "email",
  "password_recovery",
  "shop_approval",
  "branch",
  "catalog",
  "inventory",
  "delivery",
  "tax",
];
const emailChecks = ["email", "email_verification", "password_recovery"];

function kind(check) {
  if (check.required) return "mgmt.ready.required";
  if (check.key === "identity_indexes") return "mgmt.ready.maintenance";
  return emailChecks.includes(check.key) ? "mgmt.ready.emailSetup" : "mgmt.ready.optional";
}

export function ReadinessPanel({ shops, isAdmin }) {
  const [shopId, setShopId] = useState(isAdmin ? "" : shops[0]?.id || "");
  const [report, setReport] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [revision, setRevision] = useState(0);
  useEffect(() => {
    if (!isAdmin) setShopId((current) => (shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""));
  }, [shops, isAdmin]);
  useEffect(() => {
    let active = true;
    setReport(null);
    setError("");
    if (!isAdmin && !shopId) return undefined;
    setLoading(true);
    allApi
      .readiness(shopId)
      .then(({ data }) => active && setReport(data))
      .catch((exception) => active && setError(exception.message))
      .finally(() => active && setLoading(false));
    return () => {
      active = false;
    };
  }, [shopId, isAdmin, revision]);
  if (!isAdmin && !shops.length) return <EmptyState hint={translate("mgmt.scope.noShops")} icon="store" />;
  return (
    <div className="management-panel mgmt-stack">
      <p className="muted">{translate("mgmt.ready.intro")}</p>
      <div className="mgmt-toolbar">
        <ScopeSelect
          shops={shops}
          value={shopId}
          onChange={setShopId}
          placeholder={translate(isAdmin ? "mgmt.ready.platform" : "mgmt.scope.chooseShop")}
        />
        <Button variant="secondary" icon="refresh" disabled={loading || (!isAdmin && !shopId)} onClick={() => setRevision((value) => value + 1)}>
          {translate("mgmt.ready.refresh")}
        </Button>
      </div>
      {loading && (
        <div role="status" className="data-grid__loading">
          <Skeleton height={56} />
          <Skeleton height={56} />
          <Skeleton height={56} />
        </div>
      )}
      {error && <p className="field__error" role="alert">{error}</p>}
      {report && (
        <>
          <p role="status">
            <StatusChip tone={report.ready ? "success" : "warning"}>
              {translate(report.ready ? "mgmt.ready.passed" : "mgmt.ready.attention")}
            </StatusChip>{" "}
            <small className="muted">{translate("mgmt.ready.runtime", { version: report.runtimeVersion })}</small>
          </p>
          <ul className="readiness-list">
            {(report.checks || []).map((check) => (
              <li className="card readiness-check" key={check.key}>
                <div>
                  <strong>{known.includes(check.key) ? translate(`mgmt.ready.${check.key}.title`) : check.key}</strong>
                  <small>{translate(kind(check))}</small>
                  {!check.ready && (
                    <p>{known.includes(check.key) ? translate(`mgmt.ready.${check.key}.fix`) : translate("mgmt.ready.review")}</p>
                  )}
                </div>
                <StatusChip tone={check.ready ? "success" : "warning"}>
                  {translate(check.ready ? "mgmt.ready.configured" : "mgmt.ready.needs")}
                </StatusChip>
              </li>
            ))}
          </ul>
        </>
      )}
    </div>
  );
}
