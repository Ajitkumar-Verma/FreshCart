import { useEffect, useRef, useState } from "react";
import { routes } from "../../constants/routes";
import { authStorage } from "../../apis/httpClient";
import { allApi } from "../../apis/allApi";
import { toast } from "../../features/toast";
import { dateTime } from "../../utils/format";
import { Icon } from "../ui/Icon";
import { HeaderAccountAvatar } from "../account/HeaderAccountAvatar";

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
      onClick={() => onNavigate(key)}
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
          <button className="brand" onClick={() => onNavigate(routes.home)}>
            <span className="brand__mark">✦</span> FreshCart
            <small>Your local market</small>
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
                Search products
              </label>
              <input
                id="market-search"
                type="search"
                maxLength={160}
                value={search}
                placeholder="Search products, shops and categories"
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
              <button type="submit" aria-label="Search products">
                <Icon name="search" />
              </button>
            </form>
            {searchOpen && search.trim() && (
              <div
                className="header-search-suggestions"
                id="market-search-suggestions"
                role="listbox"
                aria-label="Product search suggestions"
              >
                {suggestionsLoading && (
                  <p className="header-search-suggestions__status">
                    Searching products…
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
                        {product.shopName || "Local shop"}
                      </span>
                    </button>
                  ))}
                {!suggestionsLoading && !suggestions.length && (
                  <p className="header-search-suggestions__status">
                    No matching products found.
                  </p>
                )}
                <button
                  className="header-search-suggestions__all"
                  type="button"
                  onClick={goToSearch}
                >
                  See all results for “{search.trim()}”
                </button>
              </div>
            )}
          </div>
          <div className="header-tools">
            <details ref={accountMenu} className="account-dropdown">
              <summary>
                {isAuthenticated && <HeaderAccountAvatar key={user?.userId} />}
                <small>
                  Hello,{" "}
                  {isAuthenticated
                    ? user?.displayName?.split(" ")[0] || "there"
                    : "sign in"}
                </small>
                <strong>
                  Account <Icon name="chevron" size={14} />
                </strong>
              </summary>
              <div className="account-dropdown__menu">
                {isAuthenticated ? (
                  <>
                    <button onClick={() => onNavigate(routes.profile)}>
                      Your profile
                    </button>
                    <button onClick={() => onNavigate(routes.addresses)}>
                      Delivery addresses
                    </button>
                    <button onClick={() => onNavigate(routes.wishlists)}>
                      Your wishlists
                    </button>
                    <button
                      onClick={() => {
                        authStorage.clear();
                        onNavigate(routes.signIn);
                      }}
                    >
                      Sign out
                    </button>
                  </>
                ) : (
                  <button onClick={() => onNavigate(routes.signIn)}>
                    Sign in / Create account
                  </button>
                )}
              </div>
            </details>
            <button
              className="header-orders"
              onClick={() => onNavigate(routes.orders)}
            >
              <small>Purchases & returns</small>
              <strong>Your orders</strong>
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
                aria-label={"Notifications, " + unreadCount + " unread"}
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
                  aria-label="Recent notifications"
                >
                  <div className="header-notification-panel__heading">
                    <div>
                      <h2>Notifications</h2>
                      <span>{unreadCount} unread</span>
                    </div>
                    <button
                      type="button"
                      className="text-button"
                      onClick={markAllNotificationsRead}
                      disabled={!unreadCount || notificationBusy}
                    >
                      {notificationBusy ? "Updating…" : "Mark all as read"}
                    </button>
                  </div>
                  {!notifications?.items?.length && (
                    <p className="header-notification-panel__empty">
                      You’re all caught up.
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
                    View all notifications
                  </button>
                </section>
              )}
            </div>
            <button
              className="header-cart"
              onClick={() => onNavigate(routes.cart)}
              aria-label={"Shopping cart, " + cartCount + " items"}
            >
              <span>
                <Icon name="cart" size={30} />
                <b>{cartCount}</b>
              </span>
              <strong>Cart</strong>
            </button>
          </div>
        </div>
        <nav className="market-nav" aria-label="Main navigation">
          {link(routes.products, "All products")}
          {link(routes.shops, "Local shops")}
          {isAuthenticated && link(routes.wishlists, "Saved items")}
          {link(routes.orders, "Orders & support")}
          {(isAdmin || isShopMember) &&
            link(routes.management, isAdmin ? "Administration" : "Shop desk")}
          {isAdmin && (
            <>
              {link(routes.adminProducts, "Products")}
              {link(routes.adminInventory, "Inventory")}
              {link(routes.adminUsers, "Users")}
              {link(routes.adminReports, "Reports")}
            </>
          )}
        </nav>
      </header>
      <main className="page-container">{children}</main>
      <footer className="footer">
        <span>FreshCart</span>
        <span>Fresh produce from local shops</span>
        <span>© 2026</span>
      </footer>
    </div>
  );
}
