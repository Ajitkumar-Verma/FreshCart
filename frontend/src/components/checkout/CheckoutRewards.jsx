import { useEffect, useState } from "react";
import { Button } from "../ui/Button";
export function CheckoutRewards({ quote, points, onChange, disabled }) {
  const [draft, setDraft] = useState(String(points));
  useEffect(() => setDraft(String(points)), [points]);
  const maximum = quote?.maximumRewardPoints || 0;
  const valid = /^\d+$/.test(draft) && Number(draft) <= maximum;
  return (
    <div className="card">
      <h2>Rewards</h2>
      <p>1 point = ₹1 off. Rewards and coupons cannot be combined.</p>
      {quote ? (
        quote.rewardsEligible ? (
          <p>
            {quote.rewardsAvailable} points available · use up to {maximum}{" "}
            points for this purchase.
          </p>
        ) : (
          <p className="muted">
            Rewards require INR, no coupon, and participation by every shop.
            Remove a coupon to check eligibility.
          </p>
        )
      ) : (
        <p className="muted">
          Confirm delivery details to check reward eligibility and your limit.
        </p>
      )}
      <label className="field">
        Points to redeem
        <input
          className="input"
          type="number"
          min="0"
          max={maximum}
          step="1"
          value={draft}
          disabled={disabled}
          onChange={(event) => setDraft(event.target.value)}
        />
      </label>
      <div className="workflow-actions">
        <Button
          type="button"
          variant="secondary"
          disabled={disabled || !quote?.rewardsEligible || !valid}
          onClick={() => onChange(Number(draft))}
        >
          Apply points
        </Button>
        <Button
          type="button"
          variant="secondary"
          disabled={disabled || !points}
          onClick={() => onChange(0)}
        >
          Remove points
        </Button>
      </div>
      {points > 0 && (
        <p>
          {points} points selected. Your final discount is confirmed in the
          order summary.
        </p>
      )}
    </div>
  );
}
