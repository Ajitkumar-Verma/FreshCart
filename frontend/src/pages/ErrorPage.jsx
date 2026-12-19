import { translate } from "../translations";

export function ErrorPage({ onRetry, onHome }) {
  return (
    <section className="section narrow error-page">
      <h1>{translate("error.title")}</h1>
      <p className="muted">{translate("error.description")}</p>
      <div className="workflow-actions">
        <button className="button button--primary" onClick={onRetry}>
          {translate("common.tryAgain")}
        </button>
        <button className="button button--secondary" onClick={onHome}>
          {translate("common.home")}
        </button>
      </div>
    </section>
  );
}
