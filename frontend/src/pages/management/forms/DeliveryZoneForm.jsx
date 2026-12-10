import { allApi } from "../../../apis/allApi";
import { Button } from "../../../components/ui/Button";
import { FormField, TextInput } from "../../../components/ui/FormField";
import { initial } from ".././managementDefaults";
export function DeliveryZoneForm({
  action,
  branchId,
  loadBranch,
  setZone,
  setZoneId,
  shopId,
  zone,
  zoneId,
}) {
  return (
    <form
      className="form-card"
      onSubmit={async (e) => {
        e.preventDefault();
        if (!shopId || !branchId) {
          action.setError(
            "Choose a shop and branch before saving delivery settings.",
          );
          return;
        }
        const body = {
          ...zone,
          deliveryFee: Number(zone.deliveryFee),
          minimumOrder: Number(zone.minimumOrder),
        };
        const ok = await action.run(
          () =>
            zoneId
              ? allApi.delivery.updateZone(shopId, branchId, zoneId, body)
              : allApi.delivery.createZone(shopId, branchId, body),
          zoneId ? "Zone saved." : "Zone created.",
        );
        if (ok) {
          setZone(initial.zone);
          setZoneId("");
          loadBranch();
        }
      }}
    >
      <h3>{zoneId ? "Edit zone" : "Add delivery zone"}</h3>
      {["name", "postalCode", "deliveryFee", "minimumOrder"].map((key) => (
        <FormField label={key} key={key}>
          <TextInput
            required
            value={zone[key]}
            type={
              key.includes("Fee") || key === "minimumOrder" ? "number" : "text"
            }
            step="0.01"
            onChange={(e) =>
              setZone({
                ...zone,
                [key]: e.target.value,
              })
            }
          />
        </FormField>
      ))}
      <Button type="submit" disabled={!shopId || !branchId}>
        Save zone
      </Button>
    </form>
  );
}
