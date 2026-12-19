import { apiRoutes } from "../constants/api";
import { useResource } from "../hooks/useResource";
import { CategoryIcon } from "../components/catalog/CategoryIcon";
import { Icon } from "../components/ui/Icon";
import { routes } from "../constants/routes";
import { translate } from "../translations";

export function HomePage({ onNavigate }) {
  const { data, loading, error, refresh } = useResource(apiRoutes.categories, { errorPage: false });
  const categories = data || [];

  return (
    <div className="storefront-home">
      <section className="storefront-hero" aria-labelledby="storefront-title">
        <div className="storefront-hero__content">
          <p className="storefront-hero__eyebrow">
            <span aria-hidden="true" /> {translate("home.eyebrow")}
          </p>
          <h1 id="storefront-title">{translate("home.title")}</h1>
          <p className="storefront-hero__description">{translate("home.description")}</p>
          <div className="storefront-hero__actions">
            <button className="button button--primary" onClick={() => onNavigate(routes.products)}>
              {translate("home.browse")} <Icon name="arrow" size={19} />
            </button>
            <button className="storefront-hero__secondary" onClick={() => onNavigate(routes.shops)}>
              {translate("home.shops")}
            </button>
          </div>
        </div>
        <div className="storefront-hero__media">
          <img
            src="/freshcart-harvest-v1.jpg"
            alt={translate("home.imageAlt")}
            width="1536"
            height="1024"
            fetchPriority="high"
          />
        </div>
      </section>

      <section className="storefront-categories" aria-labelledby="category-title">
        <div className="storefront-section-heading">
          <div>
            <p className="storefront-kicker">{translate("home.categoryKicker")}</p>
            <h2 id="category-title">{translate("home.categoryTitle")}</h2>
          </div>
          <button className="storefront-link" onClick={() => onNavigate(routes.products)}>
            {translate("home.allProducts")} <Icon name="arrow" size={18} />
          </button>
        </div>
        {loading && <p className="muted" role="status">{translate("home.loading")}</p>}
        {!loading && categories.length > 0 && (
          <div className="storefront-category-grid">
            {categories.map((category) => (
              <button
                key={category.id}
                className="storefront-category"
                onClick={() => onNavigate(routes.categoryPagePrefix + category.id)}
              >
                <CategoryIcon name={category.name} />
                <span className="storefront-category__name">{category.name}</span>
                <Icon name="chevronRight" size={18} />
              </button>
            ))}
          </div>
        )}
        {!loading && categories.length === 0 && (
          <div className="empty-state">
            <p>{error ? translate("home.loadError") : translate("home.noCategories")}</p>
            <button className="button button--secondary" onClick={refresh}>
              {translate("home.refresh")}
            </button>
          </div>
        )}
      </section>

      <section className="storefront-guide" aria-labelledby="guide-title">
        <div>
          <p className="storefront-kicker">{translate("home.guideKicker")}</p>
          <h2 id="guide-title">{translate("home.guideTitle")}</h2>
        </div>
        <div className="storefront-guide__steps">
          {["browse", "compare", "checkout"].map((step, index) => (
            <article key={step}>
              <span className="storefront-guide__number">0{index + 1}</span>
              <h3>{translate("home." + step + "Title")}</h3>
              <p>{translate("home." + step + "Description")}</p>
            </article>
          ))}
        </div>
      </section>
    </div>
  );
}
