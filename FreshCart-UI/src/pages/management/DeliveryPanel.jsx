import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { EmptyState } from "../../components/EmptyState";
import { EntityManager } from "../../components/operations/EntityManager";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { ActiveChip, activeText } from "../../components/operations/StatusBadges";
import { Select } from "../../components/Select";
import { DeliverySlotForm } from "../../forms/DeliverySlotForm";
import { DeliveryZoneForm } from "../../forms/DeliveryZoneForm";
import { money } from "../../utils/format";
import { translate } from "../../translations";

const clock = (value) => String(value).slice(0, 5);

/** Delivery zones or delivery time windows (`kind`) for one branch of one shop. */
export function DeliveryPanel({ shops, kind = "zones" }) {
  const zones = kind === "zones";
  const [shopId, setShopId] = useState("");
  const [branches, setBranches] = useState([]);
  const [branchId, setBranchId] = useState("");
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(false);
  useEffect(() => {
    setShopId((current) => (shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""));
  }, [shops]);
  useEffect(() => {
    let active = true;
    setBranches([]);
    setBranchId("");
    if (shopId)
      allApi.branches
        .list(shopId)
        .then((result) => {
          if (!active) return;
          const list = (result.data || []).filter((branch) => branch.isActive !== false);
          setBranches(list);
          if (list.length === 1) setBranchId(list[0].id);
        })
        .catch(() => {});
    return () => {
      active = false;
    };
  }, [shopId]);
  const load = async () => {
    if (!shopId || !branchId) return setItems([]);
    setLoading(true);
    try {
      const result = await (zones ? allApi.delivery.zones(shopId, branchId) : allApi.delivery.slots(shopId, branchId));
      setItems(result.data || []);
    } catch {
      setItems([]);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    setItems([]);
    load();
  }, [shopId, branchId, kind]);
  if (!shops.length) return <EmptyState hint={translate("mgmt.scope.noShops")} icon="store" />;
  const hint = !branches.length
    ? translate("mgmt.scope.noBranches")
    : !branchId
      ? translate("mgmt.scope.pickBranch")
      : translate(zones ? "mgmt.zones.none" : "mgmt.slots.none");
  const flag = {
    key: "isActive",
    label: translate("mgmt.common.statusFilter"),
    value: (item) => activeText(item.isActive),
    render: (item) => <ActiveChip active={item.isActive} />,
  };
  const columns = zones
    ? [
        { key: "name", label: translate("mgmt.zones.name"), value: (z) => z.name },
        { key: "postalCode", label: translate("mgmt.zones.postalCode"), value: (z) => z.postalCode },
        { key: "deliveryFee", label: translate("mgmt.zones.fee"), value: (z) => money(z.deliveryFee) },
        { key: "minimumOrder", label: translate("mgmt.zones.minimum"), value: (z) => money(z.minimumOrder) },
        flag,
      ]
    : [
        { key: "startsAt", label: translate("mgmt.slots.starts"), value: (s) => clock(s.startsAt) },
        { key: "endsAt", label: translate("mgmt.slots.ends"), value: (s) => clock(s.endsAt) },
        { key: "capacity", label: translate("mgmt.slots.capacity"), value: (s) => s.capacity },
        flag,
      ];
  const toolbar = (
    <>
      <ScopeSelect shops={shops} value={shopId} onChange={setShopId} />
      <div className="scope-field">
        <span className="field__label" id="mgmt-branch-label">{translate("mgmt.scope.branch")}</span>
        <Select
          aria-labelledby="mgmt-branch-label"
          value={branchId}
          onChange={(event) => setBranchId(event.target.value)}
          options={branches.map((branch) => ({ value: branch.id, label: branch.name }))}
          placeholder={translate("mgmt.scope.chooseBranch")}
        />
      </div>
    </>
  );
  return (
    <EntityManager
      title={translate(zones ? "mgmt.zones.title" : "mgmt.slots.title")}
      entity={translate(zones ? "mgmt.zones.entity" : "mgmt.slots.entity")}
      addLabel={translate(zones ? "mgmt.zones.add" : "mgmt.slots.add")}
      items={items}
      loading={loading}
      emptyHint={hint}
      toolbar={toolbar}
      label={(item) => (zones ? `${item.name} · ${item.postalCode}` : `${clock(item.startsAt)}–${clock(item.endsAt)}`)}
      columns={columns}
      detailFields={
        zones
          ? undefined
          : [
              { label: "Starts", value: (s) => clock(s.startsAt) },
              { label: "Ends", value: (s) => clock(s.endsAt) },
              { label: "Capacity", value: (s) => s.capacity },
              { label: "Status", value: (s) => activeText(s.isActive) },
            ]
      }
      canAdd={Boolean(shopId && branchId)}
      form={(item, done, close) =>
        zones ? (
          <DeliveryZoneForm shopId={shopId} branchId={branchId} item={item} onSaved={done} onCancel={close} />
        ) : (
          <DeliverySlotForm shopId={shopId} branchId={branchId} item={item} onSaved={done} onCancel={close} />
        )
      }
      onDelete={(item) =>
        zones
          ? allApi.delivery.removeZone(shopId, branchId, item.id)
          : allApi.delivery.removeSlot(shopId, branchId, item.id)
      }
      deleteMessage={() => translate(zones ? "mgmt.zones.deleteMessage" : "mgmt.slots.deleteMessage")}
      onChanged={load}
    />
  );
}
