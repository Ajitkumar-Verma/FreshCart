import { Button } from "./Button";
export function Pagination({ page, hasMore, loading, onChange }) {
  return (
    <nav className="workflow-actions pagination" aria-label="Result pages">
      <Button
        type="button"
        variant="secondary"
        disabled={loading || page <= 1}
        onClick={() => onChange(page - 1)}
      >
        Previous
      </Button>
      <span aria-live="polite">Page {page}</span>
      <Button
        type="button"
        variant="secondary"
        disabled={loading || !hasMore}
        onClick={() => onChange(page + 1)}
      >
        Next
      </Button>
    </nav>
  );
}
