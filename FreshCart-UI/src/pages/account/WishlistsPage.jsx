import { useState } from "react";
import { allApi } from "../../api/allApi";
import { AccountPageLayout } from "../../components/account/AccountPageLayout";
import { ProductAlertManager } from "../../components/catalog/ProductAlertManager";
import { ShoppingSuggestions } from "../../components/catalog/ShoppingSuggestions";
import { ActionMenu } from "../../components/ActionMenu";
import { Button } from "../../components/Button";
import { CardListControls, CardListFooter } from "../../components/CardListControls";
import { ConfirmDialog } from "../../components/ConfirmDialog";
import { EmptyState } from "../../components/EmptyState";
import { Icon } from "../../components/Icon";
import { Modal } from "../../components/Modal";
import { Skeleton } from "../../components/Skeleton";
import { StatusChip } from "../../components/StatusChip";
import { BasketReminders } from "../../components/orders/BasketReminders";
import { routes } from "../../config/routes";
import { WishlistNameForm } from "../../forms/WishlistNameForm";
import { useListQuery } from "../../hooks/useListQuery";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";
import { dateOnly } from "../../utils/format";
import { toast } from "../../utils/toast";

/** Wishlist overview. `initial` ({ mode: "create" }) lets the older create route open the modal. */
export function WishlistsPage({ onNavigate, initial }) {
  const list = useListQuery("/api/wishlists/page", { sort: "createdOn", direction: "asc" });
  // The reminder banners and the reminder dialog need every basket (a picker), so they keep the unpaged list.
  const all = useResource("/api/wishlists");
  const [modal, setModal] = useState(initial || null);
  const lists = list.items;
  const refresh = () => {
    list.reload();
    all.refresh();
  };
  const close = () => {
    setModal(null);
    if (initial) onNavigate(routes.wishlists);
  };
  const first = list.loading && !lists.length && !list.error;
  const narrowed = Boolean(list.query);
  return (
    <AccountPageLayout
      eyebrow={translate("acct.profile.eyebrow")}
      title={translate("acct.wishlist.title")}
      subtitle={translate("acct.wishlist.subtitle")}
      actions={
        <Button icon="plus" onClick={() => setModal({ mode: "create" })}>
          {translate("acct.wishlist.create")}
        </Button>
      }
    >
      <BasketReminders lists={all.data || []} onChanged={refresh} onNavigate={onNavigate} />
      {first && (
        <div className="acct-cards" aria-busy="true">
          {[0, 1, 2].map((index) => <Skeleton key={index} height={130} radius="18px" />)}
        </div>
      )}
      {(list.totalCount > 0 || narrowed) && (
        <CardListControls
          list={list}
          title={translate("acct.wishlist.title")}
          sorts={[
            { value: "createdOn", label: translate("acct.wishlist.sortCreated") },
            { value: "name", label: translate("acct.wishlist.sortName") },
            { value: "reminderOn", label: translate("acct.wishlist.sortReminder") },
          ]}
        />
      )}
      {!first && !lists.length && narrowed && <EmptyState icon="search" title={translate("table.noMatches")} />}
      {!first && !lists.length && !narrowed && !list.error && (
        <EmptyState icon="heart" hint={translate("acct.wishlist.empty")}>
          <Button icon="plus" onClick={() => setModal({ mode: "create" })}>{translate("acct.wishlist.create")}</Button>
        </EmptyState>
      )}
      <div className="acct-cards">
        {lists.map((list) => (
          <article className="card acct-wish" key={list.id}>
            <header className="acct-wish__head">
              <span className="acct-wish__icon"><Icon name="heart" size={20} /></span>
              <h2>{list.name}</h2>
              <ActionMenu
                label={list.name}
                actions={[
                  { label: translate("acct.wishlist.open"), onClick: () => onNavigate(routes.wishlistDetailPrefix + list.id) },
                  { label: translate("acct.wishlist.rename"), onClick: () => setModal({ mode: "rename", list }) },
                  { label: translate("acct.delete"), danger: true, onClick: () => setModal({ mode: "delete", list }) },
                ]}
              />
            </header>
            <p>
              {list.reminderOn ? (
                <StatusChip tone="info">{translate("acct.wishlist.reminderOn", { date: dateOnly(list.reminderOn) })}</StatusChip>
              ) : (
                <span className="muted">{translate("acct.wishlist.noReminder")}</span>
              )}
            </p>
            <Button variant="secondary" icon="arrow" onClick={() => onNavigate(routes.wishlistDetailPrefix + list.id)}>
              {translate("acct.wishlist.open")}
            </Button>
          </article>
        ))}
      </div>
      <CardListFooter list={list} />
      <ProductAlertManager onNavigate={onNavigate} />
      <ShoppingSuggestions onNavigate={onNavigate} />

      {modal?.mode === "create" && (
        <Modal title={translate("acct.wishlist.create")} size="sm" onClose={close}>
          <WishlistNameForm
            submitLabel={translate("acct.wishlist.create")}
            onCancel={close}
            onSave={async (name) => {
              const result = await allApi.wishlists.create({ name });
              toast.success(translate("acct.wishlist.created"));
              setModal(null);
              onNavigate(routes.wishlistDetailPrefix + result.data.id);
            }}
          />
        </Modal>
      )}
      {modal?.mode === "rename" && (
        <Modal title={translate("acct.wishlist.rename")} size="sm" onClose={close}>
          <WishlistNameForm
            initialName={modal.list.name}
            submitLabel={translate("acct.wishlist.saveChanges")}
            onCancel={close}
            onSave={async (name) => {
              await allApi.wishlists.rename(modal.list.id, { name });
              toast.success(translate("acct.wishlist.renamed"));
              setModal(null);
              refresh();
            }}
          />
        </Modal>
      )}
      {modal?.mode === "delete" && (
        <ConfirmDialog
          title={translate("acct.wishlist.deleteTitle", { name: modal.list.name })}
          message={translate("acct.wishlist.deleteConfirm")}
          confirmLabel={translate("acct.delete")}
          onClose={() => setModal(null)}
          onConfirm={async () => {
            await allApi.wishlists.remove(modal.list.id);
            toast.success(translate("acct.wishlist.deleted"));
            refresh();
          }}
        />
      )}
    </AccountPageLayout>
  );
}
