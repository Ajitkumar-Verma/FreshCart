import { httpClient } from "./httpClient";

export const shopApi = {
  mine: () => httpClient.get("/api/shops/mine"),
  create: (body) => httpClient.post("/api/shops", body),
  update: (shopId, body) => httpClient.put(`/api/shops/${shopId}`, body),
  setStatus: (shopId, body) =>
    httpClient.put(`/api/shops/${shopId}/status`, body),
  products: (filters = {}) =>
    httpClient.get(`/api/products?${new URLSearchParams(filters)}`),
  lowStock: (shopId) =>
    httpClient.get(`/api/shops/${shopId}/inventory/low-stock`),
  orders: (shopId) => httpClient.get(`/api/shops/${shopId}/orders`),
  updateOrderStatus: (shopId, shopOrderId, body) =>
    httpClient.put(`/api/shops/${shopId}/orders/${shopOrderId}/status`, body),
  salesReport: (shopId, fromDate, toDate) =>
    httpClient.get(
      `/api/shops/${shopId}/reports/sales?fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}`,
    ),
  popularProducts: (shopId, fromDate, toDate, take = 10) =>
    httpClient.get(
      `/api/shops/${shopId}/reports/popular-products?fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&take=${take}`,
    ),
  createProduct: (body) => httpClient.post("/api/products", body),
  inventory: (shopId) => httpClient.get(`/api/shops/${shopId}/inventory`),
  createInventory: (shopId, branchId, productVariantId) =>
    httpClient.post(
      `/api/shops/${shopId}/inventory/branches/${branchId}/variants/${productVariantId}`,
      {},
    ),
  adjustInventory: (shopId, inventoryId, body) =>
    httpClient.post(
      `/api/shops/${shopId}/inventory/${inventoryId}/adjustments`,
      body,
    ),
};
