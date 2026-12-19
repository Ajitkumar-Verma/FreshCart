import { useEffect, useState } from "react";
import { routes } from "../config/routes";
import { useAuth } from "../context/AuthContext";
import { translate } from "../translations";
import { Icon } from "../components/Icon";
import { LanguageSwitcher } from "../components/LanguageSwitcher";
import { ThemeToggle } from "../components/ThemeToggle";
import { AccountMenu } from "../components/navigation/AccountMenu";
import { BottomNav } from "../components/navigation/BottomNav";
import { HeaderSearch } from "../components/navigation/HeaderSearch";
import { MainNav } from "../components/navigation/MainNav";
import { NotificationMenu } from "../components/notifications/NotificationMenu";

export function StorefrontLayout({
  route,
  onNavigate,
  children,
  search = "",
  onSearchChange = () => {},
  cartCount = 0,
  unreadCount = 0,
  notifications,
}) {
  const { auth, isAuthenticated, isAdmin, isShopMember, signOut } = useAuth();
  const [navigationOpen, setNavigationOpen] = useState(false);

  useEffect(() => {
    setNavigationOpen(false);
  }, [route, isAuthenticated]);
  useEffect(() => {
    const escape = (event) => {
      if (event.key === "Escape") setNavigationOpen(false);
    };
    document.addEventListener("keydown", escape);
    return () => document.removeEventListener("keydown", escape);
  }, []);
  useEffect(() => {
    window.scrollTo?.({ top: 0 });
  }, [route]);

  return (
    <div className="app-shell">
      <a className="skip-link" href="#main-content">
        {translate("common.skipToContent")}
      </a>
      <header className="market-header">
        <div className="market-header__main">
          <button className="brand" type="button" aria-label={translate("nav.home")} onClick={() => onNavigate(routes.home)}>
            <span className="brand__mark">
              <Icon name="leaf" size={22} />
            </span>
            <span className="brand__text">
              FreshCart<small>{translate("nav.tagline")}</small>
            </span>
          </button>
          <HeaderSearch search={search} onSearchChange={onSearchChange} onNavigate={onNavigate} onOpen={() => setNavigationOpen(false)} />
          <div className="header-tools">
            <LanguageSwitcher />
            <ThemeToggle />
            <NotificationMenu
              route={route}
              isAuthenticated={isAuthenticated}
              notifications={notifications}
              unreadCount={unreadCount}
              onNavigate={onNavigate}
              onOpen={() => setNavigationOpen(false)}
            />
            <button
              type="button"
              className="icon-button header-cart"
              onClick={() => onNavigate(routes.cart)}
              aria-label={translate("nav.cartItems", { count: cartCount })}
            >
              <Icon name="cart" size={22} />
              {cartCount > 0 && <span className="count-badge">{cartCount > 99 ? "99+" : cartCount}</span>}
            </button>
            <AccountMenu
              route={route}
              user={auth}
              isAuthenticated={isAuthenticated}
              onNavigate={onNavigate}
              onSignOut={signOut}
            />
            <button
              type="button"
              className="icon-button mobile-nav-toggle"
              aria-label={translate("nav.menu")}
              aria-expanded={navigationOpen}
              aria-controls="market-navigation"
              onClick={() => setNavigationOpen((open) => !open)}
            >
              <Icon name={navigationOpen ? "close" : "menu"} size={22} />
            </button>
          </div>
        </div>
        <MainNav
          route={route}
          open={navigationOpen}
          isAuthenticated={isAuthenticated}
          isAdmin={isAdmin}
          isShopMember={isShopMember}
          onNavigate={onNavigate}
        />
      </header>
      <main className="page-container" id="main-content">
        {children}
      </main>
      <footer className="footer">
        <span className="footer__brand">
          <Icon name="leaf" size={18} /> FreshCart
        </span>
        <span>{translate("nav.footer")}</span>
        <span>© {new Date().getFullYear()}</span>
      </footer>
      <BottomNav route={route} cartCount={cartCount} isAuthenticated={isAuthenticated} onNavigate={onNavigate} />
    </div>
  );
}
