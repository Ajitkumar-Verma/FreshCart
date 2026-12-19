import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { EmptyState } from "../../components/EmptyState";
import { StatusChip } from "../../components/StatusChip";
import { EntityManager } from "../../components/operations/EntityManager";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { roleText } from "../../config/managementRoles";
import { EnableShopDeskDialog } from "../../forms/EnableShopDeskDialog";
import { ShopMemberForm } from "../../forms/ShopMemberForm";
import { translate } from "../../translations";

export function ShopTeamPanel({ shops, isAdmin = false }) {
  const [shopId, setShopId] = useState("");
  const [members, setMembers] = useState([]);
  const [loading, setLoading] = useState(false);
  const [accessUser, setAccessUser] = useState(null);
  useEffect(() => {
    setShopId((current) => (shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""));
  }, [shops]);
  const load = async () => {
    if (!shopId) return setMembers([]);
    setLoading(true);
    try {
      setMembers((await allApi.memberships.list(shopId)).data || []);
    } catch {
      setMembers([]);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    setMembers([]);
    load();
  }, [shopId]);
  if (!shops.length) return <EmptyState hint={translate("mgmt.scope.noShops")} icon="store" />;
  const name = (member) => member.userDisplayName || member.userEmail;
  const access = (member) => translate(member.canUseShopDesk ? "mgmt.status.enabled" : "mgmt.status.roleRequired");
  return (
    <>
      {accessUser && <EnableShopDeskDialog user={accessUser} onEnabled={load} onClose={() => setAccessUser(null)} />}
      <p className="muted">{translate("mgmt.team.intro")}</p>
      <EntityManager
        title={translate("mgmt.team.title")}
        entity={translate("mgmt.team.entity")}
        addLabel={translate("mgmt.team.addMember")}
        items={members}
        loading={loading}
        emptyHint={translate("mgmt.team.none")}
        label={name}
        toolbar={<ScopeSelect shops={shops} value={shopId} onChange={setShopId} />}
        columns={[
          { key: "name", label: translate("mgmt.users.displayName"), value: name },
          { key: "email", label: translate("mgmt.users.email"), value: (m) => m.userEmail },
          { key: "role", label: translate("mgmt.team.role"), value: (m) => roleText(m.roleName) },
          {
            key: "access",
            label: translate("mgmt.team.access"),
            value: access,
            render: (m) => <StatusChip tone={m.canUseShopDesk ? "success" : "warning"}>{access(m)}</StatusChip>,
          },
        ]}
        context={{ shopName: shops.find((shop) => shop.id === shopId)?.name }}
        detailFields={[
          { label: "Name", value: name },
          { label: "Email", value: (m) => m.userEmail },
          { label: "Shop", value: (m) => m.shopName },
          { label: "Shop role", value: (m) => roleText(m.roleName) },
          { label: "Application access", value: access },
        ]}
        canAdd={Boolean(shopId)}
        form={(member, done, close) => <ShopMemberForm shopId={shopId} item={member} onSaved={done} onCancel={close} />}
        rowActions={(member) => [
          {
            label: translate("mgmt.users.enableDesk"),
            hidden: !isAdmin || member.canUseShopDesk,
            onClick: () => setAccessUser({ id: member.userId, displayName: member.userDisplayName, email: member.userEmail }),
          },
        ]}
        onDelete={(member) => allApi.memberships.remove(shopId, member.id)}
        deletedText={translate("mgmt.team.removed")}
        deleteLabel={translate("mgmt.team.remove")}
        deleteMessage={(member) => translate("mgmt.team.removeMessage", { name: name(member) })}
        onChanged={load}
      />
    </>
  );
}
