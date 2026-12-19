import { useEffect, useRef, useState } from "react";
import { AppRoutes } from "./AppRoutes";
import { layoutFor } from "./config/layouts";
import { routes } from "./config/routes";
import { useAuth } from "./context/AuthContext";
import { useCartCount } from "./hooks/useCartCount";
import { useCatalogSearch } from "./hooks/useCatalogSearch";
import { useHashRoute } from "./hooks/useHashRoute";
import { useNotifications } from "./hooks/useNotifications";
import { AccountLayout } from "./layouts/AccountLayout";
import { ManagementLayout } from "./layouts/ManagementLayout";
import { PublicLayout } from "./layouts/PublicLayout";
import { StorefrontLayout } from "./layouts/StorefrontLayout";
import { AuthPage } from "./pages/public/AuthPage";
import { translate } from "./translations";
import { customerApi } from "./api/customerApi";
import { authStorage } from "./api/freshcartApi";
import { directPurchase } from "./utils/directPurchase";
import { signInFlow, signInMessages } from "./utils/signInFlow";
import { toast } from "./utils/toast";

export function App() {
  const { isAuthenticated, userId } = useAuth();
  const [directSelection, setDirectSelection] = useState(() => directPurchase.read());
  const [signInRequest, setSignInRequest] = useState(() => signInFlow.read());
  const completingSignIn = useRef(false);
  const failedRoute = useRef(routes.home);

  const { route, navigate, replace } = useHashRoute((next) => {
    if (next === routes.buyNow) setDirectSelection(directPurchase.read());
    if (!signInFlow.isAuthRoute(next)) {
      signInFlow.clear();
      setSignInRequest(null);
    }
  });
  const { search, setSearch, changeSearch } = useCatalogSearch(route, replace);
  const cartCount = useCartCount(isAuthenticated ? userId : null);
  const notifications = useNotifications(isAuthenticated ? userId : null);

  useEffect(
    () =>
      signInFlow.subscribe((intent) => {
        setSignInRequest(intent);
        navigate(routes.signIn);
      }),
    [navigate],
  );
  useEffect(() => {
    const onLoadFailed = () => {
      if (route === routes.error) return;
      failedRoute.current = route;
      navigate(routes.error);
    };
    window.addEventListener("freshcart:load-failed", onLoadFailed);
    return () => window.removeEventListener("freshcart:load-failed", onLoadFailed);
  }, [route, navigate]);

  const signedOut = (message = "") => {
    directPurchase.clear();
    setDirectSelection(null);
    signInFlow.clear();
    setSignInRequest(null);
    if (message) toast.show(message);
    authStorage.clear();
    navigate(routes.signIn);
  };
  const completeSignIn = async (fallback) => {
    if (completingSignIn.current) return;
    completingSignIn.current = true;
    // Consume before sending: reload, token refresh and repeated callbacks cannot replay the add.
    const intent = signInFlow.consume();
    setSignInRequest(null);
    try {
      if (intent?.directItem) setDirectSelection(directPurchase.remember(intent.directItem));
      if (!intent?.directItem && intent?.cartItem) {
        try {
          await customerApi.addCartItem(intent.cartItem.variantId, { quantity: intent.cartItem.quantity });
        } catch (exception) {
          if (exception.code === "sign_in_required") return;
          toast.show(translate("signin.itemNotAdded", { message: exception.message }));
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
      toast.show(translate("checkout.invalidQuantity"));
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
  const renderSignIn = (target = routes.home, required = false) => (
    <AuthPage
      message={signInRequest?.message || (required ? signInMessages.required : "")}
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

  const content = (
    <AppRoutes
      route={route}
      navigate={navigate}
      search={search}
      onSearchChange={changeSearch}
      setSearch={setSearch}
      directSelection={directSelection}
      setDirectSelection={setDirectSelection}
      buyNow={buyNow}
      renderSignIn={renderSignIn}
      onSignedOut={signedOut}
      notifications={notifications}
      failedRoute={failedRoute}
    />
  );
  const layout = layoutFor(route);
  if (layout === "public") return <PublicLayout onNavigate={navigate}>{content}</PublicLayout>;
  const inner =
    layout === "account" ? (
      <AccountLayout route={route} onNavigate={navigate}>
        {content}
      </AccountLayout>
    ) : layout === "management" ? (
      <ManagementLayout onNavigate={navigate}>{content}</ManagementLayout>
    ) : (
      content
    );
  return (
    <StorefrontLayout
      route={route}
      onNavigate={navigate}
      search={search}
      onSearchChange={changeSearch}
      cartCount={cartCount}
      unreadCount={notifications.unread}
      notifications={notifications}
    >
      {inner}
    </StorefrontLayout>
  );
}
