import { routes } from "./config/routes";
import { useAuth } from "./context/AuthContext";
import { directPurchase } from "./utils/directPurchase";
import { translate } from "./translations";
import { Button } from "./components/Button";
import { EmptyState } from "./components/EmptyState";
import { AddressActionPage } from "./pages/account/AddressActionPage";
import { AddressDetailsPage } from "./pages/account/AddressDetailsPage";
import { AddressEditorPage } from "./pages/account/AddressEditorPage";
import { AddressesPage } from "./pages/account/AddressesPage";
import { NotificationsPage } from "./pages/account/NotificationsPage";
import { ProfileEditPage } from "./pages/account/ProfileEditPage";
import { ProfilePage } from "./pages/account/ProfilePage";
import { ProfilePasswordPage } from "./pages/account/ProfilePasswordPage";
import { ProfilePicturePage } from "./pages/account/ProfilePicturePage";
import { ProfileSecurityPage } from "./pages/account/ProfileSecurityPage";
import { RewardsPage } from "./pages/account/RewardsPage";
import { WishlistAddProductPage } from "./pages/account/WishlistAddProductPage";
import { WishlistDetailsPage } from "./pages/account/WishlistDetailsPage";
import { WishlistEditorPage } from "./pages/account/WishlistEditorPage";
import { WishlistsPage } from "./pages/account/WishlistsPage";
import { CartPage } from "./pages/checkout/CartPage";
import { CheckoutPage } from "./pages/checkout/CheckoutPage";
import { ErrorPage } from "./pages/errors/ErrorPage";
import { ManagementPage } from "./pages/management/ManagementPage";
import { ProductManagementPage } from "./pages/management/ProductManagementPage";
import { InvoicePage } from "./pages/orders/InvoicePage";
import { ManagedOrderPage } from "./pages/orders/ManagedOrderPage";
import { OrderDetailsPage } from "./pages/orders/OrderDetailsPage";
import { OrderSummaryPage } from "./pages/orders/OrderSummaryPage";
import { OrdersPage } from "./pages/orders/OrdersPage";
import { AuthPage } from "./pages/public/AuthPage";
import { EmailVerificationPage } from "./pages/public/EmailVerificationPage";
import { HomePage } from "./pages/public/HomePage";
import { ForgotPasswordPage, ResetPasswordPage } from "./pages/public/PasswordPages";
import { CategoryProductsPage } from "./pages/storefront/CategoryProductsPage";
import { ProductDetailPage } from "./pages/storefront/ProductDetailPage";
import { ProductsPage } from "./pages/storefront/ProductsPage";
import { ShopsPage } from "./pages/storefront/ShopsPage";

const after = (route, prefix) => route.slice(prefix.length);

