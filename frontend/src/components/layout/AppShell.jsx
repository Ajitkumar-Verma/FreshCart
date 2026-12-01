import { routes } from "../../constants/routes";

export function AppShell({ route, onNavigate, children, cartCount = 0, isAuthenticated = false }) {
  const link = (key, label) => <button className={`nav-link ${route === key ? "nav-link--active" : ""}`} onClick={() => onNavigate(key)}>{label}</button>;
  return <div className="app-shell"><header className="topbar"><button className="brand" onClick={() => onNavigate(routes.home)}><span className="brand__mark">✦</span> FreshCart</button><nav className="nav">{link(routes.products, "Shop")}{link(routes.shops, "Local shops")}{link(routes.orders, "Orders")}{link(routes.profile, isAuthenticated ? "Profile" : "Sign in")}{link(routes.cart, `Cart${cartCount ? ` (${cartCount})` : ""}`)}</nav></header><main className="page-container">{children}</main><footer className="footer"><span>FreshCart</span><span>Fresh produce from shops near you</span><span>© 2026</span></footer></div>;
}
