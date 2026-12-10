import { managementColumns } from "../../constants/managementColumns";
import { DeliverySlotForm } from "./forms/DeliverySlotForm";
import { DeliveryZoneForm } from "./forms/DeliveryZoneForm";
import { useEffect, useState } from "react";
import { allApi } from "../../apis/allApi";
import { Select } from "../../components/ui/FormField";
import { initial } from "./managementDefaults";
import { useAction } from "../../hooks/useAction";
import { EntityRows } from "../../components/ui/EntityRows";
import { FormDialog } from "../../components/ui/FormDialog";
export function DeliveryPanel({ shops }) {
  const action = useAction();
  const [shopId, setShopId] = useState(shops[0]?.id || "");
  const [branches, setBranches] = useState([]);
  const [branchId, setBranchId] = useState("");
  const [zones, setZones] = useState([]);
  const [slots, setSlots] = useState([]);
  const [zone, setZone] = useState(initial.zone);
  const [zoneId, setZoneId] = useState("");
  const [slot, setSlot] = useState(initial.slot);
  const [slotId, setSlotId] = useState("");
  useEffect(() => {
    if (!shopId && shops[0]) setShopId(shops[0].id);
  }, [shops]);
  const load = async () => {
    if (!shopId) return;
    try {
      const result = await allApi.branches.list(shopId);
      setBranches(result.data || []);
    } catch (e) {
      action.setError(e.message);
    }
  };
  const loadBranch = async () => {
    if (!shopId || !branchId) return;
    try {
      const [z, s] = await Promise.all([
        allApi.delivery.zones(shopId, branchId),
        allApi.delivery.slots(shopId, branchId),
      ]);
      setZones(z.data || []);
      setSlots(s.data || []);
    } catch (e) {
      action.setError(e.message);
    }
  };
  useEffect(() => {
    load();
  }, [shopId]);
  useEffect(() => {
    loadBranch();
  }, [shopId, branchId]);
  return (
    <div className="management-panel">
      <div className="panel-heading">
        <h3>Delivery coverage and time windows</h3>
        <Select
          value={shopId}
          onChange={(e) => {
            setShopId(e.target.value);
            setBranchId("");
          }}
          options={shops.map((s) => ({
            value: s.id,
            label: s.name,
          }))}
        />
      </div>
      <Select
        value={branchId}
        onChange={(e) => setBranchId(e.target.value)}
        options={branches.map((b) => ({
          value: b.id,
          label: b.name,
        }))}
        placeholder={branches.length ? "Choose branch" : "No active branches"}
      />
      {shopId && !branches.length && (
        <p className="muted">
          No active branches are available. Create and activate a branch first.
        </p>
      )}
      {shopId && branches.length > 0 && !branchId && (
        <p className="muted">
          Choose a branch before saving delivery zones or time windows.
        </p>
      )}
      <div className="workflow-grid">
        <EntityRows
          items={zones}
          title="Zones"
          label={(z) => `${z.name} · ${z.postalCode}`}
          detail={(z) => `Fee ₹${z.deliveryFee} · Minimum ₹${z.minimumOrder}`}
          onEdit={(z) => {
            setZoneId(z.id);
            setZone({
              name: z.name,
              postalCode: z.postalCode,
              deliveryFee: z.deliveryFee,
              minimumOrder: z.minimumOrder,
              isActive: z.isActive,
            });
          }}
          onDelete={async (z) => {
            await action.run(
              () => allApi.delivery.removeZone(shopId, branchId, z.id),
              "Zone deleted.",
            );
            loadBranch();
          }}
          columns={managementColumns.zones}
          toolbarActions={
            <FormDialog
              title="Delivery zone"
              editKey={zoneId}
              revision={action.revision}
              busy={action.busy}
              onClose={() => {
                setZoneId("");
                setZone(initial.zone);
              }}
            >
              <DeliveryZoneForm
                action={action}
                branchId={branchId}
                loadBranch={loadBranch}
                setZone={setZone}
                setZoneId={setZoneId}
                shopId={shopId}
                zone={zone}
                zoneId={zoneId}
              />
            </FormDialog>
          }
        />
        <EntityRows
          items={slots}
          title="Time windows"
          label={(s) =>
            `${String(s.startsAt).slice(0, 5)}–${String(s.endsAt).slice(0, 5)}`
          }
          detail={(s) => `Capacity ${s.capacity}`}
          onEdit={(s) => {
            setSlotId(s.id);
            setSlot({
              startsAt: String(s.startsAt).slice(0, 5),
              endsAt: String(s.endsAt).slice(0, 5),
              capacity: s.capacity,
              isActive: s.isActive,
            });
          }}
          onDelete={async (s) => {
            await action.run(
              () => allApi.delivery.removeSlot(shopId, branchId, s.id),
              "Time window deleted.",
            );
            loadBranch();
          }}
          columns={managementColumns.slots}
          toolbarActions={
            <FormDialog
              title="Delivery time"
              editKey={slotId}
              revision={action.revision}
              busy={action.busy}
              onClose={() => {
                setSlotId("");
                setSlot(initial.slot);
              }}
            >
              <DeliverySlotForm
                action={action}
                branchId={branchId}
                loadBranch={loadBranch}
                setSlot={setSlot}
                setSlotId={setSlotId}
                shopId={shopId}
                slot={slot}
                slotId={slotId}
              />
            </FormDialog>
          }
        />
      </div>
      {action.alert}
    </div>
  );
}
