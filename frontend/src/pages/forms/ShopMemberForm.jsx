import { Pagination } from "../../components/ui/Pagination";
import { allApi } from "../../apis/allApi";
import { Button } from "../../components/ui/Button";
import { FormField, Select, TextInput } from "../../components/ui/FormField";
import { lookupPolicy } from "../../constants/lookup";
export function ShopMemberForm({
  act,
  busy,
  candidates,
  editing,
  page,
  query,
  reset,
  roleName,
  selected,
  setPage,
  setQuery,
  setRoleName,
  setSelected,
  shopId,
}) {
  return (
    <form
      className="form-card"
      onSubmit={(event) => {
        event.preventDefault();
        if (!selected || busy) return;
        act(
          async () => {
            const body = {
              userId: selected.userId,
              roleName,
            };
            if (editing) await allApi.memberships.update(shopId, editing, body);
            else await allApi.memberships.create(shopId, body);
            reset();
          },
          editing ? "Team role updated." : "Team member added.",
        );
      }}
    >
      {selected ? (
        <div className="lookup-selection">
          <strong>
            {selected.displayName || selected.email || "Team member"}
          </strong>
          <small>{selected.email}</small>
          {!editing && (
            <button
              type="button"
              className="text-button"
              disabled={busy}
              onClick={() => {
                setSelected(null);
                setQuery("");
              }}
            >
              Choose another account
            </button>
          )}
        </div>
      ) : (
        <>
          <FormField
            label="Find team member"
            hint="Enter at least 2 characters of their name or email. Existing members and the shop owner are excluded."
          >
            <TextInput
              type="search"
              autoComplete="off"
              placeholder="For example: Aryan or aryan@example.com"
              maxLength={lookupPolicy.maximumQueryLength}
              disabled={busy}
              value={query}
              onChange={(event) => {
                setQuery(event.target.value);
                setPage(1);
              }}
            />
          </FormField>
          {candidates.loading && <p role="status">Searching accounts…</p>}
          {candidates.error && (
            <p className="field__error" role="alert">
              {candidates.error}{" "}
              <button
                type="button"
                className="text-button"
                onClick={candidates.refresh}
              >
                Try again
              </button>
            </p>
          )}
          {!candidates.loading &&
            candidates.canSearch &&
            !candidates.error &&
            !candidates.items.length && (
              <p role="status">
                No matching accounts available to add. Check the spelling or ask
                the person to create an account.
              </p>
            )}
          <div className="lookup-results" aria-label="Matching accounts">
            {candidates.items.map((candidate) => (
              <button
                type="button"
                className="lookup-result"
                disabled={busy}
                key={candidate.userId}
                onClick={() => setSelected(candidate)}
              >
                <strong>{candidate.displayName || candidate.email}</strong>
                <small>{candidate.email}</small>
                <small>
                  Application roles: {candidate.applicationRoles || "None"}
                </small>
                {!candidate.canUseShopDesk && (
                  <small className="field__error">
                    Shop desk access needs an eligible application role. Ask the
                    administrator before assigning work.
                  </small>
                )}
                <span>Select account</span>
              </button>
            ))}
          </div>
          <Pagination
            page={page}
            hasMore={candidates.hasMore}
            loading={candidates.loading}
            onChange={setPage}
          />
        </>
      )}
      <FormField label="Shop role">
        <Select
          required
          disabled={busy}
          value={roleName}
          onChange={(event) => setRoleName(event.target.value)}
          options={[
            {
              value: "Staff",
              label: "Staff",
            },
            {
              value: "Manager",
              label: "Manager",
            },
          ]}
        />
      </FormField>
      <div className="workflow-actions">
        <Button type="submit" disabled={busy || !selected}>
          {busy ? "Saving…" : editing ? "Save role" : "Add member"}
        </Button>
        {editing && (
          <button
            type="button"
            className="text-button"
            disabled={busy}
            onClick={reset}
          >
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}
