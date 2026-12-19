import { useEffect, useState } from "react";
import { Button } from "../Button";
import { FormField, TextInput } from "../FormField";
import { Icon } from "../Icon";
import { translate } from "../../translations/index.js";

export function CheckoutRewards({ quote, points, onChange, disabled }) {
  const [draft, setDraft] = useState(String(points));
  useEffect(() => setDraft(String(points)), [points]);
  const maximum = quote?.maximumRewardPoints || 0;
  const valid = /^\d+$/.test(draft) && Number(draft) <= maximum;
  const apply = () => {
    if (!disabled && quote?.rewardsEligible && valid) onChange(Number(draft));
  };
  return (
    <section className="detail-card checkout-savings">
      <h3><Icon name="gift" size={18} /> {translate("store.rewards.title")}</h3>
      <p className="muted">{translate("store.rewards.rule")}</p>
      {quote ? (
        quote.rewardsEligible ? (
          <p>{translate("store.rewards.available", { available: quote.rewardsAvailable, maximum })}</p>
        ) : (
          <p className="muted">{translate("store.rewards.ineligible")}</p>
        )
      ) : (
        <p className="muted">{translate("store.rewards.pending")}</p>
      )}
      <div className="inline-field">
        <FormField
          label={translate("store.rewards.points")}
          error={draft !== "" && !valid && quote?.rewardsEligible ? translate("store.rewards.invalid", { maximum }) : undefined}
        >
          <TextInput
            form="rewards-field"
            type="number"
            inputMode="numeric"
            min="0"
            step="1"
            value={draft}
            disabled={disabled}
            onChange={(event) => setDraft(event.target.value)}
            onKeyDown={(event) => {
              if (event.key === "Enter") {
                event.preventDefault();
                apply();
              }
            }}
          />
        </FormField>
        <Button variant="secondary" disabled={disabled || !quote?.rewardsEligible || !valid} onClick={apply}>
          {translate("store.rewards.apply")}
        </Button>
        <Button variant="ghost" disabled={disabled || !points} onClick={() => onChange(0)}>
          {translate("store.rewards.remove")}
        </Button>
      </div>
      {points > 0 && <p className="chip chip--success">{translate("store.rewards.selected", { points })}</p>}
    </section>
  );
}
