import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { AccountPageLayout } from "../../components/account/AccountPageLayout";
import { AddressCard } from "../../components/account/AddressCard";
import { AddressSummary } from "../../components/account/AddressSummary";
import { Button } from "../../components/Button";
import { ConfirmDialog } from "../../components/ConfirmDialog";
import { EmptyState } from "../../components/EmptyState";
import { Modal } from "../../components/Modal";
import { Skeleton } from "../../components/Skeleton";
import { routes } from "../../config/routes";
import { AddressForm } from "../../forms/AddressForm";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";
import { toast } from "../../utils/toast";

/**
 * The address book. Add, edit, view, delete and set-default open over the list. `initial`
 * ({ mode, id }) lets the older address routes open straight onto a modal; closing returns here.
 */
export function AddressesPage({ onNavigate, onContinueCheckout, initial }) {
  const resource = useResource("/api/addresses");
  const [modal, setModal] = useState(initial || null);
  const items = resource.data || [];
  const current = modal?.id ? items.find((item) => item.id === modal.id) : null;

  useEffect(() => {
    if (modal?.id && resource.data && !current) {
      setModal(null);
      if (initial) onNavigate(routes.addresses);
    }
  }, [modal, resource.data, current]);

  const close = () => {
    setModal(null);
    if (initial) onNavigate(routes.addresses);
  };
  const saved = () => {
    close();
    resource.refresh();
  };
  const open = (mode) => (address) => setModal({ mode, id: address?.id });
  const loadingFirst = resource.loading && !resource.data;

  return (
    <AccountPageLayout
      eyebrow={translate("acct.profile.eyebrow")}
      title={translate("acct.address.title")}
      subtitle={translate("acct.address.subtitle")}
      actions={
        <Button icon="plus" onClick={() => setModal({ mode: "add" })}>
          {translate("acct.address.addNew")}
        </Button>
      }
    >
      {loadingFirst && (
        <div className="acct-cards" aria-busy="true">
          {[0, 1, 2].map((index) => <Skeleton key={index} height={168} radius="18px" />)}
        </div>
      )}
      {!loadingFirst && !items.length && (
        <EmptyState icon="pin" title={translate("common.noData")} hint={translate("acct.address.empty")}>
          <Button icon="plus" onClick={() => setModal({ mode: "add" })}>{translate("acct.address.addNew")}</Button>
        </EmptyState>
      )}
      {items.length > 0 && (
        <div className="acct-cards">
          {items.map((address) => (
            <AddressCard
              key={address.id}
              address={address}
              onView={open("view")}
              onEdit={open("edit")}
              onDelete={open("delete")}
              onMakeDefault={open("default")}
            />
          ))}
        </div>
      )}
      {onContinueCheckout && items.length > 0 && (
        <div className="sticky-actions">
          <Button onClick={onContinueCheckout} icon="arrow">{translate("acct.address.continue")}</Button>
        </div>
      )}

      {modal?.mode === "add" && (
        <Modal title={translate("acct.address.addNew")} onClose={close}>
          <AddressForm onSaved={saved} onCancel={close} />
        </Modal>
      )}
      {modal?.mode === "edit" && current && (
        <Modal title={translate("acct.address.edit")} onClose={close}>
          <AddressForm address={current} onSaved={saved} onCancel={close} />
        </Modal>
      )}
      {modal?.mode === "view" && current && (
        <Modal
          title={translate("acct.address.details")}
          onClose={close}
          footer={
            <>
              <Button variant="secondary" onClick={() => setModal({ mode: "edit", id: current.id })}>{translate("acct.edit")}</Button>
              {!current.isDefault && (
                <Button variant="secondary" onClick={() => setModal({ mode: "default", id: current.id })}>
                  {translate("acct.address.makeDefaultShort")}
                </Button>
              )}
              <Button variant="danger" onClick={() => setModal({ mode: "delete", id: current.id })}>{translate("acct.delete")}</Button>
            </>
          }
        >
          <AddressSummary address={current} />
        </Modal>
      )}
      {modal?.mode === "delete" && current && (
        <ConfirmDialog
          title={translate("acct.address.deleteTitle")}
          message={translate("acct.address.deleteConfirm", { label: current.label })}
          confirmLabel={translate("acct.delete")}
          onClose={close}
          onConfirm={async () => {
            await allApi.addresses.remove(current.id);
            toast.success(translate("acct.address.deleted"));
            resource.refresh();
          }}
        />
      )}
      {modal?.mode === "default" && current && (
        <ConfirmDialog
          danger={false}
          title={translate("acct.address.defaultTitle")}
          message={translate("acct.address.defaultConfirm", { label: current.label })}
          confirmLabel={translate("acct.address.makeDefaultShort")}
          onClose={close}
          onConfirm={async () => {
            await allApi.addresses.setDefault(current.id);
            toast.success(translate("acct.address.defaultSet"));
            resource.refresh();
          }}
        />
      )}
    </AccountPageLayout>
  );
}
