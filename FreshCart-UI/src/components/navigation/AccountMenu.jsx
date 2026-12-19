import { useEffect, useRef, useState } from "react";
import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { HeaderAccountAvatar } from "../account/HeaderAccountAvatar";
import { Icon } from "../Icon";

export function AccountMenu({ route, user, isAuthenticated, onNavigate, onSignOut }) {
  const ref = useRef(null);
  const [open, setOpen] = useState(false);

  useEffect(() => setOpen(false), [route, isAuthenticated]);
  useEffect(() => {
    if (!open) return undefined;
    const outside = (event) => {
      if (!ref.current?.contains(event.target)) setOpen(false);
    };
    const escape = (event) => {
      if (event.key === "Escape") setOpen(false);
    };
    document.addEventListener("pointerdown", outside);
    document.addEventListener("keydown", escape);
    return () => {
      document.removeEventListener("pointerdown", outside);
      document.removeEventListener("keydown", escape);
    };
  }, [open]);

  const go = (target) => {
    setOpen(false);
    onNavigate(target);
  };
  const first = user?.displayName?.split(" ")[0] || translate("nav.there");

  return (
    <div className="account-dropdown" ref={ref}>
      <button
        type="button"
        className="account-dropdown__trigger"
        aria-haspopup="menu"
        aria-expanded={open}
        aria-label={translate("nav.account")}
        onClick={() => setOpen((value) => !value)}
      >
        {isAuthenticated ? (
          <HeaderAccountAvatar key={user?.userId} />
        ) : (
          <span className="account-menu-icon">
            <Icon name="user" size={20} />
          </span>
        )}
        <span className="account-dropdown__label">
          <small>
            {translate("nav.hello")} {isAuthenticated ? first : translate("nav.signIn")}
          </small>
          <strong>{translate("nav.accountTitle")}</strong>
        </span>
        <Icon name="chevron" size={16} />
      </button>
      {open && (
        <div className="account-dropdown__menu" role="menu">
          {isAuthenticated ? (
            <>
              <button role="menuitem" onClick={() => go(routes.profile)}>
                <Icon name="user" size={18} /> {translate("nav.profile")}
              </button>
              <button role="menuitem" onClick={() => go(routes.orders)}>
                <Icon name="package" size={18} /> {translate("nav.orders")}
              </button>
              <button role="menuitem" onClick={() => go(routes.addresses)}>
                <Icon name="pin" size={18} /> {translate("nav.addresses")}
              </button>
              <button role="menuitem" onClick={() => go(routes.wishlists)}>
                <Icon name="heart" size={18} /> {translate("nav.wishlists")}
              </button>
              <button
                role="menuitem"
                className="danger-text"
                onClick={() => {
                  setOpen(false);
                  onSignOut();
                  onNavigate(routes.signIn);
                }}
              >
                <Icon name="logout" size={18} /> {translate("nav.signOut")}
              </button>
            </>
          ) : (
            <button role="menuitem" onClick={() => go(routes.signIn)}>
              <Icon name="user" size={18} /> {translate("nav.createAccount")}
            </button>
          )}
        </div>
      )}
    </div>
  );
}
