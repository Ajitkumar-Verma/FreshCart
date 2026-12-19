import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { Icon } from "../Icon";

export function BottomNav({ route, cartCount, isAuthenticated, onNavigate }) {
  const items = [
    { key: routes.home, icon: "home", label: translate("bottom.home"), active: route === routes.home },
    {
      key: routes.products,
      icon: "grid",
      label: translate("bottom.shop"),
      active: route === routes.products || route.startsWith(routes.productSearchPrefix) || route.startsWith(routes.categoryPagePrefix),
    },
    { key: routes.cart, icon: "cart", label: translate("nav.cart"), active: route === routes.cart || route === routes.checkout, badge: cartCount },
    { key: routes.orders, icon: "package", label: translate("nav.orders"), active: route === routes.orders || route.startsWith(routes.orderDetailPrefix) },
    {
      key: isAuthenticated ? routes.profile : routes.signIn,
      icon: "user",
      label: translate("bottom.you"),
      active: route.startsWith("profile") || route === routes.signIn,
    },
  ];
  return (
    <nav className="bottom-nav" aria-label={translate("bottom.label")}>
      {items.map((item) => (
        <button
          key={item.label}
          type="button"
          className={"bottom-nav__item" + (item.active ? " is-active" : "")}
          aria-current={item.active ? "page" : undefined}
          onClick={() => onNavigate(item.key)}
        >
          <span className="bottom-nav__icon">
            <Icon name={item.icon} size={22} />
            {item.badge > 0 && <b className="count-badge">{item.badge > 99 ? "99+" : item.badge}</b>}
          </span>
          <span>{item.label}</span>
        </button>
      ))}
    </nav>
  );
}
