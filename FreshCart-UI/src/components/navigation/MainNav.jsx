import { routes } from "../../config/routes";
import { translate } from "../../translations";

export function MainNav({ route, open, isAuthenticated, isAdmin, isShopMember, onNavigate }) {
  const link = (key, label) => (
    <button
      type="button"
      className={"nav-link " + (route === key ? "nav-link--active" : "")}
      aria-current={route === key ? "page" : undefined}
      onClick={() => onNavigate(key)}
    >
      {label}
    </button>
  );
  return (
    <nav
      id="market-navigation"
      className={"market-nav" + (open ? " market-nav--open" : "")}
      aria-label={translate("nav.main")}
    >
      {link(routes.products, translate("nav.products"))}
      {link(routes.shops, translate("nav.shops"))}
      {isAuthenticated && link(routes.wishlists, translate("nav.saved"))}
      {link(routes.orders, translate("nav.support"))}
      {(isAdmin || isShopMember) &&
        link(routes.management, isAdmin ? translate("nav.admin") : translate("nav.desk"))}
      {isAdmin && (
        <>
          {link(routes.adminProducts, translate("nav.productManagement"))}
          {link(routes.adminInventory, translate("nav.inventory"))}
          {link(routes.adminUsers, translate("nav.users"))}
          {link(routes.adminReports, translate("nav.reports"))}
        </>
      )}
    </nav>
  );
}
