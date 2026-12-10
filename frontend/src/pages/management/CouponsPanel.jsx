import { CouponEditorForm } from "./forms/CouponEditorForm";
import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { today } from "./managementDefaults";
import { useAction } from "../../hooks/useAction";
import { EntityRows } from "../../components/ui/EntityRows";
import { FormDialog } from "../../components/ui/FormDialog";
export function CouponsPanel({ shops, isAdmin }) {
  const action = useAction();
  const [items, setItems] = useState([]);
  const [editId, setEditId] = useState("");
  const blank = {
    shopId: "",
    code: "",
    discountType: 0,
    discountValue: 0,
    minimumOrder: 0,
    startsAt: `${today()}T00:00`,
    endsAt: `${today()}T23:59`,
    usageLimit: "",
    isActive: true,
  };
  const [form, setForm] = useState(blank);
  const load = async () => {
    try {
      const result = await (isAdmin
        ? allApi.coupons.list()
        : allApi.coupons.managed());
      setItems(result.data || []);
    } catch (e) {
      action.setError(e.message);
    }
  };
  useEffect(() => {
    load();
  }, []);
  const save = async (e) => {
    e.preventDefault();
    const body = {
      ...form,
      shopId: form.shopId || null,
      discountType: Number(form.discountType),
      discountValue: Number(form.discountValue),
      minimumOrder: Number(form.minimumOrder),
      startsAt: new Date(form.startsAt).toISOString(),
      endsAt: new Date(form.endsAt).toISOString(),
      usageLimit: form.usageLimit === "" ? null : Number(form.usageLimit),
    };
    const ok = await action.run(
      () =>
        editId
          ? allApi.coupons.update(editId, body)
          : allApi.coupons.create(body),
      editId ? "Coupon updated." : "Coupon created.",
    );
    if (ok) {
      setForm(blank);
      setEditId("");
      load();
    }
  };
  return (
    <div>
      <EntityRows
        toolbarActions={
          <FormDialog
            title="Coupon"
            editKey={editId}
            revision={action.revision}
            busy={action.busy}
            onClose={() => {
              setEditId("");
              setForm(blank);
            }}
          >
            <CouponEditorForm
              blank={blank}
              editId={editId}
              form={form}
              isAdmin={isAdmin}
              save={save}
              setEditId={setEditId}
              setForm={setForm}
              shops={shops}
            />
          </FormDialog>
        }
        items={items}
        title="Coupons"
        label={(c) => c.code}
        detail={(c) =>
          `${c.discountType === 0 ? `${c.discountValue}%` : `₹${c.discountValue}`} · ${c.isActive ? "Active" : "Inactive"}`
        }
        onEdit={(c) => {
          setEditId(c.id);
          setForm({
            ...c,
            startsAt: c.startsAt?.slice(0, 16),
            endsAt: c.endsAt?.slice(0, 16),
            usageLimit: c.usageLimit ?? "",
          });
        }}
        onDelete={async (c) => {
          await action.run(
            () => allApi.coupons.remove(c.id),
            "Coupon deleted.",
          );
          load();
        }}
      />
    </div>
  );
}
