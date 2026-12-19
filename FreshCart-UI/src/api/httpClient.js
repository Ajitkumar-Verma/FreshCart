import { API_BASE_URL, apiRoutes } from "../config/api";
import { ApiError } from "./ApiError";
import { signInFlow, signInMessages } from "../utils/signInFlow";

import { currentLanguage, translate } from "../translations";
import { toast } from "../utils/toast";
import { cartEvents } from "../utils/cartSelection";

const tokenKey = "freshcart.auth";
const authEvent = "freshcart:auth";
let refreshInFlight = null;

export const authStorage = {
  read: () => {
    try {
      return JSON.parse(localStorage.getItem(tokenKey) || "null");
    } catch {
      localStorage.removeItem(tokenKey);
      return null;
    }
  },
  write: (value) => {
    localStorage.setItem(tokenKey, JSON.stringify(value));
    window.dispatchEvent(new Event(authEvent));
  },
  clear: () => {
    localStorage.removeItem(tokenKey);
    window.dispatchEvent(new Event(authEvent));
  },
  subscribe: (listener) => {
    const changed = (event) => {
      if (event.type === authEvent || event.key === tokenKey)
        listener(authStorage.read());
    };
    window.addEventListener(authEvent, changed);
    window.addEventListener("storage", changed);
    return () => {
      window.removeEventListener(authEvent, changed);
      window.removeEventListener("storage", changed);
    };
  },
};

async function refreshSession(auth) {
  if (!refreshInFlight) {
    refreshInFlight = request(
      apiRoutes.refresh,
      {
        method: "POST",
        body: JSON.stringify({ refreshToken: auth.refreshToken }),
        anonymous: true,
      },
      false,
    )
      .then((result) => {
        if (authStorage.read()?.refreshToken === auth.refreshToken)
          authStorage.write(result.data);
        return result.data;
      })
      .catch(() => {
        if (authStorage.read()?.refreshToken === auth.refreshToken)
          authStorage.clear();
        return null;
      })
      .finally(() => {
        refreshInFlight = null;
      });
  }
  return refreshInFlight;
}

async function request(path, options = {}, canRetry = true) {
  const {
    anonymous = false,
    responseType = "json",
    requiresAuth = false,
    signInIntent,
    ...fetchOptions
  } = options;
  const auth = anonymous ? null : authStorage.read();
  if (requiresAuth && !auth?.accessToken) {
    signInFlow.request({
      ...signInIntent,
      message: signInIntent?.message || signInMessages.required,
    });
    throw new ApiError(signInMessages.required, 401, "sign_in_required");
  }
  const headers = {
    "Accept-Language": currentLanguage(),
    Accept: responseType === "blob" ? "application/pdf" : "application/json",
    ...(fetchOptions.body && !(fetchOptions.body instanceof FormData)
      ? { "Content-Type": "application/json" }
      : {}),
    ...(fetchOptions.headers || {}),
  };
  if (auth?.accessToken) headers.Authorization = `Bearer ${auth.accessToken}`;
  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...fetchOptions,
    headers,
  });
  if (response.status === 401 && !anonymous && canRetry) {
    const current = authStorage.read();
    if (current?.accessToken && current.accessToken !== auth?.accessToken)
      return request(path, options, false);
  }
  if (
    response.status === 401 &&
    canRetry &&
    auth?.refreshToken &&
    path !== apiRoutes.refresh
  ) {
    const current = authStorage.read();
    if (current?.accessToken !== auth.accessToken && current?.accessToken)
      return request(path, options, false);
    if (await refreshSession(auth)) return request(path, options, false);
  }
  if (response.status === 401 && !anonymous) {
    const current = authStorage.read();
    if (!current?.accessToken || current.accessToken === auth?.accessToken) {
      authStorage.clear();
      signInFlow.request({
        ...signInIntent,
        message: auth ? signInMessages.expired : signInMessages.required,
      });
    }
    throw new ApiError(signInMessages.expired, 401, "sign_in_required");
  }
  if (responseType === "csv" && response.ok) {
    if (!response.headers.get("content-type")?.includes("text/csv"))
      throw new ApiError(
        translate("error.csvInvalid"),
        response.status,
      );
    return response.blob();
  }
  if (responseType === "attachment" && response.ok) {
    const type = response.headers.get("content-type")?.split(";")[0];
    if (!["image/png", "image/jpeg", "application/pdf"].includes(type))
      throw new ApiError(
        translate("error.attachmentUnsupported"),
        response.status,
      );
    return response.blob();
  }
  if (responseType === "blob" && response.ok) {
    if (!response.headers.get("content-type")?.includes("application/pdf"))
      throw new ApiError(
        translate("error.pdfInvalid"),
        response.status,
      );
    return response.blob();
  }
  const payload = await response.json().catch(() => null);
  if (!response.ok || payload?.success === false)
    throw new ApiError(
      payload?.message || translate("error.requestFailed"),
      response.status,
      payload?.code,
      payload?.traceId,
      payload?.errors || {},
    );
  return payload;
}

async function call(path, options = {}) {
  const { suppressErrorToast = false, ...requestOptions } = options;
  try {
    const result = await request(path, requestOptions);
    if (
      requestOptions.method &&
      requestOptions.method !== "GET" &&
      (/^\/api\/cart(?:\/|$)/.test(path) ||
        /\/(checkout(?:\/direct)?|reorder)$/.test(path))
    )
      cartEvents.changed();
    return result;
  } catch (exception) {
    if (
      !suppressErrorToast &&
      exception.name !== "AbortError" &&
      exception.code !== "sign_in_required"
    )
      toast.error(exception.message || translate("error.connection"));
    throw exception;
  }
}

export const httpClient = {
  get: (path, options) => call(path, options),
  getAttachment: (path) => call(path, { responseType: "attachment" }),
  getBlob: (path) => call(path, { responseType: "blob" }),
  post: (path, body, options) =>
    call(path, { ...options, method: "POST", body: JSON.stringify(body) }),
  put: (path, body, options) =>
    call(path, { ...options, method: "PUT", body: JSON.stringify(body) }),
  patch: (path, body) =>
    call(path, { method: "PATCH", body: JSON.stringify(body) }),
  delete: (path, options) => call(path, { ...options, method: "DELETE" }),
  postForm: (path, body, options) =>
    call(path, { ...options, method: "POST", body }),
};
