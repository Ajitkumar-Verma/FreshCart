import React, { useEffect, useMemo, useState } from "react";
import { createRoot } from "react-dom/client";
import { authStorage, freshcartApi } from "./apis/freshcartApi";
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
import { AdminUsersPage, AdminRefundsPage, AdminDisputesPage, AdminReviewsPage, AdminProductsPage, AdminInventoryPage, AdminReportsPage } from "./pages/AdminPages";
import "./style.css";
import "./profile.css";
import "./admin.css";

class ErrorBoundary extends React.Component {
  state = { hasError: false };
  static getDerivedStateFromError() { return { hasError: true }; }
  render() { if (this.state.hasError) return <section className="section narrow"><p className="eyebrow">SOMETHING WENT WRONG</p><h1>We could not load this page.</h1><p className="muted">Please try again or return to the FreshCart home page.</p><button className="button button--primary" onClick={() => { window.history.pushState({ route: routes.home }, "", "#home"); window.location.reload(); }}>Go home</button></section>; return this.props.children; }
}

function App() {
  const [route, setRoute] = useState(() => window.location.hash.slice(1) || routes.home);
  const [auth, setAuth] = useState(() => authStorage.read());
  useEffect(() => { const onBack = () => setRoute(window.history.state?.route || routes.home); window.addEventListener("popstate", onBack); return () => window.removeEventListener("popstate", onBack); }, []);
  const navigate = (nextRoute) => { if (nextRoute === route) return; window.history.pushState({ route: nextRoute }, "", `#${nextRoute}`); setRoute(nextRoute); };
  const page = useMemo(() => {
    const pages = ({
    [routes.home]: <HomePage onNavigate={navigate} />,
    [routes.products]: <ProductsPage onAddToCart={() => navigate(routes.cart)} onNavigate={navigate} />,
    [routes.shops]: <ShopsPage />,
    [routes.cart]: <CartPage onNavigate={navigate} />,
    [routes.orders]: <OrdersPage roles={auth?.roles || []} />,
    [routes.addresses]: auth ? <AddressesPage /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.addresses); }} />,
    [routes.profile]: auth ? <ProfilePage onSignedOut={() => { setAuth(null); navigate(routes.home); }} /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.home); }} />,
    [routes.management]: auth ? <ManagementPage roles={auth.roles || []} /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.home); }} />,
    [routes.adminUsers]: auth ? <ManagementPage roles={auth.roles || []} initialTab="users" /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.adminUsers); }} />,
    [routes.adminRefunds]: auth ? <ManagementPage roles={auth.roles || []} initialTab="refunds" /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.adminRefunds); }} />,
    [routes.adminDisputes]: auth ? <ManagementPage roles={auth.roles || []} initialTab="disputes" /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.adminDisputes); }} />,
    [routes.adminReviews]: auth ? <ManagementPage roles={auth.roles || []} initialTab="reviews" /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.adminReviews); }} />,
    [routes.adminProducts]: auth ? <ManagementPage roles={auth.roles || []} initialTab="catalog" /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.adminProducts); }} />,
    [routes.adminCategories]: auth ? <ManagementPage roles={auth.roles || []} initialTab="categories" /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.adminCategories); }} />,
    [routes.adminInventory]: auth ? <ManagementPage roles={auth.roles || []} initialTab="inventory" /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.adminInventory); }} />,
    [routes.adminReports]: auth ? <AdminReportsPage /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.adminReports); }} />,
    [routes.adminAudit]: auth ? <ManagementPage roles={auth.roles || []} initialTab="audit" /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.adminAudit); }} />,
    })[route];
    if (pages) return pages;
    if (route.startsWith(routes.categoryPagePrefix)) return <CategoryProductsPage categoryId={route.slice(routes.categoryPagePrefix.length)} onAddToCart={() => navigate(routes.cart)} onNavigate={navigate} />;
    return <HomePage onNavigate={navigate} />;
  }, [route, auth]);
  return <AppShell route={route} onNavigate={navigate} isAuthenticated={Boolean(auth)} roles={auth?.roles || []} user={auth}>{page}</AppShell>;
}

function AuthPage({ onAuthenticated }) {
  const [isRegistering, setIsRegistering] = useState(false);
  const [form, setForm] = useState({ email: "", password: "", displayName: "", phoneNumber: "" });
  const [error, setError] = useState("");
  const submit = async (event) => { event.preventDefault(); try { const result = isRegistering ? await freshcartApi.register(form) : await freshcartApi.login({ email: form.email, password: form.password }); onAuthenticated(result.data); } catch (exception) { setError(exception.message); } };
  return <section className="section narrow"><p className="eyebrow">WELCOME TO FRESHCART</p><h1>{isRegistering ? "Create your account." : "Welcome back."}</h1><form className="form-card" onSubmit={submit}>{isRegistering && <label className="field"><span className="field__label">Display name</span><input className="input" required value={form.displayName} onChange={(event) => setForm({ ...form, displayName: event.target.value })} /></label>}<label className="field"><span className="field__label">Email</span><input className="input" type="email" required value={form.email} onChange={(event) => setForm({ ...form, email: event.target.value })} /></label><label className="field"><span className="field__label">Password</span><input className="input" type="password" required value={form.password} onChange={(event) => setForm({ ...form, password: event.target.value })} /></label>{isRegistering && <label className="field"><span className="field__label">Phone</span><input className="input" value={form.phoneNumber} onChange={(event) => setForm({ ...form, phoneNumber: event.target.value })} /></label>}{error && <p className="field__error">{error}</p>}<button className="button button--primary" type="submit">{isRegistering ? "Create account" : "Sign in"}</button></form><button className="text-button" onClick={() => setIsRegistering(!isRegistering)}>{isRegistering ? "Already have an account? Sign in" : "New here? Create an account"}</button></section>;
}

createRoot(document.getElementById("root")).render(<ErrorBoundary><App /></ErrorBoundary>);
