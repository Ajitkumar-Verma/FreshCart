import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { customerApi } from "../../api/customerApi";
import { AccountPageLayout } from "../../components/account/AccountPageLayout";
import { ProductImage } from "../../components/catalog/ProductImage";
import { ActionMenu } from "../../components/ActionMenu";
import { Button } from "../../components/Button";
import { CardListControls, CardListFooter } from "../../components/CardListControls";
import { ConfirmDialog } from "../../components/ConfirmDialog";
import { EmptyState } from "../../components/EmptyState";
import { TextInput } from "../../components/FormField";
import { Modal } from "../../components/Modal";
import { Skeleton } from "../../components/Skeleton";
import { StatusChip } from "../../components/StatusChip";
import { routes } from "../../config/routes";
import { WishlistAddProductForm } from "../../forms/WishlistAddProductForm";
import { WishlistNameForm } from "../../forms/WishlistNameForm";
import { useListQuery } from "../../hooks/useListQuery";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";
import { money } from "../../utils/format";
import { toast } from "../../utils/toast";

/** One wishlist: its saved products as cards. `initial` ("rename" or "add") opens a modal for the older routes. */
export function WishlistDetailsPage({ wishlistId, onNavigate, initial }) {
  const lists = useResource(`/api/wishlists/${wishlistId}`, { errorPage: false });
  const products = useListQuery(`/api/wishlists/${wishlistId}/items/page`, { sort: "addedAt", direction: "desc", errorPage: false });
  const [modal, setModal] = useState(initial || null);
  const [removing, setRemoving] = useState(null);
  const [busy, setBusy] = useState(false);
  const [quantities, setQuantities] = useState({});
  const list = lists.data || null;
  const items = products.items;
  const loading = (lists.loading && !lists.data) || (products.loading && !items.length && !products.error);
  const narrowed = Boolean(products.query);
  const itemsKey = items.map((item) => item.productId + ":" + item.quantity).join("|");

  useEffect(() => {
    setQuantities(Object.fromEntries(items.map((item) => [item.productId, String(item.quantity || 1)])));
  }, [itemsKey]);

  const close = () => {
    setModal(null);
    if (initial) onNavigate(routes.wishlistDetailPrefix + wishlistId);
  };
  const reload = () => {
    lists.refresh();
    products.reload();
  };
  const addItemToCart = async (item) => {
    if (!item.isAvailable) return false;
    let variantId = item.productVariantId;
    if (!variantId) {
      const { data: product } = await allApi.products.get(item.productId);
      variantId = product?.productVariantId;
    }
    if (!variantId) throw new Error(translate("acct.wishlist.unavailable"));
    await customerApi.addCartItem(variantId, { quantity: item.quantity || 1 });
    return true;
  };
  const saveQuantity = async (item) => {
    const quantity = Number(quantities[item.productId]);
    const restore = () => setQuantities((current) => ({ ...current, [item.productId]: String(item.quantity || 1) }));
    if (!Number.isFinite(quantity) || quantity < 0.001 || quantity > 9999999) {
      restore();
      toast.error(translate("acct.wishlist.quantityRange"));
      return;
    }
    if (quantity === Number(item.quantity || 1)) return;
    try {
      await allApi.wishlists.updateItemQuantity(wishlistId, item.productId, { quantity });
      products.reload();
      toast.success(translate("acct.wishlist.quantitySaved"));
    } catch {
      restore();
    }
  };
  const addAllToCart = async () => {
    if (busy || !products.totalCount) return;
    setBusy(true);
    let added = 0;
    try {
      // Every saved product is added, not only the page on screen, so the whole list is read once.
      const saved = (await allApi.wishlists.items(wishlistId)).data || [];
      for (const item of saved) {
        try {
          if (await addItemToCart(item)) added += 1;
        } catch {
          /* Keep processing the other saved products that are still available. */
        }
      }
      if (added) toast.success(translate("acct.wishlist.addedToCart", { count: added }));
      else toast.error(translate("acct.wishlist.noneAvailable"));
    } finally {
      setBusy(false);
    }
  };

  return (
    <AccountPageLayout
      eyebrow={translate("acct.wishlist.title")}
      title={list?.name || translate("acct.wishlist.single")}
      subtitle={list ? translate("acct.wishlist.count", { count: products.totalCount }) : undefined}
      actions={
        <>
          <Button variant="ghost" icon="arrowLeft" onClick={() => onNavigate(routes.wishlists)}>{translate("acct.wishlist.all")}</Button>
          {list && (
            <>
              <Button variant="secondary" icon="edit" onClick={() => setModal("rename")}>{translate("acct.wishlist.rename")}</Button>
              <Button variant="secondary" icon="plus" onClick={() => setModal("add")}>{translate("acct.wishlist.addProduct")}</Button>
              <Button icon="cart" loading={busy} disabled={!products.totalCount} onClick={addAllToCart}>
                {translate("acct.wishlist.addAll")}
              </Button>
            </>
          )}
        </>
      }
    >
      {loading && (
        <div className="acct-cards" aria-busy="true">
          {[0, 1, 2].map((index) => <Skeleton key={index} height={190} radius="18px" />)}
        </div>
      )}
      {!loading && !list && <EmptyState icon="heart" title={translate("acct.wishlist.missing")} />}
      {list && (products.totalCount > 0 || narrowed) && (
        <CardListControls
          list={products}
          title={translate("acct.wishlist.productsTitle")}
          sorts={[
            { value: "addedAt", label: translate("acct.wishlist.sortAdded") },
            { value: "name", label: translate("acct.wishlist.sortProduct") },
            { value: "price", label: translate("acct.wishlist.sortPrice") },
          ]}
        />
      )}
      {!loading && list && !items.length && narrowed && <EmptyState icon="search" title={translate("table.noMatches")} />}
      {!loading && list && !items.length && !narrowed && !products.error && (
        <EmptyState icon="heart" hint={translate("acct.wishlist.noProducts")}>
          <Button icon="plus" onClick={() => setModal("add")}>{translate("acct.wishlist.addProduct")}</Button>
        </EmptyState>
      )}
      <div className="acct-cards acct-cards--items">
        {items.map((item) => (
          <article className="card acct-item" key={item.productId}>
            <button type="button" className="media-link" onClick={() => onNavigate(routes.productPagePrefix + item.productId)} aria-label={translate("catalog.viewProduct", { name: item.productName })}>
              <ProductImage src={item.imageUrl} name={item.productName} />
            </button>
            <div className="acct-item__body">
              <div className="acct-item__title">
                <button type="button" className="product-name-link" onClick={() => onNavigate(routes.productPagePrefix + item.productId)}>
                  {item.productName}
                </button>
                <ActionMenu
                  label={item.productName}
                  actions={[
                    { label: translate("acct.wishlist.viewProduct"), onClick: () => onNavigate(routes.productPagePrefix + item.productId) },
                    {
                      label: translate("catalog.add"),
                      disabled: busy || !item.isAvailable,
                      onClick: async () => {
                        setBusy(true);
                        try {
                          await addItemToCart(item);
                          toast.success(translate("acct.wishlist.addedToCart", { count: 1 }));
                        } catch {
                          /* The shared toast reports the failure. */
                        } finally {
                          setBusy(false);
                        }
                      },
                    },
                    { label: translate("acct.wishlist.remove"), danger: true, onClick: () => setRemoving(item) },
                  ]}
                />
              </div>
              <p>
                {item.isAvailable ? (
                  <strong className="acct-item__price">{money(item.price, item.currencyCode)}</strong>
                ) : (
                  <StatusChip tone="warning">{translate("acct.wishlist.unavailableChip")}</StatusChip>
                )}
              </p>
              <label className="acct-item__quantity">
                <span className="muted">{translate("acct.wishlist.quantity")}</span>
                <TextInput
                  className="input saved-basket-quantity"
                  type="number"
                  inputMode="decimal"
                  min="0.001"
                  max="9999999"
                  step="0.001"
                  aria-label={translate("acct.wishlist.quantityOf", { name: item.productName })}
                  value={quantities[item.productId] ?? String(item.quantity || 1)}
                  onChange={(event) => setQuantities((current) => ({ ...current, [item.productId]: event.target.value }))}
                  onBlur={() => saveQuantity(item)}
                  onKeyDown={(event) => {
                    if (event.key === "Enter") event.currentTarget.blur();
                  }}
                />
              </label>
            </div>
          </article>
        ))}
      </div>
      {list && <CardListFooter list={products} />}

      {modal === "rename" && list && (
        <Modal title={translate("acct.wishlist.rename")} size="sm" onClose={close}>
          <WishlistNameForm
            initialName={list.name}
            submitLabel={translate("acct.wishlist.saveChanges")}
            onCancel={close}
            onSave={async (name) => {
              await allApi.wishlists.rename(wishlistId, { name });
              toast.success(translate("acct.wishlist.renamed"));
              lists.refresh();
              close();
            }}
          />
        </Modal>
      )}
      {modal === "add" && (
        <Modal title={translate("acct.wishlist.addProduct")} size="sm" onClose={close}>
          <WishlistAddProductForm
            wishlistId={wishlistId}
            onCancel={close}
            onSaved={() => {
              reload();
              close();
            }}
          />
        </Modal>
      )}
      {removing && (
        <ConfirmDialog
          title={translate("acct.wishlist.removeTitle", { name: removing.productName })}
          message={translate("acct.wishlist.removeConfirm")}
          confirmLabel={translate("acct.wishlist.remove")}
          onClose={() => setRemoving(null)}
          onConfirm={async () => {
            await allApi.wishlists.removeItem(wishlistId, removing.productId);
            toast.success(translate("acct.wishlist.removed"));
            reload();
          }}
        />
      )}
    </AccountPageLayout>
  );
}
