import { roleLabel } from "../../utils/presentation";
import { EntityRows } from "../../components/ui/EntityRows";
import { UserEditorForm } from "./forms/UserEditorForm";
import { ManagedUserCreate } from "../../features/ManagedUserCreate";
import { useEffect, useState } from "react";
import { adminApi } from "../../apis/adminApi";
import { useAction } from "../../hooks/useAction";
import { FormDialog } from "../../components/ui/FormDialog";
export function AdminPanel() {
  const action = useAction();
  const [users, setUsers] = useState([]);
  const [editId, setEditId] = useState("");
  const [form, setForm] = useState({
    email: "",
    displayName: "",
    phoneNumber: ""
  });
  const load = async () => {
    try {
      const result = await adminApi.users();
      setUsers(result.data || []);
    } catch (e) {
      action.setError(e.message);
    }
  };
  useEffect(() => {
    load();
  }, []);
  return <div className="management-panel">{editId && <FormDialog title="User" editKey={editId} revision={action.revision} busy={action.busy} onClose={() => {
      setEditId("");
    }} hideTrigger><UserEditorForm action={action} editId={editId} form={form} load={load} setEditId={setEditId} setForm={setForm} /></FormDialog>}<EntityRows items={users} title="User accounts" columns={[{
      key: "name",
      label: "Name",
      value: user => user.displayName
    }, {
      key: "email",
      label: "Email",
      value: user => user.email
    }, {
      key: "roles",
      label: "Roles",
      value: user => user.roles?.map(roleLabel).join(", ") || "Customer"
    }, {
      key: "phone",
      label: "Phone",
      value: user => user.phoneNumber || "—"
    }]} label={u => [u.displayName].join("")} detail={u => u.email} onEdit={u => {
      setEditId(u.id);
      setForm({
        email: u.email,
        displayName: u.displayName,
        phoneNumber: u.phoneNumber || ""
      });
    }} onDelete={async u => {
      await action.run(() => adminApi.deleteUser(u.id), "User deactivated.");
      load();
    }} toolbarActions={<FormDialog title="Create account">{close => <ManagedUserCreate onCreated={async () => {
        await load();
        close();
      }} />}</FormDialog>} />{action.alert}</div>;
}