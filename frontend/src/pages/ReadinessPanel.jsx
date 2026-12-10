import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, Select } from "../components/ui/FormField";

const checks = {
  key_storage: [
    "Persistent verification/reset keys",
    "Set DataProtection:KeyDirectory to protected durable storage. Share the key ring between API replicas and restrict access to the API identity.",
  ],
  identity_indexes: [
    "Identity index key limits",
    "The login/token lookup keys are declared wider than the SQL Server index limit. Review existing key lengths and migrate the schema while preserving account values and unique constraints.",
  ],
  email_verification: [
    "Email verification link configured",
    "Set EmailVerification:VerifyUrl to your trusted frontend URL and configure SMTP.",
  ],
  database: [
    "Database connection",
    "Configure the API database connection and ensure SQL Server is reachable.",
  ],
  schema: [
    "Current database schema",
    "Build and publish the current SQL project, then restart the API.",
  ],
  online_payment: [
    "Razorpay settings present",
    "Configure matching Razorpay key ID and secret using User Secrets or environment variables.",
  ],
  webhook: [
    "Payment webhook secret present",
    "Configure the separate webhook secret and subscribe the provider to payment.captured / order.paid at /api/payments/razorpay/webhook.",
  ],
  email: [
    "Email settings present",
    "Configure the email provider’s SMTP host, port, sender and credentials, then verify delivery using a test inbox. Verification and password recovery also need their trusted frontend link settings.",
  ],
  password_recovery: [
    "Password-reset destination present",
    "Configure the trusted PasswordRecovery reset URL for your storefront.",
  ],
  shop_approval: [
    "Shop approved",
    "Ask the platform administrator to approve this shop.",
  ],
  branch: [
    "Active dispatch branch",
    "Create or activate a branch in Shops & branches.",
  ],
  catalog: [
    "Sellable catalog configured",
    "Activate a category, product, and default variant in Products & media.",
  ],
  inventory: [
    "At least one stocked branch item",
    "Create stock rows and record positive stock in Inventory.",
  ],
  delivery: [
    "Delivery coverage and time slots",
    "Configure an active branch with a delivery zone and available time windows.",
  ],
  tax: [
    "Product and branch GST settings",
    "Configure each active product's verified HSN/rate and each active branch's seller/delivery tax settings. Explicit zero rates are supported.",
  ],
};

export function ReadinessPanel({ shops, isAdmin }) {
  const [shopId, setShopId] = useState(isAdmin ? "" : shops[0]?.id || "");
  const [report, setReport] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [revision, setRevision] = useState(0);
  useEffect(() => {
    if (!isAdmin)
      setShopId((current) =>
        shops.some((shop) => shop.id === current)
          ? current
          : shops[0]?.id || "",
      );
  }, [shops, isAdmin]);
  useEffect(() => {
    let active = true;
    setReport(null);
    setError("");
    if (!isAdmin && !shopId) return;
    setLoading(true);
    allApi
      .readiness(shopId)
      .then(({ data }) => {
        if (active) setReport(data);
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [shopId, isAdmin, revision]);
  return (
    <div className="management-panel">
      <h2>Setup readiness</h2>
      <p className="muted">
        Check the selected shop and integration settings before accepting
        orders. These checks confirm configuration and basic setup; verify real
        payment/email delivery separately.
      </p>
      <FormField label="Shop">
        <Select
          value={shopId}
          onChange={(event) => setShopId(event.target.value)}
          placeholder={isAdmin ? "Platform configuration" : "Choose shop"}
          options={shops.map((shop) => ({ value: shop.id, label: shop.name }))}
        />
      </FormField>
      <Button
        variant="secondary"
        disabled={loading || (!isAdmin && !shopId)}
        onClick={() => setRevision((value) => value + 1)}
      >
        Refresh checks
      </Button>
      {loading && <p role="status">Checking setup…</p>}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {report && (
        <>
          <p role="status">
            {report.ready
              ? "Required setup checks passed."
              : "Some required setup needs attention."}{" "}
            API runtime: .NET {report.runtimeVersion}
          </p>
          {report.checks.map((check) => (
            <article className="user-row readiness-check" key={check.key}>
              <div>
                <strong>{checks[check.key]?.[0] || check.key}</strong>
                <small>
                  {check.required
                    ? "Required setup"
                    : check.key === "identity_indexes"
                      ? "Database maintenance"
                      : [
                            "email",
                            "email_verification",
                            "password_recovery",
                          ].includes(check.key)
                        ? "Email setup"
                        : "Optional integration"}
                </small>
                {!check.ready && (
                  <p>
                    {checks[check.key]?.[1] ||
                      "Review the application configuration."}
                  </p>
                )}
              </div>
              <span className="status-pill">
                {check.ready ? "Configured" : "Needs attention"}
              </span>
            </article>
          ))}
        </>
      )}
      {!isAdmin && !shopId && (
        <p className="muted">Choose an authorized shop to inspect its setup.</p>
      )}
    </div>
  );
}
