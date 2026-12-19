import { routes } from "../config/routes";
import { translate } from "../translations";
import { Icon } from "../components/Icon";

const items = [
  { key: routes.profile, icon: "user", label: "account.profile", match: (route) => route.startsWith("profile") && route !== routes.rewards },
  { key: routes.orders, icon: "package", label: "nav.orders", match: (route) => route === routes.orders },
  { key: routes.addresses, icon: "pin", label: "nav.addresses", match: (route) => route.startsWith("address") },
  { key: routes.wishlists, icon: "heart", label: "nav.wishlists", match: (route) => route.startsWith("wishlist") },
  { key: routes.rewards, icon: "gift", label: "account.rewards", match: (route) => route === routes.rewards },
  { key: routes.notifications, icon: "bell", label: "nav.notifications", match: (route) => route === routes.notifications },
];

export function AccountLayout({ route, onNavigate, children }) {
  return (
    <div className="account-layout">
      <nav className="account-layout__nav" aria-label={translate("account.navigation")}>
        {items.map((item) => {
          const active = item.match(route) || route === item.key;
          return (
            <button
              key={item.key}
              type="button"
              className={"account-layout__link" + (active ? " is-active" : "")}
              aria-current={active ? "page" : undefined}
              onClick={() => onNavigate(item.key)}
            >
              <Icon name={item.icon} size={18} />
              <span>{translate(item.label)}</span>
            </button>
          );
        })}
      </nav>
      <div className="account-layout__content">{children}</div>
    </div>
  );
}
