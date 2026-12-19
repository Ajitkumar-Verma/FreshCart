import { translate } from "../../translations/index.js";
import { Icon } from "../Icon";

const benefits = [
  ["leaf", "fresh"],
  ["truck", "delivery"],
  ["gift", "rewards"],
];

/** Split card for sign-in, recovery and verification: illustration panel beside the form. */
export function AuthShell({ eyebrow, title, subtitle, children, footer, aside = true }) {
  return (
    <section className={"auth-shell" + (aside ? "" : " auth-shell--single")}>
      {aside && (
        <aside className="auth-shell__aside" aria-hidden="true">
          <span className="auth-shell__brand">
            <span className="brand__mark"><Icon name="leaf" size={22} /></span> FreshCart
          </span>
          <h2>{translate("store.auth.asideTitle")}</h2>
          <ul>
            {benefits.map(([icon, key]) => (
              <li key={key}>
                <span><Icon name={icon} size={18} /></span>
                {translate("store.auth.benefit." + key)}
              </li>
            ))}
          </ul>
          <img src="/produce-hero.svg" alt="" width="520" height="360" />
        </aside>
      )}
      <div className="auth-shell__panel">
        {eyebrow && <p className="eyebrow">{eyebrow}</p>}
        <h1>{title}</h1>
        {subtitle && <p className="muted">{subtitle}</p>}
        {children}
        {footer && <div className="auth-shell__footer">{footer}</div>}
      </div>
    </section>
  );
}
