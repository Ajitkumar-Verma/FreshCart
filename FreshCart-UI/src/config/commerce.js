export const orderStates = [
  "New",
  "Confirmed",
  "Preparing",
  "Ready",
  "Out for delivery",
  "Delivered",
  "Cancelled",
];
export const orderTransitions = {
  0: [1, 6],
  1: [2, 6],
  2: [3],
  3: [4],
  4: [5],
  5: [],
  6: [],
};
export const paymentStates = [
  "Pending",
  "Paid",
  "Cancelled",
  "Failed",
  "Partially refunded",
  "Refunded",
];
export const emailStates = ["Pending", "Sending", "Sent", "Failed"];
export const passwordPolicy = { minimumLength: 12, maximumLength: 128 };
export const discountTypes = { percentage: 0, fixed: 1 };
export const deliveryAdvanceDays = 14;
export const purchaseIntentLifetimeMs = 15 * 60 * 1000;
export const purchaseQuantityLimits = { minimum: 0.001, maximum: 9999999 };

export const maximumSelectedCartProducts = 200;
