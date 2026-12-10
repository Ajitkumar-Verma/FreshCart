import { managementColumns } from "../../constants/managementColumns";
import { BranchEditorForm } from "./forms/BranchEditorForm";
import { ShopEditorForm } from "./forms/ShopEditorForm";
import { PlatformFeeForm } from "../../features/PlatformFeeForm";
import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { Select } from "../../components/ui/FormField";
import { initial } from "./managementDefaults";
import { useAction } from "../../hooks/useAction";
import { EntityRows } from "../../components/ui/EntityRows";
import { FormDialog } from "../../components/ui/FormDialog";
export function ShopsPanel({ isAdmin, shops, reload }) {
  const action = useAction();
  const [form, setForm] = useState(initial.shop);
  const [editId, setEditId] = useState("");
  const [shopId, setShopId] = useState("");
  const [branches, setBranches] = useState([]);
  const [branch, setBranch] = useState(initial.branch);
  const [branchEdit, setBranchEdit] = useState("");
  useEffect(() => {
    if (!shopId && shops[0]?.id) setShopId(shops[0].id);
  }, [shops, shopId]);
  const loadBranches = async () => {
    if (!shopId) return setBranches([]);
    try {
      const result = await allApi.branches.list(shopId);
      setBranches(result.data || []);
    } catch (e) {
      action.setError(e.message);
    }
  };
  useEffect(() => {
    loadBranches();
  }, [shopId]);
  const saveShop = async (event) => {
    event.preventDefault();
    const wasCreating = !editId;
    const ok = await action.run(
      () =>
        editId ? allApi.shops.update(editId, form) : allApi.shops.create(form),
      editId ? "Shop updated." : "Shop created.",
    );
    if (ok) {
      const updatedShops = await reload();
      if (wasCreating) {
        const created = updatedShops.find(
          (shop) => shop.slug === form.slug.trim().toLowerCase(),
        );
        if (created) setShopId(created.id);
      }
      setForm(initial.shop);
      setEditId("");
    }
  };
  const saveBranch = async (event) => {
    event.preventDefault();
    const body = {
      ...branch,
      latitude: branch.latitude === "" ? null : Number(branch.latitude),
      longitude: branch.longitude === "" ? null : Number(branch.longitude),
    };
    const ok = await action.run(
      () =>
        branchEdit
          ? allApi.branches.update(shopId, branchEdit, body)
          : allApi.branches.create(shopId, body),
      branchEdit ? "Branch updated." : "Branch created.",
    );
    if (ok) {
      setBranch(initial.branch);
      setBranchEdit("");
      loadBranches();
    }
  };
  return (
    <div className="shop-branch-layout">
      <EntityRows
        items={shops}
        title="Shops"
        label={(s) => s.name}
        detail={(s) =>
          `${s.slug} · ${["Pending", "Approved", "Suspended"][s.status] || "Shop"}`
        }
        onEdit={(s) => {
          setEditId(s.id);
          setForm({
            name: s.name,
            slug: s.slug,
            description: s.description || "",
          });
        }}
        onDelete={async (s) => {
          await action.run(async () => {
            await allApi.shops.remove(s.id);
            reload();
          }, "Shop deleted.");
        }}
        extra={(s) =>
          isAdmin && (
            <>
              <button
                className="text-button"
                onClick={async () => {
                  await action.run(
                    () =>
                      allApi.shops.status(s.id, {
                        status: s.status === 1 ? 2 : 1,
                      }),
                    "Shop status updated.",
                  );
                  reload();
                }}
              >
                {s.status === 1 ? "Suspend" : "Approve"}
              </button>
              <PlatformFeeForm shop={s} onSaved={reload} />
            </>
          )
        }
        columns={managementColumns.shops}
        toolbarActions={
          <FormDialog
            title="Shop"
            editKey={editId}
            revision={action.revision}
            busy={action.busy}
            onClose={() => {
              setEditId("");
              setForm(initial.shop);
            }}
          >
            <ShopEditorForm
              editId={editId}
              form={form}
              saveShop={saveShop}
              setEditId={setEditId}
              setForm={setForm}
            />
          </FormDialog>
        }
      />
      <EntityRows
        items={branches}
        title="Branches"
        label={(b) => [b.name].join("")}
        detail={(b) =>
          [b.addressLine, ", ", b.city, " \xB7 ", b.postalCode].join("")
        }
        onEdit={(b) => {
          setBranchEdit(b.id);
          setBranch({
            name: b.name,
            addressLine: b.addressLine,
            city: b.city,
            postalCode: b.postalCode,
            latitude: b.latitude ?? "",
            longitude: b.longitude ?? "",
            isActive: b.isActive,
          });
        }}
        onDelete={async (b) => {
          await action.run(
            () => allApi.branches.remove(shopId, b.id),
            "Branch deleted.",
          );
          loadBranches();
        }}
        columns={managementColumns.branches}
        toolbarActions={
          <>
            <Select
              value={shopId}
              onChange={(event) => {
                setShopId(event.target.value);
                setBranches([]);
                setBranchEdit("");
                setBranch(initial.branch);
              }}
              options={shops.map((s) => ({
                value: s.id,
                label: s.name,
              }))}
              aria-label="Shop for branches"
              className="input scope-select"
            />
            <FormDialog
              title="Branch"
              editKey={branchEdit}
              revision={action.revision}
              busy={action.busy}
              onClose={() => {
                setBranchEdit("");
                setBranch(initial.branch);
              }}
            >
              <BranchEditorForm
                branch={branch}
                branchEdit={branchEdit}
                saveBranch={saveBranch}
                setBranch={setBranch}
                setBranchEdit={setBranchEdit}
              />
            </FormDialog>
          </>
        }
      />
      {action.alert}
    </div>
  );
}
