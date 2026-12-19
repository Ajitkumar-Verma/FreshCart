import { httpClient } from "./httpClient";

export const adminApi = {
  createAdministrator: (body) => httpClient.post("/api/superusers", body),
  users: () => httpClient.get("/api/users"),
  enableShopDesk: (userId) =>
    httpClient.put(`/api/users/${userId}/shop-desk-access`),
  createUser: (body) =>
    httpClient.post("/api/users", {
      ...body,
      phoneNumber: body.phoneNumber?.trim() || null,
    }),
  updateUser: (userId, body) =>
    httpClient.put(`/api/users/${userId}`, {
      ...body,
      phoneNumber: body.phoneNumber?.trim() || null,
    }),
  deleteUser: (userId) => httpClient.delete(`/api/users/${userId}`),
  auditLogs: (filters = {}) =>
    httpClient.get(`/api/audit-logs?${new URLSearchParams(filters)}`),
  platformSales: (fromDate, toDate) =>
    httpClient.get(
      `/api/reports/platform/sales?fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}`,
    ),
  pendingRefunds: () => httpClient.get("/api/refunds/pending"),
  settleRefund: (refundId, body) =>
    httpClient.put(`/api/refunds/${refundId}/settlement`, body),
  pendingDisputes: () => httpClient.get("/api/disputes/pending"),
  resolveDispute: (disputeId, body) =>
    httpClient.put(`/api/disputes/${disputeId}/resolution`, body),
  pendingReviewReports: () => httpClient.get("/api/reviews/reports/pending"),
  resolveReviewReport: (reportId, body) =>
    httpClient.put(`/api/reviews/reports/${reportId}/resolution`, body),
  refunds: () => httpClient.get("/api/refunds/pending"),
};
