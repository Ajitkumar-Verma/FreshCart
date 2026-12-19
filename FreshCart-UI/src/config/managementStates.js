import { translate } from "../translations";
import { emailStates } from "./commerce";

/** Translated names for the order-email state list in `commerce.js`. */
export const emailStateText = (index) =>
  emailStates[index] == null ? translate("mgmt.common.unknown") : translate(`mgmt.emailState.${index}`);
