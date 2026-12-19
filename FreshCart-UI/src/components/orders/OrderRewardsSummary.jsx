import { translate } from "../../translations";
import { money } from "../../utils/format";

export function OrderRewardsSummary({ order }) {
  if (!order?.rewardsRedeemed && !order?.rewardsEligible) return null;
  return (
    <p className="muted">
      {order.rewardsRedeemed > 0
        ? translate("acct.ord.rewardsRedeemed", {
            points: order.rewardsRedeemed,
            amount: money(Math.min(order.rewardsRedeemed, order.discountAmount), order.currencyCode),
          })
        : translate("acct.ord.rewardsEligible")}
    </p>
  );
}
