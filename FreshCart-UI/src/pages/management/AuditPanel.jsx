import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { Button } from "../../components/Button";
import { DatePicker, FormField, Select, TextInput } from "../../components/FormField";
import { FilterPanel } from "../../components/FilterPanel";
import { EntityManager } from "../../components/operations/EntityManager";
import { ValidatedForm } from "../../components/ValidatedForm";
import { translate } from "../../translations";
import { dateTime } from "../../utils/format";

const defaults = { actorUserId: "", entityName: "", action: "", fromDate: "", toDate: "", take: "100" };

export function AuditPanel() {
  const [draft, setDraft] = useState(defaults);
  const [applied, setApplied] = useState(defaults);
  const [items, setItems] = useState([]);
  const [users, setUsers] = useState([]);
  const [busy, setBusy] = useState(false);
  const load = async (filters) => {
    setBusy(true);
    try {
      const { data } = await allApi.moderation.auditLogs(filters);
      setItems(data || []);
      setApplied(filters);
    } catch {
      setItems([]);
    } finally {
      setBusy(false);
    }
  };
  useEffect(() => {
    load(defaults);
    let active = true;
    allApi.users
      .list()
      .then(({ data }) => active && setUsers(data || []))
      .catch(() => {});
    return () => {
      active = false;
    };
  }, []);
  const field = (key) => ({
    name: key,
    value: draft[key],
    onChange: (event) => setDraft((current) => ({ ...current, [key]: event.target.value })),
  });
  const count = Object.keys(defaults).filter((key) => applied[key] !== defaults[key]).length;
  const record = (entry) => entry.entityDisplayName || entry.entityName;
  const actor = (entry) => entry.actorName || translate("mgmt.audit.unavailable");
  return (
    <EntityManager
      title={translate("mgmt.audit.title")}
      entity={translate("mgmt.audit.entity")}
      items={items}
      loading={busy}
      emptyHint={translate("mgmt.audit.none")}
      label={record}
      columns={[
        { key: "record", label: translate("mgmt.audit.record"), value: record },
        { key: "actor", label: translate("mgmt.audit.account"), value: actor },
        { key: "action", label: translate("mgmt.audit.action"), value: (entry) => entry.action },
        { key: "date", label: translate("mgmt.audit.date"), value: (entry) => dateTime(entry.createdOn) },
      ]}
      detailFields={[
        { label: "Record", value: record },
        { label: "Account", value: actor },
        { label: "Action", value: (entry) => entry.action },
        { label: "Created", value: (entry) => dateTime(entry.createdOn) },
      ]}
      filters={
        <FilterPanel count={count}>
          <ValidatedForm
            className="form-grid"
            onSubmit={(event) => {
              event.preventDefault();
              load({ ...draft });
            }}
          >
            <FormField label={translate("mgmt.audit.account")}>
              <Select
                {...field("actorUserId")}
                options={users.map((user) => ({ value: user.id, label: user.displayName + " · " + user.email }))}
                placeholder={translate("mgmt.audit.allAccounts")}
              />
            </FormField>
            <FormField label={translate("mgmt.audit.entityFilter")}>
              <TextInput maxLength={120} {...field("entityName")} />
            </FormField>
            <FormField label={translate("mgmt.audit.action")}>
              <TextInput maxLength={120} {...field("action")} />
            </FormField>
            <FormField label={translate("mgmt.audit.from")}>
              <DatePicker max={draft.toDate || undefined} {...field("fromDate")} />
            </FormField>
            <FormField label={translate("mgmt.audit.to")}>
              <DatePicker min={draft.fromDate || undefined} {...field("toDate")} />
            </FormField>
            <FormField label={translate("mgmt.audit.take")}>
              <TextInput required type="number" inputMode="numeric" min="1" max="200" {...field("take")} />
            </FormField>
            <div className="modal__actions">
              <Button
                variant="secondary"
                disabled={busy}
                onClick={() => {
                  setDraft(defaults);
                  load(defaults);
                }}
              >
                {translate("mgmt.common.reset")}
              </Button>
              <Button type="submit" loading={busy}>
                {translate("mgmt.common.apply")}
              </Button>
            </div>
          </ValidatedForm>
        </FilterPanel>
      }
      onChanged={() => load(applied)}
    />
  );
}
