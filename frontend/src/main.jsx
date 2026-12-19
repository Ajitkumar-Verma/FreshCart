import React, { useEffect, useRef, useState } from "react";
import { createRoot } from "react-dom/client";
import { authStorage } from "./apis/freshcartApi";
import { customerApi } from "./apis/customerApi";
import { signInFlow, signInMessages } from "./features/signInFlow";
import { AppShell } from "./components/layout/AppShell";
import { routes } from "./constants/routes";
import { CheckoutPage } from "./pages/CheckoutPage";
import { directPurchase } from "./features/directPurchase";
import { CartPage } from "./pages/CartPage";
import { HomePage } from "./pages/HomePage";
import { ErrorPage } from "./pages/ErrorPage";
import { InvoicePage } from "./pages/InvoicePage";
import { OrderSummaryPage } from "./pages/OrderSummaryPage";
import { OrderDetailsPage } from "./pages/OrderDetailsPage";
import { OrdersPage } from "./pages/OrdersPage";
import { ProductsPage } from "./pages/ProductsPage";
import { EmailVerificationPage } from "./pages/EmailVerificationPage";
import { RewardsPage } from "./pages/RewardsPage";
import { ProfilePage } from "./pages/ProfilePage";
import { ManagedOrderPage } from "./pages/ManagedOrderPage";
import { ShopsPage } from "./pages/ShopsPage";
import { AddressesPage } from "./pages/AddressesPage";
import { AddressEditorPage } from "./pages/AddressEditorPage";
import { AddressDetailsPage } from "./pages/AddressDetailsPage";
import { AddressActionPage } from "./pages/AddressActionPage";
import { ProfileEditPage } from "./pages/ProfileEditPage";
import { ProfilePicturePage } from "./pages/ProfilePicturePage";
import { ProfilePasswordPage } from "./pages/ProfilePasswordPage";
import { ProfileSecurityPage } from "./pages/ProfileSecurityPage";
import { ManagementPage } from "./pages/ManagementPage";
import { CategoryProductsPage } from "./pages/CategoryProductsPage";
import { WishlistEditorPage } from "./pages/WishlistEditorPage";
import { WishlistDetailsPage } from "./pages/WishlistDetailsPage";
import { WishlistAddProductPage } from "./pages/WishlistAddProductPage";
import { ProductManagementPage } from "./pages/ProductManagementPage";
import { WishlistsPage } from "./pages/WishlistsPage";
import { ProductDetailPage } from "./pages/ProductDetailPage";
import { AuthPage } from "./pages/AuthPage";
import { ForgotPasswordPage, ResetPasswordPage } from "./pages/PasswordPages";
import { NotificationsPage } from "./pages/NotificationsPage";
import { useNotifications } from "./hooks/useNotifications";
import { ToastProvider } from "./components/ui/ToastProvider";
import { useCartCount } from "./hooks/useCartCount";
import { toast } from "./features/toast";
import "./commerce.css";
import "./style.css";
import "./profile.css";
import "./admin.css";
import "./marketplace.css";
import "./design-system.css";
import "./storefront.css";

class ErrorBoundary extends React.Component {
  state = { hasError: false };
  static getDerivedStateFromError() {
    return { hasError: true };
  }
  render() {
    if (this.state.hasError)
      return (
        <ErrorPage
          onRetry={() => window.location.reload()}
          onHome={() => {
            window.location.hash = routes.home;
            window.location.reload();
          }}
        />
      );
    return this.props.children;
  }
}

function readRoute() {
  const query = new URLSearchParams(window.location.search);
  if (query.has("verificationToken") && query.has("verifyEmail"))
    return routes.verifyEmail;
  if (query.has("token") && query.has("email")) return routes.resetPassword;
  return (
    window.location.hash.slice(1) ||
    (window.location.pathname.endsWith("/reset-password")
      ? routes.resetPassword
      : routes.home)
  );
}

