import { translate } from "../translations";
import { Button } from "./Button";
import { Icon } from "./Icon";

export function Pager({ page, hasMore, loading, onChange, totalPages }) {
  return (
    <nav className="pager" aria-label={translate("pager.label")}>
      <Button
        variant="secondary"
        disabled={loading || page <= 1}
        onClick={() => onChange(page - 1)}
      >
        <Icon name="chevronLeft" size={18} />
        {translate("pager.previous")}
      </Button>
      <span className="pager__status" aria-live="polite">
        {totalPages
          ? translate("pager.pageOf", { page, total: totalPages })
          : translate("pager.page", { page })}
      </span>
      <Button
        variant="secondary"
        disabled={loading || !hasMore}
        onClick={() => onChange(page + 1)}
      >
        {translate("pager.next")}
        <Icon name="chevronRight" size={18} />
      </Button>
    </nav>
  );
}
