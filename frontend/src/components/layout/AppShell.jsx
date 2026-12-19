import { useEffect, useRef, useState } from "react";
import { routes } from "../../constants/routes";
import { authStorage } from "../../apis/httpClient";
import { allApi } from "../../apis/allApi";
import { toast } from "../../features/toast";
import { dateTime } from "../../utils/format";
import { Icon } from "../ui/Icon";
import { HeaderAccountAvatar } from "../account/HeaderAccountAvatar";
import { translate } from "../../translations";

export function AppShell({
  route,
  onNavigate,
  children,
  search = "",
  onSearchChange = () => {},
  cartCount = 0,
  isAuthenticated = false,
  roles = [],
  user = null,
  unreadCount = 0,
  notifications,
}) {
  const accountMenu = useRef(null);
  const notificationMenu = useRef(null);
  const searchArea = useRef(null);
  const [navigationOpen, setNavigationOpen] = useState(false);
  const [notificationOpen, setNotificationOpen] = useState(false);
  const [notificationBusy, setNotificationBusy] = useState(false);
  const [searchOpen, setSearchOpen] = useState(false);
  const [suggestions, setSuggestions] = useState([]);
  const [suggestionsLoading, setSuggestionsLoading] = useState(false);
  const routeContext = route.startsWith(routes.productSearchPrefix)
    ? routes.products
    : route;

  useEffect(() => {
    accountMenu.current?.removeAttribute("open");
    setNotificationOpen(false);
    setSearchOpen(false);
    setNavigationOpen(false);
  }, [routeContext, isAuthenticated]);
  useEffect(() => {
    const outside = (event) => {
      if (!accountMenu.current?.contains(event.target))
        accountMenu.current?.removeAttribute("open");
      if (!notificationMenu.current?.contains(event.target))
        setNotificationOpen(false);
      if (!searchArea.current?.contains(event.target)) setSearchOpen(false);
    };
    const escape = (event) => {
      if (event.key === "Escape") {
        accountMenu.current?.removeAttribute("open");
        setNotificationOpen(false);
        setSearchOpen(false);
        setNavigationOpen(false);
      }
    };
    document.addEventListener("pointerdown", outside);
    document.addEventListener("keydown", escape);
    return () => {
      document.removeEventListener("pointerdown", outside);
      document.removeEventListener("keydown", escape);
    };
  }, []);
  useEffect(() => {
    const query = search.trim();
    if (!query) {
      setSuggestions([]);
      setSuggestionsLoading(false);
      return undefined;
    }
    let active = true;
    setSuggestionsLoading(true);
    const timer = setTimeout(() => {
      allApi.browse
        .products({ query, page: 1, pageSize: 5 })
        .then((result) => {
          if (active) setSuggestions(result.data.items || []);
        })
        .catch(() => {
          if (active) setSuggestions([]);
        })
        .finally(() => {
          if (active) setSuggestionsLoading(false);
        });
    }, 220);
    return () => {
      active = false;
      clearTimeout(timer);
    };
  }, [search]);

  const isAdmin = roles.includes("PlatformAdmin"),
    isShopMember = roles.some((role) =>
      ["ShopOwner", "ShopStaff", "ShopManager"].includes(role),
    );
  const link = (key, label) => (
    <button
      className={"nav-link " + (route === key ? "nav-link--active" : "")}
      aria-current={route === key ? "page" : undefined}
      onClick={() => {
        setNavigationOpen(false);
        onNavigate(key);
      }}
    >
      {label}
    </button>
  );
  const goToSearch = () => {
    setSearchOpen(false);
    onNavigate(
      search.trim()
        ? routes.productSearchPrefix + encodeURIComponent(search.trim())
        : routes.products,
    );
  };
  const openSuggestion = (product) => {
    setSearchOpen(false);
    onNavigate(routes.productPagePrefix + product.productId);
  };
  const openNotification = async (item) => {
    try {
      if (!item.readAt) await notifications.markRead(item.id);
      setNotificationOpen(false);
      onNavigate(
        item.productId
          ? routes.productPagePrefix + item.productId
          : routes.orders,
      );
    } catch (exception) {
      toast.error(exception.message);
    }
  };
  const markAllNotificationsRead = async () => {
    const unread = (notifications?.items || []).filter((item) => !item.readAt);
    if (!unread.length) return;
    setNotificationBusy(true);
    try {
      await Promise.all(unread.map((item) => notifications.markRead(item.id)));
    } catch (exception) {
      toast.error(exception.message);
    } finally {
      setNotificationBusy(false);
    }
  };

  return (
    <div className="app-shell">
      <header className="market-header">
        <div className="market-header__main">
          <button className="brand" aria-label={translate("nav.home")} onClick={() => onNavigate(routes.home)}>
            <span className="brand__mark"><Icon name="leaf" size={24} /></span>
            <span>FreshCart<small>{translate("nav.tagline")}</small></span>
          </button>
          <div className="header-search-area" ref={searchArea}>
            <form
              className="header-search"
              role="search"
              onSubmit={(event) => {
                event.preventDefault();
                goToSearch();
              }}
            >
              <label className="sr-only" htmlFor="market-search">
                {translate("nav.search")}
              </label>
              <input
                id="market-search"
                type="search"
                maxLength={160}
                value={search}
                placeholder={translate("nav.searchPlaceholder")}
                autoComplete="off"
                aria-autocomplete="list"
                aria-expanded={searchOpen && Boolean(search.trim())}
                aria-controls="market-search-suggestions"
                onFocus={() => {
                  setSearchOpen(true);
                  setNotificationOpen(false);
                }}
                onChange={(event) => {
                  onSearchChange(event.target.value);
                  setSearchOpen(true);
                }}
              />
              <button type="submit" aria-label={translate("nav.search")}>
                <Icon name="search" />
              </button>
            </form>
            {searchOpen && search.trim() && (
              <div
                className="header-search-suggestions"
                id="market-search-suggestions"
                role="listbox"
                aria-label={translate("nav.suggestions")}
              >
                {suggestionsLoading && (
                  <p className="header-search-suggestions__status">
                    {translate("nav.searching")}
                  </p>
                )}
                {!suggestionsLoading &&
                  suggestions.map((product) => (
                    <button
                      key={product.productVariantId || product.productId}
                      type="button"
                      role="option"
                      aria-selected="false"
                      onClick={() => openSuggestion(product)}
                    >
                      <span className="header-search-suggestions__name">
                        {product.name}
                      </span>
                      <span className="header-search-suggestions__meta">
                        {product.shopName || translate("nav.localShop")}
                      </span>
                    </button>
                  ))}
                {!suggestionsLoading && !suggestions.length && (
                  <p className="header-search-suggestions__status">
                    {translate("nav.noMatches")}
                  </p>
                )}
                <button
                  className="header-search-suggestions__all"
                  type="button"
                  onClick={goToSearch}
                >
                  {translate("nav.results", { value: search.trim() })}
                </button>
              </div>
            )}
          </div>
          <div className="header-tools">
            <details ref={accountMenu} className="account-dropdown">
              <summary aria-label={translate("nav.account")}>
                <span className="account-menu-icon"><Icon name="user" size={23} /></span>
                {isAuthenticated && <HeaderAccountAvatar key={user?.userId} />}
                <small>
                  {translate("nav.hello")}{" "}
                  {isAuthenticated
                    ? user?.displayName?.split(" ")[0] || translate("nav.there")
                    : translate("nav.signIn")}
                </small>
                <strong>
                  {translate("nav.accountTitle")} <Icon name="chevron" size={14} />
                </strong>
              </summary>
              <div className="account-dropdown__menu">
                {isAuthenticated ? (
                  <>
                    <button onClick={() => onNavigate(routes.profile)}>
                      {translate("nav.profile")}
                    </button>
                    <button onClick={() => onNavigate(routes.addresses)}>
                      {translate("nav.addresses")}
                    </button>
                    <button onClick={() => onNavigate(routes.wishlists)}>
                      {translate("nav.wishlists")}
                    </button>
                    <button
                      onClick={() => {
                        authStorage.clear();
                        onNavigate(routes.signIn);
                      }}
                    >
                      {translate("nav.signOut")}
                    </button>
                  </>
                ) : (
                  <button onClick={() => onNavigate(routes.signIn)}>
                    {translate("nav.createAccount")}
                  </button>
                )}
              </div>
            </details>
            <button
              className="header-orders"
              onClick={() => onNavigate(routes.orders)}
            >
              <small>{translate("nav.purchases")}</small>
              <strong>{translate("nav.orders")}</strong>
            </button>
            <div className="header-notifications" ref={notificationMenu}>
              <button
                className="header-icon"
                type="button"
                aria-expanded={notificationOpen}
                aria-controls="header-notification-panel"
                onClick={() => {
                  if (!isAuthenticated) {
                    onNavigate(routes.notifications);
                    return;
                  }
                  setNotificationOpen((open) => !open);
                  setSearchOpen(false);
                }}
                aria-label={translate("nav.notifications") + ", " + translate("nav.unread", { count: unreadCount })}
              >
                <Icon name="bell" size={25} />
                {unreadCount > 0 && (
                  <span className="unread-badge">
                    {unreadCount > 99 ? "99+" : unreadCount}
                  </span>
                )}
              </button>
              {notificationOpen && (
                <section
                  className="header-notification-panel"
                  id="header-notification-panel"
                  aria-label={translate("nav.notifications")}
                >
                  <div className="header-notification-panel__heading">
                    <div>
                      <h2>{translate("nav.notifications")}</h2>
                      <span>{translate("nav.unread", { count: unreadCount })}</span>
                    </div>
                    <button
                      type="button"
                      className="text-button"
                      onClick={markAllNotificationsRead}
                      disabled={!unreadCount || notificationBusy}
                    >
                      {notificationBusy ? translate("nav.updating") : translate("nav.markRead")}
                    </button>
                  </div>
                  {!notifications?.items?.length && (
                    <p className="header-notification-panel__empty">
                      {translate("nav.caughtUp")}
                    </p>
                  )}
                  <div className="header-notification-panel__list">
                    {(notifications?.items || []).slice(0, 6).map((item) => (
                      <button
                        type="button"
                        key={item.id}
                        className={
                          "header-notification-item" +
                          (!item.readAt
                            ? " header-notification-item--unread"
                            : "")
                        }
                        onClick={() => openNotification(item)}
                      >
                        <span className="header-notification-item__title">
                          {item.title}
                        </span>
                        <span className="header-notification-item__message">
                          {item.message}
                        </span>
                        <time dateTime={item.createdOn}>
                          {dateTime(item.createdOn)}
                        </time>
                      </button>
                    ))}
                  </div>
                  <button
                    type="button"
                    className="header-notification-panel__all"
                    onClick={() => {
                      setNotificationOpen(false);
                      onNavigate(routes.notifications);
                    }}
                  >
                    {translate("nav.viewNotifications")}
                  </button>
                </section>
              )}
            </div>
            <button
              className="header-cart"
              onClick={() => onNavigate(routes.cart)}
              aria-label={translate("nav.cartItems", { count: cartCount })}
            >
              <span>
                <Icon name="cart" size={30} />
                <b>{cartCount}</b>
              </span>
              <strong>{translate("nav.cart")}</strong>
            </button>
            <button
              type="button"
              className="mobile-nav-toggle"
              aria-label={translate("nav.menu")}
              aria-expanded={navigationOpen}
              aria-controls="market-navigation"
              onClick={() => {
                setNavigationOpen((open) => !open);
                setNotificationOpen(false);
                setSearchOpen(false);
              }}
            >
              <Icon name={navigationOpen ? "close" : "menu"} size={24} />
            </button>
          </div>
        </div>
        <nav
          id="market-navigation"
          className={"market-nav" + (navigationOpen ? " market-nav--open" : "")}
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
      </header>
      <main className="page-container">{children}</main>
      <footer className="footer">
        <span>FreshCart</span>
        <span>{translate("nav.footer")}</span>
        <span>© {new Date().getFullYear()}</span>
      </footer>
    </div>
  );
}
