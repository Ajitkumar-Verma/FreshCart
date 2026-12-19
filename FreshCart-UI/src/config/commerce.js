/** Order state codes (0 New to 6 Cancelled); labels come from the translations through `orderStatusLabel`. */
export const orderStates = [0, 1, 2, 3, 4, 5, 6];
export const orderTransitions = {
  0: [1, 6],
  1: [2, 6],
  2: [3],
  3: [4],
  4: [5],
  5: [],
  6: [],
};
/** Order email state codes; labels are the `mgmt.emailState.<code>` translations. */
export const emailStates = [0, 1, 2, 3];
export const passwordPolicy = { minimumLength: 12, maximumLength: 128 };
export const discountTypes = { percentage: 0, fixed: 1 };
export const deliveryAdvanceDays = 14;
export const purchaseIntentLifetimeMs = 15 * 60 * 1000;
export const purchaseQuantityLimits = { minimum: 0.001, maximum: 9999999 };

export const maximumSelectedCartProducts = 200;
