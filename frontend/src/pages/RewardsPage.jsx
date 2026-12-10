import { useEffect, useState } from "react";
import { loyaltyApi } from "../apis/loyaltyApi";
import { Button } from "../components/ui/Button";
import { DataGrid } from "../components/ui/DataGrid";
import { routes } from "../constants/routes";
import { dateTime } from "../utils/format";
export function RewardsPage({ onNavigate }) {
  const [wallet, setWallet] = useState(null),
    [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const load = async () => {
    setBusy(true);
    setError("");
    try {
      setWallet((await loyaltyApi.wallet()).data);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  useEffect(() => {
    load();
  }, []);
  return (
    <section className="section">
      <div className="breadcrumb">
        <button
          className="text-button"
          onClick={() => onNavigate(routes.profile)}
        >
          Your profile
        </button>
        <span>›</span>
        <span>Rewards</span>
      </div>
      <h1>Your rewards</h1>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      <div className="card">
        <div className="panel-heading">
          <h2>
            {wallet
              ? wallet.availablePoints + " points available"
              : "Rewards wallet"}
          </h2>
          <Button variant="secondary" disabled={busy} onClick={load}>
            {busy ? "Refreshing…" : "Refresh balance"}
          </Button>
        </div>
        <p>
          Earn 1 point per ₹{wallet?.spendPerPoint || 100} of eligible item
          spend after payment and full delivery. Use 1 point for ₹1 off, up to{" "}
          {wallet?.redemptionPercent || 10}% of your item subtotal.
        </p>
        <p className="muted">
          Every shop in the purchase must participate. Rewards apply to INR
          purchases without coupons. Delivery fees do not earn points. Points
          have no expiry under the current policy.
        </p>
        {wallet?.balance < 0 && (
          <p role="status">
            A refund reversed points you had already spent. Your balance is{" "}
            {wallet.balance}; future earnings will cover this before points
            become available again. No cash payment is required.
          </p>
        )}
      </div>
      <DataGrid
        title="Latest reward activity (up to 200 entries)"
        items={wallet?.entries || []}
        loading={busy}
        columns={[
          {
            key: "date",
            label: "Date",
            value: (item) => dateTime(item.createdOn),
          },
          {
            key: "order",
            label: "Order",
            value: (item) => item.orderNumber,
            render: (item) => (
              <button
                className="text-button"
                onClick={() =>
                  onNavigate(routes.orderDetailPrefix + item.orderId)
                }
              >
                {item.orderNumber}
              </button>
            ),
          },
          {
            key: "description",
            label: "Activity",
            value: (item) => item.description,
          },
          {
            key: "points",
            label: "Points",
            value: (item) => item.points,
            render: (item) => (
              <strong>
                {item.points > 0 ? "+" : ""}
                {item.points}
              </strong>
            ),
          },
        ]}
      />
      <p className="muted">
        The balance includes all activity. Cancellation, completed refunds and
        invoice changes create adjustment entries; earlier entries are kept.
      </p>
    </section>
  );
}
