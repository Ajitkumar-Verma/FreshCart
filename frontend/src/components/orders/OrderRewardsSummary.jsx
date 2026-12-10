import { money } from "../../utils/format";
export function OrderRewardsSummary({ order }) {
  if (!order?.rewardsRedeemed && !order?.rewardsEligible) return null;
  return (
    <p className="muted">
      {order.rewardsRedeemed > 0 ? (
        <>
          {order.rewardsRedeemed} points originally redeemed. Rewards discount{" "}
          {money(
            Math.min(order.rewardsRedeemed, order.discountAmount),
            order.currencyCode,
          )}{" "}
          is included above. Adjustments appear in your rewards wallet.
        </>
      ) : (
        "Eligible reward earnings are credited after payment and full delivery and adjusted for refunds."
      )}
    </p>
  );
}
