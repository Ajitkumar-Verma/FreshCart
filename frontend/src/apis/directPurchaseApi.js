import { httpClient } from "./httpClient";
import { routes } from "../constants/routes";
import { signInMessages } from "../features/signInFlow";

const options = (item) => ({
  requiresAuth: true,
  suppressErrorToast: true,
  signInIntent: {
    returnTo: routes.buyNow,
    message: signInMessages.direct,
    cartItem: null,
    directItem: { variantId: item.productVariantId, quantity: item.quantity },
  },
});
const query = (item) =>
  new URLSearchParams({
    productVariantId: item.productVariantId,
    quantity: item.quantity,
  });

export const directPurchaseApi = {
  item: (item) =>
    httpClient.get(`/api/orders/direct/item?${query(item)}`, options(item)),
  offers: (item) =>
    httpClient.get(`/api/coupons/direct?${query(item)}`, options(item)),
  preview: (body) =>
    httpClient.post("/api/orders/direct/preview", body, options(body.item)),
  checkout: (body) =>
    httpClient.post("/api/orders/direct/checkout", body, options(body.item)),
};
