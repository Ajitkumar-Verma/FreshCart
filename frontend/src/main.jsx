import React, { useEffect, useState } from "react";
import { createRoot } from "react-dom/client";
import { authStorage } from "./apis/freshcartApi";
import { AppShell } from "./components/layout/AppShell";
import { routes } from "./constants/routes";
import { CartPage } from "./pages/CartPage";
import { HomePage } from "./pages/HomePage";
import { OrdersPage } from "./pages/OrdersPage";
import { ProductsPage } from "./pages/ProductsPage";
import { ProfilePage } from "./pages/ProfilePage";
import { ShopsPage } from "./pages/ShopsPage";
import { AddressesPage } from "./pages/AddressesPage";
import { ManagementPage } from "./pages/ManagementPage";
import { CategoryProductsPage } from "./pages/CategoryProductsPage";
import { WishlistsPage } from "./pages/WishlistsPage";
import { ProductDetailPage } from "./pages/ProductDetailPage";
import { AuthPage } from "./pages/AuthPage";
import { ForgotPasswordPage, ResetPasswordPage } from "./pages/PasswordPages";
import { NotificationsPage } from "./pages/NotificationsPage";
import { useNotifications } from "./hooks/useNotifications";
import "./commerce.css";
import "./style.css";
import "./profile.css";
import "./admin.css";

class ErrorBoundary extends React.Component {
  state = { hasError: false };
  static getDerivedStateFromError() { return { hasError: true }; }
  render() { if (this.state.hasError) return <section className="section narrow"><p className="eyebrow">SOMETHING WENT WRONG</p><h1>We could not load this page.</h1><p className="muted">Please try again or return to the FreshCart home page.</p><button className="button button--primary" onClick={() => { window.history.pushState({ route: routes.home }, "", "#home"); window.location.reload(); }}>Go home</button></section>; return this.props.children; }
}

function readRoute() {
  const query = new URLSearchParams(window.location.search);
  if (query.has("token") && query.has("email")) return routes.resetPassword;
  return window.location.hash.slice(1) || (window.location.pathname.endsWith("/reset-password") ? routes.resetPassword : routes.home);
}

function App() {
  const [route, setRoute] = useState(readRoute);
  const [auth, setAuth] = useState(() => authStorage.read());
  const [notice, setNotice] = useState("");
  const notifications = useNotifications(auth?.userId);
  useEffect(() => authStorage.subscribe(setAuth), []);
  useEffect(() => {
    const update = () => setRoute(readRoute());
    window.addEventListener("popstate", update);
    window.addEventListener("hashchange", update);
    return () => { window.removeEventListener("popstate", update); window.removeEventListener("hashchange", update); };
  }, []);
  const navigate = (next) => {
    if (next === route) return;
    window.history.pushState({ route: next }, "", "#" + next);
    setRoute(next);
  };
  const signedOut = (message = "") => { setNotice(message); authStorage.clear(); navigate(routes.signIn); };
  const signIn = (target = routes.home) => <AuthPage onNavigate={navigate} onAuthenticated={() => { setNotice(""); navigate(target); }} />;
  const protect = (content) => auth ? content : signIn(route);
  const management = (initialTab) => protect(<ManagementPage key={initialTab} roles={auth?.roles || []} initialTab={initialTab} />);
  const pages = {
    [routes.home]: <HomePage onNavigate={navigate} />,
    [routes.products]: <ProductsPage onNavigate={navigate} />,
    [routes.shops]: <ShopsPage />,
    [routes.wishlists]: protect(<WishlistsPage onNavigate={navigate} />),
    [routes.cart]: protect(<CartPage onNavigate={navigate} />),
    [routes.orders]: protect(<OrdersPage roles={auth?.roles || []} />),
    [routes.addresses]: protect(<AddressesPage />),
    [routes.profile]: protect(<ProfilePage onSignedOut={signedOut} />),
    [routes.signIn]: signIn(),
    [routes.forgotPassword]: <ForgotPasswordPage onNavigate={navigate} />,
    [routes.resetPassword]: <ResetPasswordPage onNavigate={navigate} onPasswordReset={signedOut} />,
    [routes.notifications]: protect(<NotificationsPage notifications={notifications} onNavigate={navigate} />),
    [routes.management]: management(""),
    [routes.adminUsers]: management("users"), [routes.adminRefunds]: management("refunds"),
    [routes.adminDisputes]: management("disputes"), [routes.adminReviews]: management("reviews"),
    [routes.adminProducts]: management("catalog"), [routes.adminCategories]: management("categories"),
    [routes.adminInventory]: management("inventory"), [routes.adminAudit]: management("audit"),
    [routes.adminEmails]: management("emails"), [routes.adminOrders]: management("customer-orders"),
    [routes.adminReports]: management("reports"),
  };
  const page = pages[route] || (route.startsWith(routes.productPagePrefix) ? <ProductDetailPage key={route} productId={route.slice(routes.productPagePrefix.length)} onNavigate={navigate} /> : route.startsWith(routes.categoryPagePrefix)
    ? <CategoryProductsPage categoryId={route.slice(routes.categoryPagePrefix.length)} onNavigate={navigate} />
    : <HomePage onNavigate={navigate} />);
  return <AppShell route={route} onNavigate={navigate} isAuthenticated={Boolean(auth)} roles={auth?.roles || []} user={auth} unreadCount={notifications.unread}>
    {notice && <div className="app-notice" role="status">{notice}<button className="text-button" onClick={() => setNotice("")}>Dismiss</button></div>}{page}
  </AppShell>;
}

createRoot(document.getElementById("root")).render(<ErrorBoundary><App /></ErrorBoundary>);