function App() {
  const [route, setRoute] = useState(readRoute);
  const [catalogSearch, setCatalogSearch] = useState(() => {
    const currentRoute = readRoute();
    if (!currentRoute.startsWith(routes.productSearchPrefix)) return "";
    try {
      return decodeURIComponent(
        currentRoute.slice(routes.productSearchPrefix.length),
      );
    } catch {
      return "";
    }
  });
  const [auth, setAuth] = useState(() => authStorage.read());
  const [notice, setNotice] = useState("");
  const [directSelection, setDirectSelection] = useState(() =>
    directPurchase.read(),
  );
  const [signInRequest, setSignInRequest] = useState(() => signInFlow.read());
  const completingSignIn = useRef(false);
  const failedRoute = useRef(routes.home);
  const isAuthenticated = Boolean(auth?.accessToken);
  const cartCount = useCartCount(isAuthenticated ? auth.userId : null);
  useEffect(() => {
    if (notice) {
      toast.show(notice);
      setNotice("");
    }
  }, [notice]);
  const notifications = useNotifications(isAuthenticated ? auth.userId : null);
  useEffect(() => authStorage.subscribe(setAuth), []);
  useEffect(
    () =>
      signInFlow.subscribe((intent) => {
        setSignInRequest(intent);
        setNotice("");
        if (readRoute() !== routes.signIn)
          window.history.pushState(
            { route: routes.signIn },
            "",
            "#" + routes.signIn,
          );
        setRoute(routes.signIn);
      }),
    [],
  );
  useEffect(() => {
    const update = () => {
      const next = readRoute();
      if (next === routes.buyNow) setDirectSelection(directPurchase.read());
      if (!signInFlow.isAuthRoute(next)) {
        signInFlow.clear();
        setSignInRequest(null);
      }
      setRoute(next);
    };
    window.addEventListener("popstate", update);
    window.addEventListener("hashchange", update);
    return () => {
      window.removeEventListener("popstate", update);
      window.removeEventListener("hashchange", update);
    };
  }, []);
  useEffect(() => {
    if (route === routes.products) setCatalogSearch("");
    else if (route.startsWith(routes.shopProductsPrefix)) setCatalogSearch("");
    else if (route.startsWith(routes.productSearchPrefix)) {
      try {
        setCatalogSearch(
          decodeURIComponent(route.slice(routes.productSearchPrefix.length)),
        );
      } catch {
        setCatalogSearch("");
      }
    }
  }, [route]);
  const navigate = (next) => {
    if (next === route) return;
    if (next === routes.buyNow) setDirectSelection(directPurchase.read());
    if (!signInFlow.isAuthRoute(next)) {
      signInFlow.clear();
      setSignInRequest(null);
    }
    window.history.pushState({ route: next }, "", "#" + next);
    setRoute(next);
  };
  useEffect(() => {
    const onLoadFailed = () => {
      if (route === routes.error) return;
      failedRoute.current = route;
      navigate(routes.error);
    };
    window.addEventListener("freshcart:load-failed", onLoadFailed);
    return () => window.removeEventListener("freshcart:load-failed", onLoadFailed);
  }, [route]);

  const changeCatalogSearch = (value) => {
    setCatalogSearch(value);
    if (
      route === routes.products ||
      route.startsWith(routes.productSearchPrefix)
    ) {
      const next = value.trim()
        ? routes.productSearchPrefix + encodeURIComponent(value.trim())
        : routes.products;
      if (next !== route) {
        window.history.replaceState({ route: next }, "", "#" + next);
        setRoute(next);
      }
    }
  };
  const signedOut = (message = "") => {
    directPurchase.clear();
    setDirectSelection(null);
    signInFlow.clear();
    setSignInRequest(null);
    setNotice(message);
    authStorage.clear();
    navigate(routes.signIn);
  };
  const completeSignIn = async (fallback) => {
    if (completingSignIn.current) return;
    completingSignIn.current = true;
    // Consume before sending: reload, token refresh and repeated callbacks cannot replay the add.
    const intent = signInFlow.consume();
    setSignInRequest(null);
    setNotice("");
    try {
      if (intent?.directItem)
        setDirectSelection(directPurchase.remember(intent.directItem));
      if (!intent?.directItem && intent?.cartItem) {
        try {
          await customerApi.addCartItem(intent.cartItem.variantId, {
            quantity: intent.cartItem.quantity,
          });
        } catch (exception) {
          if (exception.code === "sign_in_required") return;
          setNotice(
            `You’re signed in, but the item could not be added. ${exception.message}`,
          );
        }
      }
      navigate(intent?.returnTo || fallback);
    } finally {
      completingSignIn.current = false;
    }
  };
  const buyNow = (variantId, quantity = 1) => {
    const item = directPurchase.remember({ variantId, quantity });
    if (!item) {
      setNotice("Choose a valid product quantity to continue.");
      return;
    }
    setDirectSelection(item);
    if (!authStorage.read()?.accessToken) {
      signInFlow.request({
        returnTo: routes.buyNow,
        message: signInMessages.direct,
        cartItem: null,
        directItem: item,
      });
    } else navigate(routes.buyNow);
  };
  const signIn = (target = routes.home, required = false) => (
    <AuthPage
      message={
        signInRequest?.message || (required ? signInMessages.required : "")
      }
      onNavigate={(next) => {
        if (signInFlow.isAuthRoute(next) && !signInFlow.read()) {
          setSignInRequest(
            signInFlow.remember({
              returnTo: target,
              message: required ? signInMessages.required : "",
            }),
          );
        }
        navigate(next);
      }}
      onAuthenticated={() => completeSignIn(target)}
    />
  );
  const protect = (content) =>
    isAuthenticated ? content : signIn(route, true);
  const management = (initialTab) =>
    protect(
      <ManagementPage
        key={initialTab}
        roles={auth?.roles || []}
        initialTab={initialTab}
        onNavigate={navigate}
      />,
    );
  const pages = {
    [routes.error]: <ErrorPage onRetry={() => navigate(failedRoute.current)} onHome={() => navigate(routes.home)} />,
    [routes.home]: <HomePage onNavigate={navigate} onBuyNow={buyNow} />,
    [routes.products]: (
      <ProductsPage
        onNavigate={navigate}
        onBuyNow={buyNow}
        searchTerm={catalogSearch}
        onSearchChange={changeCatalogSearch}
      />
    ),
    [routes.shops]: <ShopsPage onNavigate={navigate} />,
    [routes.wishlistCreate]: protect(
      <WishlistEditorPage onNavigate={navigate} />,
    ),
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
            const item = directPurchase.remember({
              ...directSelection,
              quantity,
            });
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
          <h1>Choose a product to buy now.</h1>
          <button
            className="button button--primary"
            onClick={() => navigate(routes.products)}
          >
            Browse products
          </button>
        </section>
      ),
    ),
    [routes.orders]: protect(
      <OrdersPage roles={auth?.roles || []} onNavigate={navigate} />,
    ),
    [routes.addresses]: protect(
      <AddressesPage
        onNavigate={navigate}
        onContinueCheckout={() =>
          navigate(directPurchase.read() ? routes.buyNow : routes.checkout)
        }
      />,
    ),
    [routes.verifyEmail]: <EmailVerificationPage onNavigate={navigate} />,
    [routes.rewards]: protect(<RewardsPage onNavigate={navigate} />),
    [routes.profile]: protect(
      <ProfilePage onNavigate={navigate} onSignedOut={signedOut} />,
    ),
    [routes.profileEdit]: protect(<ProfileEditPage onNavigate={navigate} />),
    [routes.profilePicture]: protect(
      <ProfilePicturePage key="upload" onNavigate={navigate} />,
    ),
    [routes.profilePictureRemove]: protect(
      <ProfilePicturePage key="remove" removing onNavigate={navigate} />,
    ),
    [routes.profilePassword]: protect(
      <ProfilePasswordPage onNavigate={navigate} onSignedOut={signedOut} />,
    ),
    [routes.profileEmail]: protect(
      <ProfileSecurityPage key="email" section="email" onNavigate={navigate} />,
    ),
    [routes.profileSessions]: protect(
      <ProfileSecurityPage
        key="sessions"
        section="sessions"
        onNavigate={navigate}
      />,
    ),
    [routes.addressCreate]: protect(
      <AddressEditorPage onNavigate={navigate} />,
    ),
    [routes.signIn]: signIn(),
    [routes.forgotPassword]: <ForgotPasswordPage onNavigate={navigate} />,
    [routes.resetPassword]: (
      <ResetPasswordPage onNavigate={navigate} onPasswordReset={signedOut} />
    ),
    [routes.notifications]: protect(
      <NotificationsPage notifications={notifications} onNavigate={navigate} />,
    ),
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
  };
  const page =
    pages[route] ||
    (route.startsWith(routes.managedOrderPrefix) ? (
      protect(
        <ManagedOrderPage
          key={route}
          orderId={route.slice(routes.managedOrderPrefix.length)}
          roles={auth?.roles || []}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.addressDetailPrefix) ? (
      protect(
        <AddressDetailsPage
          key={route}
          addressId={route.slice(routes.addressDetailPrefix.length)}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.addressEditPrefix) ? (
      protect(
        <AddressEditorPage
          key={route}
          addressId={route.slice(routes.addressEditPrefix.length)}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.addressDeletePrefix) ? (
      protect(
        <AddressActionPage
          key={route}
          action="delete"
          addressId={route.slice(routes.addressDeletePrefix.length)}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.addressDefaultPrefix) ? (
      protect(
        <AddressActionPage
          key={route}
          action="default"
          addressId={route.slice(routes.addressDefaultPrefix.length)}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.wishlistDetailPrefix) ? (
      protect(
        <WishlistDetailsPage
          key={route}
          wishlistId={route.slice(routes.wishlistDetailPrefix.length)}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.wishlistEditPrefix) ? (
      protect(
        <WishlistEditorPage
          key={route}
          wishlistId={route.slice(routes.wishlistEditPrefix.length)}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.wishlistAddPrefix) ? (
      protect(
        <WishlistAddProductPage
          key={route}
          wishlistId={route.slice(routes.wishlistAddPrefix.length)}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.managedProductPrefix) ? (
      protect(
        <ProductManagementPage
          key={route.slice(routes.managedProductPrefix.length).split(":")[0]}
          productId={
            route.slice(routes.managedProductPrefix.length).split(":")[0]
          }
          section={
            route.slice(routes.managedProductPrefix.length).split(":")[1] ||
            "overview"
          }
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.orderDetailPrefix) ? (
      protect(
        <OrderDetailsPage
          key={route}
          orderId={route.slice(routes.orderDetailPrefix.length)}
          onNavigate={navigate}
          roles={auth?.roles || []}
        />,
      )
    ) : route.startsWith(routes.orderSummaryPrefix) ? (
      protect(
        <OrderSummaryPage
          key={route}
          orderId={route.slice(routes.orderSummaryPrefix.length)}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.invoicePrefix) ? (
      protect(
        <InvoicePage
          key={route}
          orderId={route.slice(routes.invoicePrefix.length)}
          onNavigate={navigate}
        />,
      )
    ) : route.startsWith(routes.productSearchPrefix) ? (
      <ProductsPage
        initialSearch={catalogSearch}
        searchTerm={catalogSearch}
        onSearchChange={changeCatalogSearch}
        onNavigate={navigate}
        onBuyNow={buyNow}
      />
    ) : route.startsWith(routes.shopProductsPrefix) ? (
      (() => {
        const [shopId, encodedName = "Local shop"] = route
          .slice(routes.shopProductsPrefix.length)
          .split(":");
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
            searchTerm={catalogSearch}
            onSearchChange={setCatalogSearch}
            onNavigate={navigate}
            onBuyNow={buyNow}
          />
        );
      })()
    ) : route.startsWith(routes.productPagePrefix) ? (
      <ProductDetailPage
        key={route}
        productId={route.slice(routes.productPagePrefix.length)}
        onNavigate={navigate}
        onBuyNow={buyNow}
      />
    ) : route.startsWith(routes.categoryPagePrefix) ? (
      <CategoryProductsPage
        key={route}
        categoryId={route.slice(routes.categoryPagePrefix.length)}
        onNavigate={navigate}
        onBuyNow={buyNow}
      />
    ) : (
      <HomePage onNavigate={navigate} onBuyNow={buyNow} />
    ));
  return (
    <AppShell
      route={route}
      onNavigate={navigate}
      search={catalogSearch}
      onSearchChange={changeCatalogSearch}
      isAuthenticated={isAuthenticated}
      roles={auth?.roles || []}
      user={auth}
      cartCount={cartCount}
      unreadCount={notifications.unread}
      notifications={notifications}
    >
      {notice && (
        <div className="app-notice" role="status">
          {notice}
          <button className="text-button" onClick={() => setNotice("")}>
            Dismiss
          </button>
        </div>
      )}
      {page}
    </AppShell>
  );
}

createRoot(document.getElementById("root")).render(
  <ErrorBoundary>
    <ToastProvider>
      <App />
    </ToastProvider>
  </ErrorBoundary>,
);
