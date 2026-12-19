import { routes } from "../config/routes";
import { translate } from "../translations";
import { Icon } from "../components/Icon";
import { LanguageSwitcher } from "../components/LanguageSwitcher";
import { ThemeToggle } from "../components/ThemeToggle";

export function PublicLayout({ onNavigate, children }) {
  return (
    <div className="public-layout">
      <header className="public-layout__header">
        <button className="brand" type="button" aria-label={translate("nav.home")} onClick={() => onNavigate(routes.home)}>
          <span className="brand__mark">
            <Icon name="leaf" size={22} />
          </span>
          <span className="brand__text">
            FreshCart<small>{translate("nav.tagline")}</small>
          </span>
        </button>
        <div className="public-layout__tools">
          <button type="button" className="button button--ghost button--small" onClick={() => onNavigate(routes.products)}>
            <Icon name="store" size={16} /> {translate("public.browse")}
          </button>
          <LanguageSwitcher />
          <ThemeToggle />
        </div>
      </header>
      <main className="public-layout__main" id="main-content">
        {children}
      </main>
      <footer className="public-layout__footer">© {new Date().getFullYear()} FreshCart</footer>
    </div>
  );
}
