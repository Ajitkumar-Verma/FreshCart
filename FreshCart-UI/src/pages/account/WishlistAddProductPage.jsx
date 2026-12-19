import { WishlistDetailsPage } from "./WishlistDetailsPage";

/** Older route (wishlist-add:id): the wishlist with the add-product modal open. */
export function WishlistAddProductPage({ wishlistId, onNavigate }) {
  return <WishlistDetailsPage wishlistId={wishlistId} onNavigate={onNavigate} initial="add" />;
}
