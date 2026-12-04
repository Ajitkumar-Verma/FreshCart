import { EntityRows } from "../../components/ui/EntityRows";
import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { Button } from "../../components/ui/Button";
import { FormField, TextInput } from "../../components/ui/FormField";
import { useAction } from "../../hooks/useAction";
export function AuditPanel() {
  const action = useAction();
  const [filters, setFilters] = useState({
    actorUserId: "",
    entityName: "",
    action: "",
    fromDate: "",
    toDate: "",
    take: "100"
  });
  const [items, setItems] = useState([]);
  const load = async e => {
    e?.preventDefault();
    try {
      const result = await allApi.moderation.auditLogs(filters);
      setItems(result.data || []);
    } catch (err) {
      action.setError(err.message);
    }
  };
  useEffect(() => {
    load();
  }, []);
  return <div className="management-panel"><h3>Audit log search</h3><form className="form-grid" onSubmit={load}>{Object.entries(filters).map(([key, value]) => <FormField key={key} label={key}><TextInput type={key.includes("Date") ? "date" : "text"} value={value} onChange={e => setFilters({
          ...filters,
          [key]: e.target.value
        })} /></FormField>)}<Button type="submit">Apply filters</Button></form><EntityRows items={items} title="Audit logs" label={entry => [entry.action, " \xB7 ", entry.entityName].join("")} detail={entry => [entry.entityId, " \xB7 ", new Date(entry.createdOn).toLocaleString()].join("")} extra={entry => <><span>{entry.actorUserId}</span></>} />{action.alert}</div>;
}