import { routes } from "../config/routes";
import { translate } from "../translations";
import { purchaseIntentLifetimeMs } from "../config/commerce";
import { isGuid, normalizePurchaseSelection } from "./purchaseSelection";

const eventName = "freshcart:sign-in-required";
const intentKey = "freshcart.sign-in-intent";
const lifetimeMs = purchaseIntentLifetimeMs;
const authRoutes = [routes.signIn, routes.forgotPassword, routes.resetPassword];
let memoryIntent = null;

/** Sign-in prompts, translated when read so they follow the language chosen at that moment. */
export const signInMessages = {
  get required() {
    return translate("signin.required");
  },
  get direct() {
    return translate("signin.direct");
  },
  get cart() {
    return translate("signin.cart");
  },
  get expired() {
    return translate("signin.expired");
  },
};

function safeReturnRoute(value) {
  if (typeof value !== "string" || authRoutes.includes(value))
    return routes.home;
  if (
    [
      routes.productPagePrefix,
      routes.categoryPagePrefix,
      routes.orderDetailPrefix,
      routes.orderSummaryPrefix,
      routes.invoicePrefix,
      routes.wishlistDetailPrefix,
      routes.wishlistEditPrefix,
      routes.wishlistAddPrefix,
    ].some(
      (prefix) =>
        value.startsWith(prefix) && isGuid(value.slice(prefix.length)),
    )
  )
    return value;
  if (value.startsWith(routes.managedProductPrefix)) {
    const [productId, section] = value
      .slice(routes.managedProductPrefix.length)
      .split(":");
    if (
      isGuid(productId) &&
      (!section ||
        ["overview", "details", "variants", "tax", "images"].includes(section))
    )
      return value;
  }
  return Object.values(routes).includes(value) && !value.endsWith(":")
    ? value
    : routes.home;
}

export const signInFlow = {
  isAuthRoute: (route) => authRoutes.includes(route),
  remember: (intent) => {
    memoryIntent = {
      returnTo: safeReturnRoute(intent.returnTo),
      message:
        typeof intent.message === "string"
          ? intent.message
          : signInMessages.required,
      cartItem: normalizePurchaseSelection(intent.directItem)
        ? null
        : normalizePurchaseSelection(intent.cartItem),
      directItem: normalizePurchaseSelection(intent.directItem),
      createdAt: Date.now(),
    };
    try {
      sessionStorage.setItem(intentKey, JSON.stringify(memoryIntent));
    } catch {
      /* In-memory navigation still works when storage is unavailable. */
    }
    return memoryIntent;
  },
  read: () => {
    let intent = memoryIntent;
    try {
      intent =
        JSON.parse(sessionStorage.getItem(intentKey) || "null") || memoryIntent;
    } catch {
      /* Use the current tab's in-memory intent. */
    }
    if (
      !intent ||
      !Number.isFinite(intent.createdAt) ||
      Date.now() - intent.createdAt > lifetimeMs ||
      intent.createdAt > Date.now()
    )
      return null;
    return {
      ...intent,
      returnTo: safeReturnRoute(intent.returnTo),
      cartItem: normalizePurchaseSelection(intent.directItem)
        ? null
        : normalizePurchaseSelection(intent.cartItem),
      directItem: normalizePurchaseSelection(intent.directItem),
    };
  },
  clear: () => {
    memoryIntent = null;
    try {
      sessionStorage.removeItem(intentKey);
    } catch {
      /* Storage may be disabled. */
    }
  },
  consume: () => {
    const intent = signInFlow.read();
    signInFlow.clear();
    return intent;
  },
  request: (options = {}) => {
    const currentRoute = window.location?.hash?.slice(1) || routes.home;
    const previous = signInFlow.isAuthRoute(currentRoute)
      ? signInFlow.read()
      : null;
    const intent = signInFlow.remember({
      returnTo: previous?.returnTo || currentRoute,
      message: previous?.message || signInMessages.required,
      cartItem: previous?.cartItem,
      directItem: previous?.directItem,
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
