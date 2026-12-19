import { CardListControls, CardListFooter } from "../../components/CardListControls";
import { EmptyState } from "../../components/EmptyState";
import { Icon } from "../../components/Icon";
import { Skeleton } from "../../components/Skeleton";
import { StatusChip } from "../../components/StatusChip";
import { apiRoutes } from "../../config/api";
import { routes } from "../../config/routes";
import { useListQuery } from "../../hooks/useListQuery";
import { translate } from "../../translations/index.js";

export function ShopsPage({ onNavigate }) {
  const list = useListQuery(apiRoutes.shops + "/page", { sort: "name", direction: "asc" });
  const shops = list.items;
  const loading = list.loading;
  const narrowed = Boolean(list.query);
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
      {(list.totalCount > 0 || narrowed) && (
        <CardListControls
          list={list}
          title={translate("nav.shops")}
          sorts={[
            { value: "name", label: translate("store.shops.sortName") },
            { value: "createdOn", label: translate("store.shops.sortNewest") },
          ]}
        />
      )}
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
      ) : narrowed ? (
        <EmptyState icon="search" title={translate("table.noMatches")} />
      ) : (
        <EmptyState icon="store" hint={translate("store.shops.none")} />
      )}
      <CardListFooter list={list} />
    </section>
  );
}
