import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { EntityManager } from "../../components/operations/EntityManager";
import { ActiveChip, activeText } from "../../components/operations/StatusBadges";
import { StatusFilter } from "../../components/operations/StatusFilter";
import { discountTypes } from "../../config/commerce";
import { CouponEditorForm } from "../../forms/CouponEditorForm";
import { dateTime, money } from "../../utils/format";
import { translate } from "../../translations";

export function CouponsPanel({ shops, isAdmin }) {
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const [status, setStatus] = useState("");
  const load = async () => {
    setLoading(true);
    try {
      const result = await (isAdmin ? allApi.coupons.list() : allApi.coupons.managed());
      setItems(result.data || []);
    } catch {
      setItems([]);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    load();
  }, []);
  const discount = (coupon) =>
    coupon.discountType === discountTypes.percentage ? coupon.discountValue + "%" : money(coupon.discountValue);
  const shown = status === "" ? items : items.filter((coupon) => String(coupon.isActive) === status);
  return (
    <EntityManager
      title={translate("mgmt.coupons.title")}
      entity={translate("mgmt.coupons.entity")}
      addLabel={translate("mgmt.coupons.add")}
      items={shown}
      loading={loading}
      emptyHint={translate("mgmt.coupons.none")}
      label={(coupon) => coupon.code}
      columns={[
        { key: "code", label: translate("mgmt.coupons.code"), value: (c) => c.code },
        { key: "discount", label: translate("mgmt.coupons.discount"), value: discount },
        { key: "minimumOrder", label: translate("mgmt.coupons.minimum"), value: (c) => money(c.minimumOrder) },
        { key: "endsAt", label: translate("mgmt.coupons.ends"), value: (c) => (c.endsAt ? dateTime(c.endsAt) : "") },
        {
          key: "isActive",
          label: translate("mgmt.common.statusFilter"),
          value: (c) => activeText(c.isActive),
          render: (c) => <ActiveChip active={c.isActive} />,
        },
      ]}
      detailFields={[
        { label: "Coupon", value: (c) => c.code },
        { label: "Discount", value: discount },
        { label: "Minimum spend", value: (c) => money(c.minimumOrder) },
        { label: "Starts", value: (c) => (c.startsAt ? dateTime(c.startsAt) : null) },
        { label: "Ends", value: (c) => (c.endsAt ? dateTime(c.endsAt) : null) },
        { label: "Shop", value: (c) => c.shopName || shops.find((shop) => shop.id === c.shopId)?.name || translate("mgmt.coupons.platformWide") },
        { label: "Status", value: (c) => activeText(c.isActive) },
      ]}
      filters={
        <StatusFilter
          value={status}
          onChange={setStatus}
          options={[
            { value: "true", label: activeText(true) },
            { value: "false", label: activeText(false) },
          ]}
        />
      }
      form={(coupon, done, close) => (
        <CouponEditorForm item={coupon} isAdmin={isAdmin} shops={shops} onSaved={done} onCancel={close} />
      )}
      onDelete={(coupon) => allApi.coupons.remove(coupon.id)}
      deleteMessage={(coupon) => translate("mgmt.coupons.deleteMessage", { name: coupon.code })}
      onChanged={load}
    />
  );
}
