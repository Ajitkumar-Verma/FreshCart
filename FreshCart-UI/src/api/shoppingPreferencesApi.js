import { httpClient } from "./httpClient";
const options = { suppressErrorToast: true };
export const shoppingPreferencesApi = {
  get: () => httpClient.get("/api/shopping-preferences", options),
  set: (enabled) =>
    httpClient.put(
      "/api/shopping-preferences",
      { recommendationsEnabled: enabled },
      options,
    ),
  clear: () => httpClient.delete("/api/shopping-preferences", options),
  suggestions: () =>
    httpClient.get("/api/shopping-preferences/suggestions", options),
  addCart: (variantId) =>
    httpClient.post(`/api/cart/items/${variantId}`, { quantity: 1 }, options),
};
