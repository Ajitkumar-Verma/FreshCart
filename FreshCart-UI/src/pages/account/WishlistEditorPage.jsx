import { routes } from "../../config/routes";
import { WishlistDetailsPage } from "./WishlistDetailsPage";
import { WishlistsPage } from "./WishlistsPage";

/** Older routes: wishlist-new opens the create modal; wishlist-edit:id the rename modal on that wishlist. */
export function WishlistEditorPage({ wishlistId, onNavigate }) {
  return wishlistId ? (
    <WishlistDetailsPage wishlistId={wishlistId} onNavigate={onNavigate} initial="rename" />
  ) : (
    <WishlistsPage onNavigate={onNavigate} initial={{ mode: "create" }} />
  );
}
