import { useEffect, useState } from "react";
import { adminApi } from "../../api/adminApi";
import { EntityManager } from "../../components/operations/EntityManager";
import { FilterPanel } from "../../components/FilterPanel";
import { FormField, Select } from "../../components/FormField";
import { accountRoles, roleText } from "../../config/managementRoles";
import { EnableShopDeskDialog } from "../../forms/EnableShopDeskDialog";
import { ManagedUserCreate } from "../../forms/ManagedUserCreate";
import { UserEditorForm } from "../../forms/UserEditorForm";
import { translate } from "../../translations";
import { hasShopDeskRole } from "../../utils/shopAccess";

const rolesText = (user) => (user.roles?.length ? user.roles.map(roleText).join(", ") : roleText("Customer"));

export function AdminPanel() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [accessUser, setAccessUser] = useState(null);
  const [role, setRole] = useState("");
  const load = async () => {
    try {
      setUsers((await adminApi.users()).data || []);
    } catch {
      setUsers([]);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    load();
  }, []);
  const shown = role ? users.filter((user) => (user.roles?.length ? user.roles : ["Customer"]).includes(role)) : users;
  return (
    <>
      {accessUser && <EnableShopDeskDialog user={accessUser} onEnabled={load} onClose={() => setAccessUser(null)} />}
      <EntityManager
        title={translate("mgmt.users.title")}
        entity={translate("mgmt.users.entity")}
        addLabel={translate("mgmt.users.add")}
        items={shown}
        loading={loading}
        emptyHint={translate("mgmt.users.none")}
        label={(user) => user.displayName || user.email}
        columns={[
          { key: "name", label: translate("mgmt.users.displayName"), value: (u) => u.displayName },
          { key: "email", label: translate("mgmt.users.email"), value: (u) => u.email },
          { key: "roles", label: translate("mgmt.users.role"), value: rolesText },
          { key: "phone", label: translate("mgmt.users.phone"), value: (u) => u.phoneNumber || "—" },
        ]}
        detailFields={[
          { label: "Name", value: (u) => u.displayName },
          { label: "Email", value: (u) => u.email },
          { label: "Phone", value: (u) => u.phoneNumber },
          { label: "Application access", value: rolesText },
        ]}
        filters={
          <FilterPanel count={role ? 1 : 0}>
            <FormField label={translate("mgmt.users.role")}>
              <Select
                value={role}
                onChange={(event) => setRole(event.target.value)}
                options={accountRoles.map((value) => ({ value, label: roleText(value) }))}
                placeholder={translate("mgmt.users.allRoles")}
              />
            </FormField>
          </FilterPanel>
        }
        formSize="md"
        form={(user, done, close) =>
          user ? (
            <UserEditorForm item={user} onSaved={done} onCancel={close} />
          ) : (
            <ManagedUserCreate onSaved={done} onCancel={close} />
          )
        }
        rowActions={(user) => [
          {
            label: translate("mgmt.users.enableDesk"),
            hidden: hasShopDeskRole(user.roles),
            onClick: () => setAccessUser(user),
          },
        ]}
        onDelete={(user) => adminApi.deleteUser(user.id)}
        deleteLabel={translate("mgmt.common.deactivate")}
        deletedText={translate("mgmt.users.deactivated")}
        deleteMessage={(user) => translate("mgmt.users.deactivateMessage", { name: user.displayName || user.email })}
        onChanged={load}
      />
    </>
  );
}
