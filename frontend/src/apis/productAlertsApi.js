import { httpClient } from "./httpClient";
const options = { suppressErrorToast: true };
export const productAlertsApi = {
  list: () => httpClient.get("/api/product-alerts", options),
  set: (variantId, body) =>
    httpClient.put(`/api/product-alerts/${variantId}`, body, options),
  remove: (variantId) =>
    httpClient.delete(`/api/product-alerts/${variantId}`, options),
  removeAll: () => httpClient.delete("/api/product-alerts", options),
};
