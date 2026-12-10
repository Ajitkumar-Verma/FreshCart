import { EnableShopDeskDialog } from "../features/EnableShopDeskDialog";
import { ShopMemberForm } from "./forms/ShopMemberForm";
import { EntityRows } from "../components/ui/EntityRows";
import { FormDialog } from "../components/ui/FormDialog";
import { useEffect, useState } from "react";
import { Pagination } from "../components/ui/Pagination";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextInput } from "../components/ui/FormField";
import { lookupPolicy } from "../constants/lookup";
import { useLookupSearch } from "../hooks/useLookupSearch";
export function ShopTeamPanel({ shops, isAdmin = false }) {
  const [page, setPage] = useState(1);
  const [shopId, setShopId] = useState("");
  const [members, setMembers] = useState([]);
  const [accessUser, setAccessUser] = useState(null);
  const [editing, setEditing] = useState("");
  const [query, setQuery] = useState("");
  const [selected, setSelected] = useState(null);
  const [roleName, setRoleName] = useState("Staff");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);
  const [loadingMembers, setLoadingMembers] = useState(false);
  const candidates = useLookupSearch(
    (value) => allApi.browse.candidates(shopId, value, page),
    query,
    {
      scopeKey: shopId + ":" + page,
      enabled: Boolean(shopId) && !editing && !selected,
    },
  );
  const reset = () => {
    setPage(1);
    setEditing("");
    setSelected(null);
    setQuery("");
    setRoleName("Staff");
  };
  const load = async () =>
    setMembers((await allApi.memberships.list(shopId)).data || []);
  useEffect(() => {
    setShopId((current) =>
      shops.some((shop) => shop.id === current) ? current : shops[0]?.id || "",
    );
  }, [shops]);
  useEffect(() => {
    let active = true;
    setMembers([]);
    setError("");
    setMessage("");
    reset();
    setLoadingMembers(Boolean(shopId));
    if (shopId)
      allApi.memberships
        .list(shopId)
        .then((result) => {
          if (active) setMembers(result.data || []);
        })
        .catch((exception) => {
          if (active) setError(exception.message);
        })
        .finally(() => {
          if (active) setLoadingMembers(false);
        });
    return () => {
      active = false;
    };
  }, [shopId]);
  const act = async (operation, success) => {
    setBusy(true);
    setError("");
    setMessage("");
    try {
      await operation();
      await load();
      setMessage(success);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <div className="management-panel">
      {accessUser && (
        <EnableShopDeskDialog
          user={accessUser}
          onEnabled={load}
          onClose={() => setAccessUser(null)}
        />
      )}
      <h2>Shop team</h2>
      <p className="muted">
        Find an existing account by name or email, select the person, then
        assign their shop role. Application access and the role within this shop
        are separate.
      </p>
      <p className="muted">
        Only ShopOwner, ShopStaff or PlatformAdmin accounts can use Shop desk
        endpoints. If an account shows Application role required, a platform
        administrator can select Enable shop desk from its row menu here or in
        Users. Adding membership or changing Staff/Manager alone does not grant
        application access.
      </p>
      <FormField label="Shop">
        <Select
          disabled={busy}
          value={shopId}
          onChange={(event) => setShopId(event.target.value)}
          options={shops.map((shop) => ({
            value: shop.id,
            label: shop.name,
          }))}
        />
      </FormField>

      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {message && <p role="status">{message}</p>}
      {loadingMembers && <p role="status">Loading team…</p>}
      <EntityRows
        rowActions={(member) =>
          isAdmin && !member.canUseShopDesk
            ? [
                {
                  label: "Enable shop desk",
                  onClick: () =>
                    setAccessUser({
                      id: member.userId,
                      displayName: member.userDisplayName,
                      email: member.userEmail,
                    }),
                },
              ]
            : []
        }
        context={{
          shopName: shops.find((shop) => shop.id === shopId)?.name,
        }}
        title="Team members"
        items={members}
        label={(member) =>
          member.userDisplayName || member.userEmail || "Team member"
        }
        detail={(member) => member.userEmail}
        columns={[
          {
            key: "name",
            label: "Name",
            value: (member) => member.userDisplayName || member.userEmail,
          },
          {
            key: "email",
            label: "Email",
            value: (member) => member.userEmail,
          },
          {
            key: "role",
            label: "Shop role",
            value: (member) => member.roleName,
          },
          {
            key: "access",
            label: "Shop desk access",
            value: (member) =>
              member.canUseShopDesk ? "Enabled" : "Application role required",
          },
        ]}
        onEdit={(member) => {
          setEditing(member.id);
          setSelected({
            userId: member.userId,
            displayName: member.userDisplayName,
            email: member.userEmail,
          });
          setRoleName(member.roleName);
        }}
        onDelete={(member) =>
          act(async () => {
            await allApi.memberships.remove(shopId, member.id);
            if (editing === member.id) reset();
            candidates.refresh();
          }, "Member removed.")
        }
        toolbarActions={
          shopId && (
            <FormDialog
              title="Team member"
              editKey={editing}
              revision={message}
              busy={busy}
              onClose={reset}
            >
              <ShopMemberForm
                act={act}
                busy={busy}
                candidates={candidates}
                editing={editing}
                page={page}
                query={query}
                reset={reset}
                roleName={roleName}
                selected={selected}
                setPage={setPage}
                setQuery={setQuery}
                setRoleName={setRoleName}
                setSelected={setSelected}
                shopId={shopId}
              />
            </FormDialog>
          )
        }
      />
      {shopId && !loadingMembers && !members.length && !error && (
        <p className="muted">No team members added.</p>
      )}
    </div>
  );
}
