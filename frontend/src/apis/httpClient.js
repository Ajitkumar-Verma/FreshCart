import { API_BASE_URL, apiRoutes } from "../constants/api";
import { ApiError } from "../types/api";

const tokenKey = "freshcart.auth";
export const authStorage = {
  read: () => JSON.parse(localStorage.getItem(tokenKey) || "null"),
  write: (value) => localStorage.setItem(tokenKey, JSON.stringify(value)),
  clear: () => localStorage.removeItem(tokenKey),
};

async function request(path, options = {}, canRetry = true) {
  const auth = authStorage.read();
  const headers = { Accept: "application/json", ...(options.body && !(options.body instanceof FormData) ? { "Content-Type": "application/json" } : {}), ...(options.headers || {}) };
  if (auth?.accessToken) headers.Authorization = `Bearer ${auth.accessToken}`;
  const response = await fetch(`${API_BASE_URL}${path}`, { ...options, headers });
  if (response.status === 401 && canRetry && auth?.refreshToken && path !== apiRoutes.refresh) {
    const refreshed = await request(apiRoutes.refresh, { method: "POST", body: JSON.stringify({ refreshToken: auth.refreshToken }) }, false).catch(() => null);
    if (refreshed?.data) { authStorage.write(refreshed.data); return request(path, options, false); }
    authStorage.clear();
  }
  const payload = await response.json().catch(() => null);
  if (!response.ok || payload?.success === false) throw new ApiError(payload?.message || "The request failed.", response.status, payload?.code);
  return payload;
}

export const httpClient = {
  get: (path) => request(path),
  post: (path, body) => request(path, { method: "POST", body: JSON.stringify(body) }),
  put: (path, body) => request(path, { method: "PUT", body: JSON.stringify(body) }),
  patch: (path, body) => request(path, { method: "PATCH", body: JSON.stringify(body) }),
  delete: (path) => request(path, { method: "DELETE" }),
  postForm: (path, body) => request(path, { method: "POST", body }),
};
