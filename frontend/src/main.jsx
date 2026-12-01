import React, { useMemo, useState } from "react";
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
import { ManagementPage } from "./pages/ManagementPage";
import "./style.css";

function App() {
  const [route, setRoute] = useState(routes.home);
  const [auth, setAuth] = useState(() => authStorage.read());
  const navigate = (nextRoute) => setRoute(nextRoute);
  const page = useMemo(() => ({
    [routes.home]: <HomePage onNavigate={navigate} />,
    [routes.products]: <ProductsPage onAddToCart={() => navigate(routes.cart)} />,
    [routes.shops]: <ShopsPage />,
    [routes.cart]: <CartPage onNavigate={navigate} />,
    [routes.orders]: <OrdersPage />,
    [routes.profile]: auth ? <ProfilePage onSignedOut={() => { setAuth(null); navigate(routes.home); }} /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.home); }} />,
    [routes.management]: auth ? <ManagementPage roles={auth.roles || []} /> : <AuthPage onAuthenticated={(value) => { setAuth(value); navigate(routes.home); }} />,
  }[route] || <HomePage onNavigate={navigate} />), [route, auth]);
  return <AppShell route={route} onNavigate={navigate} isAuthenticated={Boolean(auth)} roles={auth?.roles || []}>{page}</AppShell>;
}

function AuthPage({ onAuthenticated }) {
  const [isRegistering, setIsRegistering] = useState(false);
  const [form, setForm] = useState({ email: "", password: "", displayName: "", phoneNumber: "" });
  const [error, setError] = useState("");
  const submit = async (event) => { event.preventDefault(); try { const result = isRegistering ? await freshcartApi.register(form) : await freshcartApi.login({ email: form.email, password: form.password }); onAuthenticated(result.data); } catch (exception) { setError(exception.message); } };
  return <section className="section narrow"><p className="eyebrow">WELCOME TO FRESHCART</p><h1>{isRegistering ? "Create your account." : "Welcome back."}</h1><form className="form-card" onSubmit={submit}>{isRegistering && <label className="field"><span className="field__label">Display name</span><input className="input" required value={form.displayName} onChange={(event) => setForm({ ...form, displayName: event.target.value })} /></label>}<label className="field"><span className="field__label">Email</span><input className="input" type="email" required value={form.email} onChange={(event) => setForm({ ...form, email: event.target.value })} /></label><label className="field"><span className="field__label">Password</span><input className="input" type="password" required value={form.password} onChange={(event) => setForm({ ...form, password: event.target.value })} /></label>{isRegistering && <label className="field"><span className="field__label">Phone</span><input className="input" value={form.phoneNumber} onChange={(event) => setForm({ ...form, phoneNumber: event.target.value })} /></label>}{error && <p className="field__error">{error}</p>}<button className="button button--primary" type="submit">{isRegistering ? "Create account" : "Sign in"}</button></form><button className="text-button" onClick={() => setIsRegistering(!isRegistering)}>{isRegistering ? "Already have an account? Sign in" : "New here? Create an account"}</button></section>;
}

createRoot(document.getElementById("root")).render(<App />);
