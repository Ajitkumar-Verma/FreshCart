import { routes } from "../../constants/routes";

export function AppShell({ route, onNavigate, children, cartCount = 0, isAuthenticated = false, roles = [] }) {
  const link = (key, label) => <button className={`nav-link ${route === key ? "nav-link--active" : ""}`} onClick={() => onNavigate(key)}>{label}</button>;
  const isAdmin = roles.includes("PlatformAdmin");
  const isShopMember = roles.some((role) => ["ShopOwner", "ShopStaff", "ShopManager"].includes(role));
  const isCustomer = roles.length === 0 || roles.includes("Customer");
  return <div className="app-shell"><header className="topbar"><button className="brand" onClick={() => onNavigate(routes.home)}><span className="brand__mark">✦</span> FreshCart</button><nav className="nav">{(isCustomer || isAdmin || isShopMember) && link(routes.products, "Shop")}{(isCustomer || isAdmin || isShopMember) && link(routes.shops, "Local shops")}{(isCustomer || isAdmin || isShopMember) && link(routes.orders, "Orders")}{(isAdmin || isShopMember) && link(routes.management, isAdmin ? "Admin" : "Shop desk")}{link(routes.profile, isAuthenticated ? "Profile" : "Sign in")}{(isCustomer || isAdmin || isShopMember) && link(routes.cart, `Cart${cartCount ? ` (${cartCount})` : ""}`)}</nav></header><main className="page-container">{children}</main><footer className="footer"><span>FreshCart</span><span>Fresh produce from local shops</span><span>© 2026</span></footer></div>;
}
