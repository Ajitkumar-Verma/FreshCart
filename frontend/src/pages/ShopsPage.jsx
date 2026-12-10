import { useEffect, useState } from "react";
import { freshcartApi } from "../apis/freshcartApi";
import { Card } from "../components/ui/Card";
export function ShopsPage({ onNavigate }) {
  const [shops, setShops] = useState([]);
  useEffect(() => {
    freshcartApi
      .listShops()
      .then((result) => setShops(result.data || []))
      .catch(() => setShops([]));
  }, []);
  const openShop = (shop) =>
    onNavigate(
      "shop-products:" +
        shop.id +
        ":" +
        encodeURIComponent(shop.name || "Local shop"),
    );
  const openShopFromKeyboard = (event, shop) => {
    if (event.key === "Enter" || event.key === " ") {
      event.preventDefault();
      openShop(shop);
    }
  };
  return (
    <section className="section">
      <p className="eyebrow">NEARBY & INDEPENDENT</p>
      <h1>Meet your local shops.</h1>
      <div className="shop-grid">
        {shops.map((shop) => (
          <Card
            key={shop.id}
            className="shop-card"
            role="link"
            tabIndex={0}
            aria-label={`Browse products from ${shop.name}`}
            onClick={() => openShop(shop)}
            onKeyDown={(event) => openShopFromKeyboard(event, shop)}
          >
            <div className="shop-avatar">{shop.name?.slice(0, 1) || "S"}</div>
            <h3>{shop.name}</h3>
            <p className="muted">
              {shop.description || "Fresh produce, close to home."}
            </p>
            <span className="status-pill">Open today</span>
          </Card>
        ))}
      </div>
      {!shops.length && (
        <div className="empty-state">
          Approved local shops will appear here.
        </div>
      )}
    </section>
  );
}
