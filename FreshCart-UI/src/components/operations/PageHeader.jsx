/** Heading of a management screen: title, one-line description and the page-level actions. */
export function PageHeader({ title, description, actions, eyebrow }) {
  return (
    <header className="mgmt-page-header">
      <div className="mgmt-page-header__text">
        {eyebrow && <p className="eyebrow">{eyebrow}</p>}
        <h1>{title}</h1>
        {description && <p className="muted">{description}</p>}
      </div>
      {actions && <div className="mgmt-page-header__actions">{actions}</div>}
    </header>
  );
}
