/** Page frame for account pages: eyebrow, title, optional intro and header actions. */
export function AccountPageLayout({ eyebrow, title, subtitle, actions, children }) {
  return (
    <section className="section account-page acct-page">
      <header className="acct-head">
        <div className="acct-head__text">
          {eyebrow && <p className="eyebrow">{eyebrow}</p>}
          <h1>{title}</h1>
          {subtitle && <p className="muted">{subtitle}</p>}
        </div>
        {actions && <div className="acct-head__actions">{actions}</div>}
      </header>
      {children}
    </section>
  );
}
