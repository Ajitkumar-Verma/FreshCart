import { useState } from "react";
import { allApi } from "../api/allApi";
import { FormField, Select, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { Pager } from "../components/Pager";
import { ValidatedForm } from "../components/ValidatedForm";
import { lookupPolicy } from "../config/lookup";
import { shopRoles, roleText } from "../config/managementRoles";
import { useFormAction } from "../hooks/useFormAction";
import { useLookupSearch } from "../hooks/useLookupSearch";
import { translate } from "../translations";

/** Add a team member (search an account, pick a shop role) or change an existing member's role. */
export function ShopMemberForm({ shopId, item, onSaved, onCancel }) {
  const action = useFormAction();
  const [page, setPage] = useState(1);
  const [query, setQuery] = useState("");
  const [roleName, setRoleName] = useState(item?.roleName || "Staff");
  const [selected, setSelected] = useState(
    item ? { userId: item.userId, displayName: item.userDisplayName, email: item.userEmail } : null,
  );
  const candidates = useLookupSearch((value) => allApi.browse.candidates(shopId, value, page), query, {
    scopeKey: shopId + ":" + page,
    enabled: Boolean(shopId) && !item && !selected,
  });
  const save = async () => {
    if (!selected) return;
    const body = { userId: selected.userId, roleName };
    const ok = await action.run(
      () => (item ? allApi.memberships.update(shopId, item.id, body) : allApi.memberships.create(shopId, body)),
      translate(item ? "mgmt.team.updated" : "mgmt.team.added"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        {selected ? (
          <div className="lookup-selection">
            <strong>{selected.displayName || selected.email}</strong>
            <small>{selected.email}</small>
            {!item && (
              <button type="button" className="text-button" onClick={() => { setSelected(null); setQuery(""); }}>
                {translate("mgmt.team.another")}
              </button>
            )}
          </div>
        ) : (
          <>
            <FormField label={translate("mgmt.team.find")} hint={translate("mgmt.team.findHint")} name="query">
              <TextInput
                type="search"
                name="query"
                autoComplete="off"
                placeholder={translate("mgmt.team.placeholder")}
                maxLength={lookupPolicy.maximumQueryLength}
                value={query}
                onChange={(event) => {
                  setQuery(event.target.value);
                  setPage(1);
                }}
              />
            </FormField>
            {candidates.loading && <p role="status">{translate("mgmt.team.searching")}</p>}
            {candidates.error && (
              <p className="field__error" role="alert">
                {candidates.error}{" "}
                <button type="button" className="text-button" onClick={candidates.refresh}>
                  {translate("mgmt.common.retry")}
                </button>
              </p>
            )}
            {!candidates.loading && candidates.canSearch && !candidates.error && !candidates.items.length && (
              <p role="status">{translate("mgmt.team.noMatch")}</p>
            )}
            <div className="lookup-results" aria-label={translate("mgmt.team.matches")}>
              {candidates.items.map((candidate) => (
                <button type="button" className="lookup-result" key={candidate.userId} onClick={() => setSelected(candidate)}>
                  <strong>{candidate.displayName || candidate.email}</strong>
                  <small>{candidate.email}</small>
                  <small>{translate("mgmt.team.appRoles", { roles: candidate.applicationRoles || translate("mgmt.common.none") })}</small>
                  {!candidate.canUseShopDesk && <small className="field__error">{translate("mgmt.team.needsAccess")}</small>}
                  <span>{translate("mgmt.team.select")}</span>
                </button>
              ))}
            </div>
            <Pager page={page} hasMore={candidates.hasMore} loading={candidates.loading} onChange={setPage} />
          </>
        )}
        <FormField label={translate("mgmt.team.role")} name="roleName">
          <Select
            required
            name="roleName"
            value={roleName}
            onChange={(event) => setRoleName(event.target.value)}
            options={shopRoles.map((role) => ({ value: role, label: roleText(role) }))}
          />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} disabled={!selected} submitLabel={translate(item ? "mgmt.team.saveRole" : "mgmt.team.add")} />
    </ValidatedForm>
  );
}
