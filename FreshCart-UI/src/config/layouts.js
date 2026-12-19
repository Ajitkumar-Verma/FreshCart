import { routes } from "./routes";

const publicRoutes = [routes.signIn, routes.forgotPassword, routes.resetPassword, routes.verifyEmail];
const managementPrefixes = [routes.managedOrderPrefix, routes.managedProductPrefix];
const accountPrefixes = ["profile", "address", "wishlist"];

/** Chooses which layout wraps a route: public, account, management or storefront. */
export function layoutFor(route) {
  if (publicRoutes.includes(route)) return "public";
  if (
    route === routes.management ||
    route.startsWith("admin-") ||
    managementPrefixes.some((prefix) => route.startsWith(prefix))
  )
    return "management";
  if (
    route === routes.rewards ||
    route === routes.notifications ||
    route === routes.orders ||
    accountPrefixes.some((prefix) => route.startsWith(prefix)) ||
    route === routes.addresses
  )
    return "account";
  return "storefront";
}
