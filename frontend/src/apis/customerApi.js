import { httpClient } from "./httpClient";
import { signInMessages } from "../features/signInFlow";
import { routes } from "../constants/routes";

export const customerApi = {
  addresses: () => httpClient.get("/api/addresses"),
  createAddress: (body) => httpClient.post("/api/addresses", body),
  updateAddress: (addressId, body) =>
    httpClient.put(`/api/addresses/${addressId}`, body),
  deleteAddress: (addressId) =>
    httpClient.delete(`/api/addresses/${addressId}`),
  addCartItem: (variantId, body) =>
    httpClient.post(`/api/cart/items/${variantId}`, body, {
      requiresAuth: true,
      signInIntent: {
        returnTo: routes.cart,
        message: signInMessages.cart,
        cartItem: { variantId, quantity: body.quantity },
      },
    }),
  updateCartItem: (variantId, body) =>
    httpClient.put(`/api/cart/items/${variantId}`, body),
  removeCartItem: (variantId) =>
    httpClient.delete(`/api/cart/items/${variantId}`),
  orderDetail: (orderId) => httpClient.get(`/api/orders/${orderId}`),
  cancelOrder: (orderId) =>
    httpClient.post(`/api/orders/${orderId}/cancel`, {}),
  reorder: (orderId) => httpClient.post(`/api/orders/${orderId}/reorder`, {}),
  requestRefund: (orderId, body) =>
    httpClient.post(`/api/orders/${orderId}/refunds`, body),
  requestDispute: (orderId, body) =>
    httpClient.post(`/api/orders/${orderId}/disputes`, body),
  notifications: () => httpClient.get("/api/notifications"),
  markNotificationRead: (notificationId) =>
    httpClient.put(`/api/notifications/${notificationId}/read`, {}),
  reportReview: (productId, reviewId, body) =>
    httpClient.post(
      `/api/products/${productId}/reviews/reports/${reviewId}`,
      body,
    ),
};
