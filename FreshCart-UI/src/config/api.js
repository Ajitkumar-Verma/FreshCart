export const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL || "http://localhost:5089";

export const apiRoutes = {
  products: "/api/products",
  productsPage: "/api/products/page",
  categories: "/api/categories",
  shops: "/api/shops",
  cart: "/api/cart",
  orders: "/api/orders",
  login: "/api/auth/login",
  register: "/api/auth/register",
  refresh: "/api/auth/refresh",
  profile: "/api/account/profile",
};
