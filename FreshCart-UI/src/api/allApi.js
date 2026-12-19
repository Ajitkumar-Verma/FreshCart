import { httpClient } from "./httpClient";
import { fileToUpload } from "../utils/fileContent";

export const allApi = {
  browse: {
    products: (filters) =>
      httpClient.get(
        "/api/products/page?" +
          new URLSearchParams(
            Object.entries(filters).filter(
              ([, v]) => v !== "" && v != null && v !== false,
            ),
          ),
      ),
    mine: (filters) =>
      httpClient.get(
        "/api/orders/page?" +
          new URLSearchParams(
            Object.entries(filters).filter(([, v]) => v !== "" && v != null),
          ),
      ),
    orders: (query, page) =>
      httpClient.get(
        "/api/orders/search/page?" + new URLSearchParams({ query, page }),
      ),
    candidates: (shopId, query, page) =>
      httpClient.get(
        `/api/shops/${shopId}/memberships/candidates/page?${new URLSearchParams({ query, page })}`,
      ),
  },
  support: {
    order: (id) => httpClient.get(`/api/orders/${id}/support`),
    shop: (id) => httpClient.get(`/api/shops/${id}/support`),
    create: (id, body) => httpClient.post(`/api/orders/${id}/support`, body),
    get: (id) => httpClient.get(`/api/support/${id}`),
    reply: (id, body) => httpClient.post(`/api/support/${id}/messages`, body),
    status: (id, status) =>
      httpClient.put(`/api/support/${id}/status`, { status }),
    attach: async (id, messageId, file) =>
      httpClient.post(
        `/api/support/${id}/messages/${messageId}/attachments`,
        await fileToUpload(file),
      ),
    download: (id, attachmentId) =>
      httpClient.get(`/api/support/${id}/attachments/${attachmentId}`),
  },
  returns: {
    policy: (shopId) => httpClient.get(`/api/shops/${shopId}/return-policy`),
    savePolicy: (shopId, body) =>
      httpClient.put(`/api/shops/${shopId}/return-policy`, body),
    mine: (orderId) => httpClient.get(`/api/orders/${orderId}/returns`),
    create: (orderId, body) =>
      httpClient.post(`/api/orders/${orderId}/returns`, body),
    shop: (shopId) => httpClient.get(`/api/shops/${shopId}/returns`),
    update: (shopId, id, body) =>
      httpClient.put(`/api/shops/${shopId}/returns/${id}`, body),
    requestRefund: (orderId, id) =>
      httpClient.post(`/api/orders/${orderId}/returns/${id}/refund`, {}),
  },
  readiness: (shopId) =>
    httpClient.get(
      `/api/readiness${shopId ? `?shopId=${encodeURIComponent(shopId)}` : ""}`,
    ),
  orderEmails: {
    list: () => httpClient.get("/api/order-emails"),
    retry: (id) => httpClient.post(`/api/order-emails/${id}/retry`, {}),
  },
  notifications: {
    list: () => httpClient.get("/api/notifications"),
    read: (id) => httpClient.put(`/api/notifications/${id}/read`, {}),
    remove: (id) => httpClient.delete(`/api/notifications/${id}`),
  },
  wishlists: {
    list: () => httpClient.get("/api/wishlists"),
    create: (body) => httpClient.post("/api/wishlists", body),
    rename: (id, body) => httpClient.put(`/api/wishlists/${id}`, body),
    remove: (id) => httpClient.delete(`/api/wishlists/${id}`),
    items: (id) => httpClient.get(`/api/wishlists/${id}/items`),
    add: (id, productId) =>
      httpClient.post(`/api/wishlists/${id}/items/${productId}`, {}),
    updateItemQuantity: (id, productId, body) =>
      httpClient.put(`/api/wishlists/${id}/items/${productId}`, body),
    removeItem: (id, productId) =>
      httpClient.delete(`/api/wishlists/${id}/items/${productId}`),
  },
  memberships: {
    candidates: (shopId, query) =>
      httpClient.get(
        `/api/shops/${shopId}/memberships/candidates?${new URLSearchParams({ query })}`,
      ),
    list: (shopId) => httpClient.get(`/api/shops/${shopId}/memberships`),
    create: (shopId, body) =>
      httpClient.post(`/api/shops/${shopId}/memberships`, body),
    update: (shopId, id, body) =>
      httpClient.put(`/api/shops/${shopId}/memberships/${id}`, body),
    remove: (shopId, id) =>
      httpClient.delete(`/api/shops/${shopId}/memberships/${id}`),
  },
  users: {
    list: () => httpClient.get("/api/users"),
    get: (id) => httpClient.get(`/api/users/${id}`),
    create: (body) => httpClient.post("/api/users", body),
    update: (id, body) =>
      httpClient.put(`/api/users/${id}`, {
        ...body,
        phoneNumber: body.phoneNumber?.trim() || null,
      }),
    remove: (id) => httpClient.delete(`/api/users/${id}`),
  },
  categories: {
    list: () => httpClient.get("/api/categories"),
    manage: () => httpClient.get("/api/categories/management"),
    create: (body) => httpClient.post("/api/categories", body),
    update: (id, body) => httpClient.put(`/api/categories/${id}`, body),
    setActivation: (id, isActive) =>
      httpClient.put(`/api/categories/${id}/activation`, { isActive }),
    restore: (id) => httpClient.put(`/api/categories/${id}/restore`, {}),
    remove: (id) => httpClient.delete(`/api/categories/${id}`),
  },
  products: {
    manageList: () => httpClient.get("/api/products/managed"),
    managed: (id) => httpClient.get(`/api/products/managed/${id}`),
    list: (query = "") =>
      httpClient.get(`/api/products${query ? `?${query}` : ""}`),
    get: (id) => httpClient.get(`/api/products/${id}`),
    create: (body) => httpClient.post("/api/products", body),
    update: (id, body) => httpClient.put(`/api/products/${id}`, body),
    remove: (id) => httpClient.delete(`/api/products/${id}`),
  },
  variants: {
    list: (productId) => httpClient.get(`/api/products/${productId}/variants`),
    create: (productId, body) =>
      httpClient.post(`/api/products/${productId}/variants`, body),
    update: (productId, id, body) =>
      httpClient.put(`/api/products/${productId}/variants/${id}`, body),
    remove: (productId, id) =>
      httpClient.delete(`/api/products/${productId}/variants/${id}`),
  },
  shops: {
    platformFee: (id, value) =>
      httpClient.put(`/api/shops/${id}/platform-fee`, {
        platformFeePercent: value,
      }),
    list: (options) => httpClient.get("/api/shops", options),
    mine: () => httpClient.get("/api/shops/mine"),
    create: (body) => httpClient.post("/api/shops", body),
    update: (id, body) => httpClient.put(`/api/shops/${id}`, body),
    status: (id, body) => httpClient.put(`/api/shops/${id}/status`, body),
    remove: (id) => httpClient.delete(`/api/shops/${id}`),
  },
  branches: {
    list: (shopId, options) =>
      httpClient.get(`/api/shops/${shopId}/branches`, options),
    create: (shopId, body) =>
      httpClient.post(`/api/shops/${shopId}/branches`, body),
    update: (shopId, id, body) =>
      httpClient.put(`/api/shops/${shopId}/branches/${id}`, body),
    remove: (shopId, id) =>
      httpClient.delete(`/api/shops/${shopId}/branches/${id}`),
  },
  inventory: {
    reorderLevel: (shopId, id, body) =>
      httpClient.put(
        `/api/shops/${shopId}/inventory/${id}/reorder-level`,
        body,
      ),
    list: (shopId) => httpClient.get(`/api/shops/${shopId}/inventory`),
    create: (shopId, branchId, variantId) =>
      httpClient.post(
        `/api/shops/${shopId}/inventory/branches/${branchId}/variants/${variantId}`,
        {},
      ),
    adjust: (shopId, id, body) =>
      httpClient.post(`/api/shops/${shopId}/inventory/${id}/adjustments`, body),
  },
  cart: {
    get: (options) => httpClient.get("/api/cart", options),
    update: (id, body, options) =>
      httpClient.put(`/api/cart/items/${id}`, body, options),
    remove: (id, options) =>
      httpClient.delete(`/api/cart/items/${id}`, options),
  },
  orders: {
    refundHistory: (id) => httpClient.get(`/api/orders/${id}/refunds`),
    requestStatus: (requestId, options) =>
      httpClient.get(`/api/orders/checkout/requests/${requestId}`, options),
    resumePayment: (id) =>
      httpClient.post(`/api/orders/${id}/payment/resume`, {}),
    search: (query = "") =>
      httpClient.get(`/api/orders/search?${new URLSearchParams({ query })}`),
    preview: (body, options) =>
      httpClient.post("/api/orders/checkout/preview", body, options),
    invoice: (id) => httpClient.get(`/api/orders/${id}/invoice`),
    invoicePdf: (id) => httpClient.get(`/api/orders/${id}/invoice/pdf`).then((result) => result.data),
    invoiceVersionPdf: (id, version) => httpClient.get(`/api/orders/${id}/invoices/${version}/pdf`).then((result) => result.data),
    list: () => httpClient.get("/api/orders"),
    get: (id) => httpClient.get(`/api/orders/${id}`),
    checkout: (body, options) =>
      httpClient.post("/api/orders/checkout", body, options),
    reorder: (id) => httpClient.post(`/api/orders/${id}/reorder`, {}),
    cancel: (id) => httpClient.post(`/api/orders/${id}/cancel`, {}),
    payment: (id) => httpClient.get(`/api/orders/${id}/payment`),
    confirmCash: (id, body) =>
      httpClient.post(`/api/orders/${id}/payment/cash-received`, body),
    verifyPayment: (id, body) =>
      httpClient.post(`/api/orders/${id}/payment/razorpay/verify`, body),
    refund: (id, body) => httpClient.post(`/api/orders/${id}/refunds`, body),
    dispute: (id, body) => httpClient.post(`/api/orders/${id}/disputes`, body),
  },
  addresses: {
    get: (id) => httpClient.get("/api/addresses/" + id),
    list: (options) => httpClient.get("/api/addresses", options),
    create: (body) => httpClient.post("/api/addresses", body),
    update: (id, body) => httpClient.put(`/api/addresses/${id}`, body),
    setDefault: (id) => httpClient.put(`/api/addresses/${id}/default`, {}),
    remove: (id) => httpClient.delete(`/api/addresses/${id}`),
  },
  reviews: {
    removeMine: (productId, reviewId) =>
      httpClient.delete(`/api/products/${productId}/reviews/mine/${reviewId}`),
    list: (id) => httpClient.get(`/api/products/${id}/reviews`),
    page: (id, query) => httpClient.get(`/api/products/${id}/reviews/page?${new URLSearchParams(query)}`),
    summary: (id) => httpClient.get(`/api/products/${id}/reviews/summary`),
    save: (productId, itemId, body) =>
      httpClient.put(
        `/api/products/${productId}/reviews/order-items/${itemId}`,
        body,
      ),
    report: (productId, id, body) =>
      httpClient.post(`/api/products/${productId}/reviews/reports/${id}`, body),
    moderate: (productId, reviewId, isPublished) =>
      httpClient.patch(
        `/api/products/${productId}/reviews/moderation/${reviewId}?isPublished=${isPublished}`,
        {},
      ),
  },
  coupons: {
    managed: () => httpClient.get("/api/coupons/managed"),
    available: (selectedIds, options) => {
      const query = new URLSearchParams();
      selectedIds?.forEach((id) =>
        query.append("selectedProductVariantIds", id),
      );
      return httpClient.get(
        "/api/coupons/available" + (selectedIds ? "?" + query : ""),
        options,
      );
    },
    list: () => httpClient.get("/api/coupons"),
    create: (body) => httpClient.post("/api/coupons", body),
    update: (id, body) => httpClient.put(`/api/coupons/${id}`, body),
    remove: (id) => httpClient.delete(`/api/coupons/${id}`),
  },
  images: {
    list: (id) => httpClient.get(`/api/products/${id}/images`),
    create: (id, body) => httpClient.post(`/api/products/${id}/images`, body),
    update: (pid, id, body) =>
      httpClient.put(`/api/products/${pid}/images/${id}`, body),
    remove: (pid, id) => httpClient.delete(`/api/products/${pid}/images/${id}`),
    upload: async (id, { file, altText, sortOrder }) =>
      httpClient.post(`/api/products/${id}/images/upload`, {
        ...(await fileToUpload(file)),
        altText,
        sortOrder,
      }),
  },
  moderation: {
    pendingRefunds: () => httpClient.get("/api/refunds/pending"),
    settleRefund: (id, body) =>
      httpClient.put(`/api/refunds/${id}/settlement`, body),
    pendingDisputes: () => httpClient.get("/api/disputes/pending"),
    resolveDispute: (id, body) =>
      httpClient.put(`/api/disputes/${id}/resolution`, body),
    pendingReviews: () => httpClient.get("/api/reviews/reports/pending"),
    resolveReview: (id, body) =>
      httpClient.put(`/api/reviews/reports/${id}/resolution`, body),
    auditLogs: (filters = {}) =>
      httpClient.get(
        `/api/audit-logs?${new URLSearchParams(Object.entries(filters).filter(([, value]) => value !== "" && value != null))}`,
      ),
  },
  delivery: {
    zonesByPostalCode: (postalCode, options) =>
      httpClient.get(
        `/api/delivery-zones?${new URLSearchParams({ postalCode })}`,
        options,
      ),
    slotsAvailable: (branchId, date, options) =>
      httpClient.get(
        `/api/delivery-slots?branchId=${encodeURIComponent(branchId)}&date=${encodeURIComponent(date)}`,
        options,
      ),
    zones: (shopId, branchId) =>
      httpClient.get(
        `/api/shops/${shopId}/branches/${branchId}/delivery-zones`,
      ),
    createZone: (shopId, branchId, body) =>
      httpClient.post(
        `/api/shops/${shopId}/branches/${branchId}/delivery-zones`,
        body,
      ),
    updateZone: (shopId, branchId, id, body) =>
      httpClient.put(
        `/api/shops/${shopId}/branches/${branchId}/delivery-zones/${id}`,
        body,
      ),
    removeZone: (shopId, branchId, id) =>
      httpClient.delete(
        `/api/shops/${shopId}/branches/${branchId}/delivery-zones/${id}`,
      ),
    slots: (shopId, branchId) =>
      httpClient.get(
        `/api/shops/${shopId}/branches/${branchId}/delivery-slots`,
      ),
    createSlot: (shopId, branchId, body) =>
      httpClient.post(
        `/api/shops/${shopId}/branches/${branchId}/delivery-slots`,
        body,
      ),
    updateSlot: (shopId, branchId, id, body) =>
      httpClient.put(
        `/api/shops/${shopId}/branches/${branchId}/delivery-slots/${id}`,
        body,
      ),
    removeSlot: (shopId, branchId, id) =>
      httpClient.delete(
        `/api/shops/${shopId}/branches/${branchId}/delivery-slots/${id}`,
      ),
  },
  shopOrders: {
    saveTracking: (shopId, id, body) =>
      httpClient.put(`/api/shops/${shopId}/orders/${id}/tracking`, body),
    list: (id) => httpClient.get(`/api/shops/${id}/orders`),
    update: (shopId, id, body) =>
      httpClient.put(`/api/shops/${shopId}/orders/${id}/status`, body),
  },
};
