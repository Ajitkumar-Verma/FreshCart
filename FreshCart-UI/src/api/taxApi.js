import { httpClient } from "./httpClient";

export const taxApi = {
  product: (id) => httpClient.get(`/api/products/${id}/tax`),
  saveProduct: (id, body) => httpClient.put(`/api/products/${id}/tax`, body),
  branch: (shopId, branchId) =>
    httpClient.get(`/api/shops/${shopId}/branches/${branchId}/tax`),
  saveBranch: (shopId, branchId, body) =>
    httpClient.put(`/api/shops/${shopId}/branches/${branchId}/tax`, body),
  payments: (options) => httpClient.get("/api/payments/options", options),
};
