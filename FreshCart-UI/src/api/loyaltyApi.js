import { httpClient } from "./httpClient";
const options = { suppressErrorToast: true };
export const loyaltyApi = {
  wallet: () => httpClient.get("/api/loyalty", options),
  shop: (shopId) => httpClient.get(`/api/shops/${shopId}/loyalty`, options),
  setShop: (shopId, enabled) =>
    httpClient.put(`/api/shops/${shopId}/loyalty`, { enabled }, options),
};
