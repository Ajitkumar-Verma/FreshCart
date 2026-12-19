import { Button } from "../../components/Button";
import { Icon } from "../../components/Icon";
import { translate } from "../../translations";

export function ErrorPage({ onRetry, onHome }) {
  return (
    <section className="section narrow error-page">
      <span className="error-page__icon" aria-hidden="true">
        <Icon name="alert" size={34} />
      </span>
      <h1>{translate("error.title")}</h1>
      <p className="muted">{translate("error.description")}</p>
      <div className="workflow-actions">
        <Button icon="refresh" onClick={onRetry}>
          {translate("common.tryAgain")}
        </Button>
        <Button variant="secondary" icon="home" onClick={onHome}>
          {translate("common.home")}
        </Button>
      </div>
    </section>
  );
}