/** Resolves the current hash route to its page. Layouts are chosen by the caller. */
export function AppRoutes({
  route,
  navigate,
  search,
  onSearchChange,
  setSearch,
  directSelection,
  setDirectSelection,
  buyNow,
  renderSignIn,
  onSignedOut,
  notifications,
  failedRoute,
}) {
  const { isAuthenticated, roles } = useAuth();
  const protect = (content) => (isAuthenticated ? content : renderSignIn(route, true));
  const management = (initialTab) =>
    protect(<ManagementPage key={initialTab} roles={roles} initialTab={initialTab} onNavigate={navigate} />);
  const pages = {
    [routes.error]: <ErrorPage onRetry={() => navigate(failedRoute.current)} onHome={() => navigate(routes.home)} />,
    [routes.home]: <HomePage onNavigate={navigate} onBuyNow={buyNow} />,
    [routes.products]: (
      <ProductsPage onNavigate={navigate} onBuyNow={buyNow} searchTerm={search} onSearchChange={onSearchChange} />
    ),
    [routes.shops]: <ShopsPage onNavigate={navigate} />,
    [routes.wishlistCreate]: protect(<WishlistEditorPage onNavigate={navigate} />),
    [routes.wishlists]: protect(<WishlistsPage onNavigate={navigate} />),
    [routes.checkout]: protect(<CheckoutPage onNavigate={navigate} />),
    [routes.cart]: protect(<CartPage onNavigate={navigate} />),
    [routes.buyNow]: protect(
      directSelection ? (
        <CheckoutPage
          key={directSelection.variantId}
          onNavigate={navigate}
          directSelection={directSelection}
          onDirectQuantityChange={(quantity) => {
            const item = directPurchase.remember({ ...directSelection, quantity });
            if (item) setDirectSelection(item);
          }}
          onDirectComplete={() => directPurchase.clear()}
          onDirectCancel={() => {
            directPurchase.clear();
            setDirectSelection(null);
            navigate(routes.products);
          }}
        />
      ) : (
        <section className="section narrow">
          <EmptyState title={translate("checkout.chooseProduct")} icon="bag">
            <Button onClick={() => navigate(routes.products)}>{translate("home.browse")}</Button>
          </EmptyState>
        </section>
      ),
    ),
    [routes.orders]: protect(<OrdersPage roles={roles} onNavigate={navigate} />),
    [routes.addresses]: protect(
      <AddressesPage
        onNavigate={navigate}
        onContinueCheckout={() => navigate(directPurchase.read() ? routes.buyNow : routes.checkout)}
      />,
    ),
    [routes.verifyEmail]: <EmailVerificationPage onNavigate={navigate} />,
    [routes.rewards]: protect(<RewardsPage onNavigate={navigate} />),
    [routes.profile]: protect(<ProfilePage onNavigate={navigate} onSignedOut={onSignedOut} />),
    [routes.profileEdit]: protect(<ProfileEditPage onNavigate={navigate} />),
    [routes.profilePicture]: protect(<ProfilePicturePage key="upload" onNavigate={navigate} />),
    [routes.profilePictureRemove]: protect(<ProfilePicturePage key="remove" removing onNavigate={navigate} />),
    [routes.profilePassword]: protect(<ProfilePasswordPage onNavigate={navigate} onSignedOut={onSignedOut} />),
    [routes.profileEmail]: protect(<ProfileSecurityPage key="email" section="email" onNavigate={navigate} />),
    [routes.profileSessions]: protect(<ProfileSecurityPage key="sessions" section="sessions" onNavigate={navigate} />),
    [routes.addressCreate]: protect(<AddressEditorPage onNavigate={navigate} />),
    [routes.signIn]: renderSignIn(),
    [routes.forgotPassword]: <ForgotPasswordPage onNavigate={navigate} />,
    [routes.resetPassword]: <ResetPasswordPage onNavigate={navigate} onPasswordReset={onSignedOut} />,
    [routes.notifications]: protect(<NotificationsPage notifications={notifications} onNavigate={navigate} />),
    [routes.management]: management(""),
    [routes.adminUsers]: management("users"),
    [routes.adminRefunds]: management("refunds"),
    [routes.adminDisputes]: management("disputes"),
    [routes.adminReviews]: management("reviews"),
    [routes.adminProducts]: management("catalog"),
    [routes.adminCategories]: management("categories"),
    [routes.adminInventory]: management("inventory"),
    [routes.adminAudit]: management("audit"),
    [routes.adminEmails]: management("emails"),
    [routes.adminOrders]: management("customer-orders"),
    [routes.adminReports]: management("reports"),
    [routes.adminShops]: management("shops"),
    [routes.adminBranches]: management("branches"),
    [routes.adminTeam]: management("team"),
    [routes.adminReadiness]: management("readiness"),
    [routes.adminDeliveryZones]: management("zones"),
    [routes.adminDeliverySlots]: management("slots"),
    [routes.adminTax]: management("tax"),
    [routes.adminShopOrders]: management("shop-orders"),
    [routes.adminSupport]: management("support"),
    [routes.adminReturns]: management("returns"),
    [routes.adminLoyalty]: management("loyalty"),
    [routes.adminCoupons]: management("coupons"),
    [routes.adminReviewVisibility]: management("review-visibility"),
  };
  if (pages[route]) return pages[route];

  const id = (prefix) => after(route, prefix);
  if (route.startsWith(routes.managedOrderPrefix))
    return protect(<ManagedOrderPage key={route} orderId={id(routes.managedOrderPrefix)} roles={roles} onNavigate={navigate} />);
  if (route.startsWith(routes.addressDetailPrefix))
    return protect(<AddressDetailsPage key={route} addressId={id(routes.addressDetailPrefix)} onNavigate={navigate} />);
  if (route.startsWith(routes.addressEditPrefix))
    return protect(<AddressEditorPage key={route} addressId={id(routes.addressEditPrefix)} onNavigate={navigate} />);
  if (route.startsWith(routes.addressDeletePrefix))
    return protect(<AddressActionPage key={route} action="delete" addressId={id(routes.addressDeletePrefix)} onNavigate={navigate} />);
  if (route.startsWith(routes.addressDefaultPrefix))
    return protect(<AddressActionPage key={route} action="default" addressId={id(routes.addressDefaultPrefix)} onNavigate={navigate} />);
  if (route.startsWith(routes.wishlistDetailPrefix))
    return protect(<WishlistDetailsPage key={route} wishlistId={id(routes.wishlistDetailPrefix)} onNavigate={navigate} />);
  if (route.startsWith(routes.wishlistEditPrefix))
    return protect(<WishlistEditorPage key={route} wishlistId={id(routes.wishlistEditPrefix)} onNavigate={navigate} />);
  if (route.startsWith(routes.wishlistAddPrefix))
    return protect(<WishlistAddProductPage key={route} wishlistId={id(routes.wishlistAddPrefix)} onNavigate={navigate} />);
  if (route.startsWith(routes.managedProductPrefix)) {
    const [productId, section] = id(routes.managedProductPrefix).split(":");
    return protect(<ProductManagementPage key={productId} productId={productId} section={section || "overview"} onNavigate={navigate} />);
  }
  if (route.startsWith(routes.orderDetailPrefix))
    return protect(<OrderDetailsPage key={route} orderId={id(routes.orderDetailPrefix)} onNavigate={navigate} roles={roles} />);
  if (route.startsWith(routes.orderSummaryPrefix))
    return protect(<OrderSummaryPage key={route} orderId={id(routes.orderSummaryPrefix)} onNavigate={navigate} />);
  if (route.startsWith(routes.invoicePrefix))
    return protect(<InvoicePage key={route} orderId={id(routes.invoicePrefix)} onNavigate={navigate} />);
  if (route.startsWith(routes.productSearchPrefix))
    return (
      <ProductsPage
        initialSearch={search}
        searchTerm={search}
        onSearchChange={onSearchChange}
        onNavigate={navigate}
        onBuyNow={buyNow}
      />
    );
  if (route.startsWith(routes.shopProductsPrefix)) {
    const [shopId, encodedName = translate("nav.localShop")] = id(routes.shopProductsPrefix).split(":");
    let shopName = encodedName;
    try {
      shopName = decodeURIComponent(encodedName);
    } catch {
      /* Keep the route text readable if it was malformed. */
    }
    return (
      <ProductsPage
        key={route}
        initialShopId={shopId}
        initialShopName={shopName}
        searchTerm={search}
        onSearchChange={setSearch}
        onNavigate={navigate}
        onBuyNow={buyNow}
      />
    );
  }
  if (route.startsWith(routes.productPagePrefix))
    return <ProductDetailPage key={route} productId={id(routes.productPagePrefix)} onNavigate={navigate} onBuyNow={buyNow} />;
  if (route.startsWith(routes.categoryPagePrefix))
    return <CategoryProductsPage key={route} categoryId={id(routes.categoryPagePrefix)} onNavigate={navigate} onBuyNow={buyNow} />;
  return <HomePage onNavigate={navigate} onBuyNow={buyNow} />;
}
