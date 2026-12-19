import { translate } from "../../translations";

/** Display helpers for the order (0-6) and payment (0-5) state codes shared by API and client. */
export const orderTone = ["info", "info", "warning", "warning", "warning", "success", "danger"];
export const paymentTone = ["warning", "success", "danger", "danger", "warning", "info"];
export const orderStatusLabel = (status) => translate("acct.ord.status." + status);
export const paymentStatusLabel = (status) => translate("acct.ord.pay." + (status ?? 0));
/** Happy-path steps, in order; Cancelled (6) is shown as its own state. */
export const orderSteps = [0, 1, 2, 3, 4, 5];
