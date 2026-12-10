import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { EntityRows } from "../../components/ui/EntityRows";
import { FilterDialog } from "../../components/ui/FilterDialog";
import { FormField, Select, TextInput } from "../../components/ui/FormField";
import { dateTime } from "../../utils/format";
const defaults = {
  actorUserId: "",
  entityName: "",
  action: "",
  fromDate: "",
  toDate: "",
  take: "100",
};
export function AuditPanel() {
  const [draft, setDraft] = useState(defaults),
    [applied, setApplied] = useState(defaults),
    [items, setItems] = useState([]),
    [users, setUsers] = useState([]),
    [busy, setBusy] = useState(false);
  const load = async (filters) => {
    setBusy(true);
    try {
      const { data } = await allApi.moderation.auditLogs(filters);
      setItems(data || []);
      setApplied(filters);
    } catch {
      /* API failures use the shared toast. */
    } finally {
      setBusy(false);
    }
  };
  useEffect(() => {
    load(defaults);
    let active = true;
    allApi.users
      .list()
      .then(({ data }) => {
        if (active) setUsers(data || []);
      })
      .catch(() => {});
    return () => {
      active = false;
    };
  }, []);
  const field = (key, value) =>
    setDraft((current) => ({ ...current, [key]: value }));
  return (
    <EntityRows
      title="Audit logs"
      items={items}
      label={(entry) => entry.entityDisplayName || entry.entityName}
      detail={(entry) => entry.actorName || "Account unavailable"}
      columns={[
        {
          key: "record",
          label: "Record",
          value: (entry) => entry.entityDisplayName || entry.entityName,
        },
        {
          key: "actor",
          label: "Account",
          value: (entry) => entry.actorName || "Account unavailable",
        },
        { key: "action", label: "Action", value: (entry) => entry.action },
        {
          key: "date",
          label: "Date",
          value: (entry) => dateTime(entry.createdOn),
        },
      ]}
      filters={
        <FilterDialog
          active={Object.keys(defaults).some(
            (key) => applied[key] !== defaults[key],
          )}
        >
          <form
            className="form-grid"
            onSubmit={(event) => {
              event.preventDefault();
              load({ ...draft });
            }}
          >
            <FormField label="Account">
              <Select
                value={draft.actorUserId}
                onChange={(event) => field("actorUserId", event.target.value)}
                options={users.map((user) => ({
                  value: user.id,
                  label: user.displayName + " · " + user.email,
                }))}
                placeholder="All accounts"
              />
            </FormField>
            <FormField label="Entity">
              <TextInput
                value={draft.entityName}
                maxLength={120}
                onChange={(event) => field("entityName", event.target.value)}
              />
            </FormField>
            <FormField label="Action">
              <TextInput
                value={draft.action}
                maxLength={120}
                onChange={(event) => field("action", event.target.value)}
              />
            </FormField>
            <FormField label="From date">
              <TextInput
                type="date"
                max={draft.toDate}
                value={draft.fromDate}
                onChange={(event) => field("fromDate", event.target.value)}
              />
            </FormField>
            <FormField label="To date">
              <TextInput
                type="date"
                min={draft.fromDate}
                value={draft.toDate}
                onChange={(event) => field("toDate", event.target.value)}
              />
            </FormField>
            <FormField label="Maximum results">
              <TextInput
                type="number"
                required
                min="1"
                max="200"
                value={draft.take}
                onChange={(event) => field("take", event.target.value)}
              />
            </FormField>
            <div className="workflow-actions">
              <button className="button button--primary" disabled={busy}>
                {busy ? "Applying…" : "Apply filters"}
              </button>
              <button
                type="button"
                className="button button--secondary"
                disabled={busy}
                onClick={() => {
                  setDraft(defaults);
                  load(defaults);
                }}
              >
                Reset
              </button>
            </div>
          </form>
        </FilterDialog>
      }
    />
  );
}
