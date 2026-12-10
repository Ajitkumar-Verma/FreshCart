import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { WishlistNameForm } from "../components/wishlists/WishlistNameForm";
import { routes } from "../constants/routes";
import { toast } from "../features/toast";
export function WishlistEditorPage({ wishlistId, onNavigate }) {
  const [list, setList] = useState(null),
    [loaded, setLoaded] = useState(!wishlistId);
  useEffect(() => {
    if (!wishlistId) return;
    let active = true;
    allApi.wishlists
      .list()
      .then(({ data }) => {
        if (active)
          setList(data.find((item) => item.id === wishlistId) || null);
      })
      .catch(() => {})
      .finally(() => {
        if (active) setLoaded(true);
      });
    return () => {
      active = false;
    };
  }, [wishlistId]);
  const back = () =>
    onNavigate(
      wishlistId ? routes.wishlistDetailPrefix + wishlistId : routes.wishlists,
    );
  return (
    <section className="section">
      <button className="text-button" onClick={back}>
        Back to wishlists
      </button>
      <h1>{wishlistId ? "Edit wishlist" : "Create wishlist"}</h1>
      {!loaded ? (
        <p role="status">Loading wishlist…</p>
      ) : wishlistId && !list ? (
        <p>Wishlist is unavailable.</p>
      ) : (
        <WishlistNameForm
          initialName={list?.name || ""}
          submitLabel={wishlistId ? "Save changes" : "Create wishlist"}
          onCancel={back}
          onSave={async (name) => {
            const result = await (wishlistId
              ? allApi.wishlists.rename(wishlistId, { name })
              : allApi.wishlists.create({ name }));
            toast.success(
              wishlistId ? "Wishlist renamed." : "Wishlist created.",
            );
            onNavigate(
              routes.wishlistDetailPrefix + (wishlistId || result.data.id),
            );
          }}
        />
      )}
    </section>
  );
}
