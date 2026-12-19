import { useEffect, useState } from "react";
import { managementGroups, screenForRoute, visibleScreens } from "../config/managementNav";
import { routes } from "../config/routes";
import { useAuth } from "../context/AuthContext";
import { readRoute } from "../hooks/useHashRoute";
import { translate } from "../translations";
import { Icon } from "../components/Icon";
import { LanguageSwitcher } from "../components/LanguageSwitcher";

const storageKey = "freshcart.management.sidebar";

function ManagementNav({ screens, active, onNavigate, collapsed = false }) {
  return (
    <nav className="mgmt-nav" aria-label={translate("mgmt.nav.label")}>
      {managementGroups.map((group) => {
        const items = screens.filter((screen) => screen.group === group);
        if (!items.length) return null;
        return (
          <div className="mgmt-nav__group" key={group}>
            {group !== "overview" && (
              <p className="mgmt-nav__heading">{translate("mgmt.group." + group)}</p>
            )}
            {items.map((screen) => {
              const label = translate("mgmt.nav." + screen.tab);
              return (
                <a
                  key={screen.tab}
                  href={"#" + screen.route}
                  className={"mgmt-nav__link" + (active === screen.tab ? " is-active" : "")}
                  aria-current={active === screen.tab ? "page" : undefined}
                  title={collapsed ? label : undefined}
                  onClick={(event) => {
                    if (event.metaKey || event.ctrlKey || event.shiftKey) return;
                    event.preventDefault();
                    onNavigate(screen.route);
                  }}
                >
                  <Icon name={screen.icon} size={20} />
                  <span className="mgmt-nav__label">{label}</span>
                </a>
              );
            })}
          </div>
        );
      })}
    </nav>
  );
}

export function ManagementLayout({ onNavigate, children }) {
  const { isAdmin, roles } = useAuth();
  const route = readRoute();
  const active = screenForRoute(route);
  const screens = visibleScreens(roles);
  const [collapsed, setCollapsed] = useState(() => localStorage.getItem(storageKey) === "collapsed");
  const [drawer, setDrawer] = useState(false);

  useEffect(() => {
    localStorage.setItem(storageKey, collapsed ? "collapsed" : "open");
  }, [collapsed]);
  useEffect(() => setDrawer(false), [route]);
  useEffect(() => {
    if (!drawer) return undefined;
    const close = (event) => event.key === "Escape" && setDrawer(false);
    document.addEventListener("keydown", close);
    return () => document.removeEventListener("keydown", close);
  }, [drawer]);

  const current = screens.find((screen) => screen.tab === active);
  const desk = translate(isAdmin ? "nav.admin" : "nav.desk");
  const go = (target) => {
    setDrawer(false);
    onNavigate(target);
  };

  return (
    <div className={"management-layout mgmt-shell" + (collapsed ? " is-collapsed" : "")}>
      <aside className="mgmt-sidebar" aria-label={desk}>
        <div className="mgmt-sidebar__head">
          <strong className="mgmt-sidebar__title">{desk}</strong>
          <button
            type="button"
            className="icon-button"
            aria-label={translate(collapsed ? "mgmt.nav.expand" : "mgmt.nav.collapse")}
            aria-expanded={!collapsed}
            onClick={() => setCollapsed(!collapsed)}
          >
            <Icon name={collapsed ? "chevronRight" : "chevronLeft"} size={18} />
          </button>
        </div>
        <ManagementNav screens={screens} active={active} onNavigate={go} collapsed={collapsed} />
      </aside>

      <div className="mgmt-main">
        <div className="mgmt-topbar">
          <button
            type="button"
            className="button button--secondary mgmt-topbar__menu"
            aria-haspopup="dialog"
            aria-expanded={drawer}
            onClick={() => setDrawer(true)}
          >
            <Icon name="menu" size={18} />
            <span>{translate("mgmt.nav.menu")}</span>
          </button>
          <nav className="breadcrumb" aria-label={translate("management.breadcrumb")}>
            <button type="button" className="text-button" onClick={() => onNavigate(routes.home)}>
              <Icon name="home" size={16} /> <span className="hide-mobile">{translate("common.home")}</span>
            </button>
            <Icon name="chevronRight" size={14} />
            <button type="button" className="text-button" onClick={() => onNavigate(routes.management)}>
              {desk}
            </button>
            {current && current.tab !== "overview" && (
              <>
                <Icon name="chevronRight" size={14} />
                <span aria-current="page">{translate("mgmt.nav." + current.tab)}</span>
              </>
            )}
          </nav>
          <span className="mgmt-topbar__tools">
            <LanguageSwitcher />
          </span>
        </div>
        <div className="mgmt-content">{children}</div>
      </div>

      {drawer && (
        <div className="mgmt-drawer" role="dialog" aria-modal="true" aria-label={desk}>
          <button type="button" className="mgmt-drawer__backdrop" aria-label={translate("common.close")} onClick={() => setDrawer(false)} />
          <div className="mgmt-drawer__panel">
            <div className="mgmt-sidebar__head">
              <strong className="mgmt-sidebar__title">{desk}</strong>
              <button type="button" className="icon-button" aria-label={translate("common.close")} onClick={() => setDrawer(false)}>
                <Icon name="close" size={18} />
              </button>
            </div>
            <ManagementNav screens={screens} active={active} onNavigate={go} />
          </div>
        </div>
      )}
    </div>
  );
}
