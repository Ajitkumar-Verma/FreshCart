import { routes } from "../../constants/routes";
import { Button } from "../ui/Button";

export function AccountPageLayout({
  title,
  onNavigate,
  parent,
  children,
  wide = false,
}) {
  return (
    <section className={"section account-page" + (wide ? "" : " narrow")}>
      <nav className="breadcrumb" aria-label="Account breadcrumb">
        <button
          className="text-button"
          onClick={() => onNavigate(routes.profile)}
        >
          Your profile
        </button>
        {parent && (
          <>
            <span>›</span>
            <button
              className="text-button"
              onClick={() => onNavigate(parent.route)}
            >
              {parent.label}
            </button>
          </>
        )}
        <span>›</span>
        <span>{title}</span>
      </nav>
      <h1>{title}</h1>
      {children}
    </section>
  );
}
export function AccountFormActions({
  busy,
  label,
  onCancel,
  submitDisabled = false,
}) {
  return (
    <div className="account-form-actions">
      <Button type="submit" disabled={busy || submitDisabled}>
        {busy ? "Saving…" : label}
      </Button>
      <Button
        type="button"
        variant="secondary"
        disabled={busy}
        onClick={onCancel}
      >
        Cancel
      </Button>
    </div>
  );
}
