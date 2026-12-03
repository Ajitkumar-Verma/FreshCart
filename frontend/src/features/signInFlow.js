import { routes } from "../constants/routes";

const eventName = "freshcart:sign-in-required";
const intentKey = "freshcart.sign-in-intent";
const lifetimeMs = 15 * 60 * 1000;
const guid = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;
const authRoutes = [routes.signIn, routes.forgotPassword, routes.resetPassword];
let memoryIntent = null;

export const signInMessages = {
  required: "Please sign in to continue.",
  cart: "Please sign in to add this item to your cart. We’ll keep your selection while you sign in.",
  expired: "Your session has expired. Please sign in again to continue.",
};

function safeReturnRoute(value) {
  if (typeof value !== "string" || authRoutes.includes(value)) return routes.home;
  if ([routes.productPagePrefix, routes.categoryPagePrefix].some((prefix) => value.startsWith(prefix) && guid.test(value.slice(prefix.length)))) return value;
  return Object.values(routes).includes(value) && !value.endsWith(":") ? value : routes.home;
}

function safeCartItem(item) {
  if (!item || !guid.test(item.variantId) || !Number.isFinite(Number(item.quantity)) || Number(item.quantity) <= 0) return null;
  return { variantId: item.variantId, quantity: Number(item.quantity) };
}

export const signInFlow = {
  isAuthRoute: (route) => authRoutes.includes(route),
  remember: (intent) => {
    memoryIntent = {
      returnTo: safeReturnRoute(intent.returnTo),
      message: typeof intent.message === "string" ? intent.message : signInMessages.required,
      cartItem: safeCartItem(intent.cartItem),
      createdAt: Date.now(),
    };
    try { sessionStorage.setItem(intentKey, JSON.stringify(memoryIntent)); } catch { /* In-memory navigation still works when storage is unavailable. */ }
    return memoryIntent;
  },
  read: () => {
    let intent = memoryIntent;
    try { intent = JSON.parse(sessionStorage.getItem(intentKey) || "null") || memoryIntent; } catch { /* Use the current tab's in-memory intent. */ }
    if (!intent || !Number.isFinite(intent.createdAt) || Date.now() - intent.createdAt > lifetimeMs || intent.createdAt > Date.now()) return null;
    return { ...intent, returnTo: safeReturnRoute(intent.returnTo), cartItem: safeCartItem(intent.cartItem) };
  },
  clear: () => {
    memoryIntent = null;
    try { sessionStorage.removeItem(intentKey); } catch { /* Storage may be disabled. */ }
  },
  consume: () => {
    const intent = signInFlow.read();
    signInFlow.clear();
    return intent;
  },
  request: (options = {}) => {
    const currentRoute = window.location.hash.slice(1) || routes.home;
    const previous = signInFlow.isAuthRoute(currentRoute) ? signInFlow.read() : null;
    const intent = signInFlow.remember({
      returnTo: previous?.returnTo || currentRoute,
      message: previous?.message || signInMessages.required,
      cartItem: previous?.cartItem,
      ...options,
    });
    window.dispatchEvent(new CustomEvent(eventName, { detail: intent }));
  },
  subscribe: (listener) => {
    const handle = (event) => listener(event.detail);
    window.addEventListener(eventName, handle);
    return () => window.removeEventListener(eventName, handle);
  },
};
