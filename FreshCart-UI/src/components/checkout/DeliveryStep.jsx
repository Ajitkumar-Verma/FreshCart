import { deliveryAdvanceDays } from "../../config/commerce";
import { translate } from "../../translations/index.js";
import { localDate } from "../../utils/format";
import { DatePicker } from "../DatePicker";
import { FormField, Select } from "../FormField";
import { Icon } from "../Icon";

const clock = (value) => String(value).slice(0, 5);

/** Step 2: delivery date, then per shop a dispatch branch and a delivery slot. */
export function DeliveryStep({
  addressId,
  branches,
  branchesLoading,
  choose,
  date,
  deliveryCoverage,
  selection,
  setDate,
  setSelection,
  shopIds,
  shops,
  slots,
}) {
  const coverageIsCurrent = deliveryCoverage?.addressId === addressId;
  const coverageError = coverageIsCurrent && Boolean(deliveryCoverage?.error);
  return (
    <div className="step-panel">
      <div className="step-panel__heading">
        <div>
          <h2>{translate("store.checkout.deliveryTitle")}</h2>
          <p className="muted">{translate("store.checkout.deliveryHint")}</p>
        </div>
      </div>
      <FormField label={translate("store.checkout.date")}>
        <DatePicker
          name="deliveryDate"
          required
          min={localDate()}
          max={localDate(deliveryAdvanceDays)}
          value={date}
          onChange={(event) => {
            setDate(event.target.value);
            setSelection((current) =>
              Object.fromEntries(Object.entries(current).map(([id, value]) => [id, { ...value, slotId: "" }])),
            );
          }}
        />
      </FormField>
      {shopIds.map((shopId, index) => {
        const eligibleBranches = coverageIsCurrent
          ? (branches[shopId] || []).filter((branch) =>
              deliveryCoverage?.zones?.some((zone) => zone.shopBranchId === branch.id),
            )
          : [];
        const choices = (slots[shopId] || []).filter((slot) => slot.availableCapacity > 0);
        const branchId = selection[shopId]?.branchId;
        return (
          <section className="delivery-choice" key={shopId}>
            <h3>
              <Icon name="store" size={18} /> {shops.find((shop) => shop.id === shopId)?.name || translate("store.checkout.shop", { number: index + 1 })}
            </h3>
            <FormField label={translate("store.checkout.branch")}>
              <Select
                name={"branchId-" + shopId}
                required
                disabled={
                  !addressId ||
                  !coverageIsCurrent ||
                  deliveryCoverage?.loading ||
                  coverageError ||
                  branchesLoading?.[shopId] ||
                  !eligibleBranches.length
                }
                value={branchId || ""}
                onChange={(event) => choose(shopId, { branchId: event.target.value, slotId: "" })}
                options={eligibleBranches.map((branch) => ({ value: branch.id, label: `${branch.name} · ${branch.city}` }))}
                placeholder={translate("store.checkout.chooseBranch")}
              />
            </FormField>
            {addressId && coverageIsCurrent && !deliveryCoverage?.loading && !coverageError && !branchesLoading?.[shopId] && !eligibleBranches.length && (
              <p className="field__error">{translate("store.checkout.noDelivery")}</p>
            )}
            {coverageError && <p className="field__error">{translate("store.checkout.coverageUnavailable")}</p>}
            <fieldset className="slot-picker" disabled={!branchId}>
              <legend className="field__label">{translate("store.checkout.slot")}</legend>
              <div className="slot-grid" role="radiogroup">
                {choices.map((slot) => (
                  <label key={slot.id} className={"slot-chip" + (selection[shopId]?.slotId === slot.id ? " is-selected" : "")}>
                    <input
                      type="radio"
                      name={"slot-" + shopId}
                      value={slot.id}
                      checked={selection[shopId]?.slotId === slot.id}
                      onChange={() => choose(shopId, { slotId: slot.id })}
                    />
                    <Icon name="clock" size={16} />
                    <span>{clock(slot.startsAt)}–{clock(slot.endsAt)}</span>
                    <small>{translate("store.checkout.spots", { count: slot.availableCapacity })}</small>
                  </label>
                ))}
              </div>
              {!branchId && <p className="muted">{translate("store.checkout.slotNeedsBranch")}</p>}
              {branchId && slots[shopId] && !choices.length && <p className="muted">{translate("store.checkout.noSlots")}</p>}
            </fieldset>
          </section>
        );
      })}
    </div>
  );
}
