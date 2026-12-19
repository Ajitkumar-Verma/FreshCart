import { apiRoutes } from "../config/api";
import { httpClient, authStorage } from "./httpClient";

export { authStorage };

export const freshcartApi = {
  listProducts: (filters = {}) => {
    const query = new URLSearchParams(
      Object.entries(filters).filter(
        ([, value]) => value !== undefined && value !== "" && value !== false,
      ),
    );
    return httpClient.get(
      `${apiRoutes.products}${query.toString() ? `?${query}` : ""}`,
    );
  },
  createProduct: (body) => httpClient.post(apiRoutes.products, body),
  updateProduct: (productId, body) =>
    httpClient.put(`${apiRoutes.products}/${productId}`, body),
  deleteProduct: (productId) =>
    httpClient.delete(`${apiRoutes.products}/${productId}`),
  listCategories: () => httpClient.get(apiRoutes.categories),
  listShops: () => httpClient.get(apiRoutes.shops),
  getCart: () => httpClient.get(apiRoutes.cart),
  checkout: (body) => httpClient.post(`${apiRoutes.orders}/checkout`, body),
  listOrders: () => httpClient.get(apiRoutes.orders),
  getProfile: () => httpClient.get(apiRoutes.profile),
  updateProfile: (body) =>
    httpClient.put(apiRoutes.profile, {
      ...body,
      phoneNumber: body.phoneNumber?.trim() || null,
    }),
  login: async (body) => {
    const result = await httpClient.post(apiRoutes.login, body, {
      anonymous: true,
      suppressErrorToast: true,
    });
    authStorage.write(result.data);
    return result;
  },
  register: async (body) => {
    const result = await httpClient.post(
      apiRoutes.register,
      { ...body, phoneNumber: body.phoneNumber?.trim() || null },
      { anonymous: true, suppressErrorToast: true },
    );
    authStorage.write(result.data);
    return result;
  },
  logout: () => authStorage.clear(),
};
