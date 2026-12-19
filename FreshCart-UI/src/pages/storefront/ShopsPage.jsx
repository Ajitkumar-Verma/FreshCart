import { EmptyState } from "../../components/EmptyState";
import { Icon } from "../../components/Icon";
import { Skeleton } from "../../components/Skeleton";
import { StatusChip } from "../../components/StatusChip";
import { apiRoutes } from "../../config/api";
import { routes } from "../../config/routes";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations/index.js";

export function ShopsPage({ onNavigate }) {
  const { data, loading } = useResource(apiRoutes.shops);
  const shops = data || [];
  const openShop = (shop) =>
    onNavigate(routes.shopProductsPrefix + shop.id + ":" + encodeURIComponent(shop.name || translate("nav.localShop")));

  return (
    <section className="section">
      <header className="page-hero">
        <div>
          <p className="eyebrow">{translate("store.shops.kicker")}</p>
          <h1>{translate("store.shops.title")}</h1>
          <p className="muted">{translate("store.shops.description")}</p>
        </div>
      </header>
      {loading && !shops.length ? (
        <div className="shop-grid" aria-busy="true">
          {Array.from({ length: 6 }, (_, index) => (
            <div className="shop-card shop-card--skeleton" key={index} aria-hidden="true">
              <Skeleton width={56} height={56} radius="var(--radius-lg)" />
              <Skeleton width="60%" height={18} />
              <Skeleton width="90%" height={12} />
            </div>
          ))}
        </div>
      ) : shops.length ? (
        <div className="shop-grid">
          {shops.map((shop) => (
            <button
              type="button"
              key={shop.id}
              className="shop-card"
              aria-label={translate("store.shops.browse", { name: shop.name })}
              onClick={() => openShop(shop)}
            >
              <span className="shop-avatar" aria-hidden="true">{shop.name?.slice(0, 1) || "S"}</span>
              <h3>{shop.name}</h3>
              <p className="muted">{shop.description || translate("store.shops.fallback")}</p>
              <span className="shop-card__footer">
                <StatusChip tone="success">{translate("store.shops.open")}</StatusChip>
                <span className="shop-card__cta">
                  {translate("store.shops.visit")} <Icon name="arrow" size={16} />
                </span>
              </span>
            </button>
          ))}
        </div>
      ) : (
        <EmptyState icon="store" hint={translate("store.shops.none")} />
      )}
    </section>
  );
}
