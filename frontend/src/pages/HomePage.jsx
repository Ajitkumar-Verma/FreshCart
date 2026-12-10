import { useEffect, useState } from "react";
import { freshcartApi } from "../apis/freshcartApi";
import { Button } from "../components/ui/Button";
import { Card } from "../components/ui/Card";
import { routes } from "../constants/routes";
import { toast } from "../features/toast";

const categoryIcons = ["🍎", "🥕", "🥬", "🍊", "🥑", "🥔", "🍇", "🌽"];

export function HomePage({ onNavigate }) {
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(true);
  const [revision, setRevision] = useState(0);

  useEffect(() => {
    let active = true;
    setLoading(true);
    freshcartApi
      .listCategories()
      .then((result) => {
        if (active) setCategories(result.data || []);
      })
      .catch((exception) => {
        if (active) toast.error(exception.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [revision]);

  const openCategory = (categoryId) =>
    onNavigate(routes.categoryPagePrefix + categoryId);
  const openCategoryFromKeyboard = (event, categoryId) => {
    if (event.key === "Enter" || event.key === " ") {
      event.preventDefault();
      openCategory(categoryId);
    }
  };

  return (
    <>
      <section className="hero">
        <div>
          <p className="eyebrow">FRESH FROM LOCAL SHOPS</p>
          <h1>
            Good food,
            <br />
            <em>picked fresh.</em>
          </h1>
          <p className="hero__copy">
            Discover seasonal fruits and vegetables from shops near you,
            delivered with care.
          </p>
          <Button onClick={() => onNavigate(routes.products)}>
            Explore produce <span>→</span>
          </Button>
        </div>
        <div className="hero__art" aria-hidden="true">
          <span className="hero__sun" />
          <span className="hero__fruit hero__fruit--one">🍊</span>
          <span className="hero__fruit hero__fruit--two">🍐</span>
          <span className="hero__fruit hero__fruit--three">🥬</span>
        </div>
      </section>
      <section className="section home-categories">
        <div className="section-heading">
          <div>
            <p className="eyebrow">A LITTLE INSPIRATION</p>
            <h2>Shop by what feels good.</h2>
            <p className="muted">
              Choose a category to browse fresh products from local shops.
            </p>
          </div>
          <button
            className="text-button"
            onClick={() => onNavigate(routes.products)}
          >
            View all products →
          </button>
        </div>
        {loading && (
          <p className="muted" role="status">
            Loading categories…
          </p>
        )}
        {!loading && categories.length > 0 && (
          <div className="category-grid">
            {categories.map((category, index) => (
              <Card
                className="home-category-card"
                key={category.id}
                role="link"
                tabIndex={0}
                aria-label={`Browse ${category.name} products`}
                onClick={() => openCategory(category.id)}
                onKeyDown={(event) =>
                  openCategoryFromKeyboard(event, category.id)
                }
              >
                <span className="category-icon" aria-hidden="true">
                  {categoryIcons[index % categoryIcons.length]}
                </span>
                <h3>{category.name}</h3>
              </Card>
            ))}
          </div>
        )}
        {!loading && categories.length === 0 && (
          <div className="empty-state">
            Categories will appear here when they’re available.
            <div>
              <Button
                variant="secondary"
                onClick={() => setRevision((value) => value + 1)}
              >
                Refresh categories
              </Button>
            </div>
          </div>
        )}
        <section
          className="home-catalog-info"
          aria-labelledby="home-catalog-info-title"
        >
          <div className="home-catalog-info__intro">
            <p className="eyebrow">SHOPPING LOCAL MADE SIMPLE</p>
            <h2 id="home-catalog-info-title">Good food, easy to find.</h2>
            <p>
              FreshCart brings products from local shops into one easy place.
              Browse a category, check the details, and choose what works for
              your home.
            </p>
          </div>
          <div className="home-catalog-info__steps">
            <article>
              <span>01</span>
              <h3>Browse categories</h3>
              <p>Open a category to see products local shops have listed.</p>
            </article>
            <article>
              <span>02</span>
              <h3>Check product details</h3>
              <p>
                Review pack size, price, availability and GST on each product.
              </p>
            </article>
            <article>
              <span>03</span>
              <h3>Choose how to buy</h3>
              <p>
                Add products to your cart or buy one directly, then select
                delivery and payment at checkout.
              </p>
            </article>
          </div>
          <div className="home-before-shop">
            <h3>Before you shop</h3>
            <div className="home-before-shop__grid">
              <article>
                <strong>Delivery</strong>
                <p>
                  Available delivery dates, time windows and fees are confirmed
                  at checkout.
                </p>
              </article>
              <article>
                <strong>Prices and GST</strong>
                <p>
                  Product prices include GST. Review the tax breakdown in your
                  order summary and invoice.
                </p>
              </article>
              <article>
                <strong>Your order</strong>
                <p>
                  Buy a product directly or add several products to your cart
                  before checkout.
                </p>
              </article>
              <article>
                <strong>Local availability</strong>
                <p>
                  Product stock and delivery options depend on the shop and your
                  delivery address.
                </p>
              </article>
            </div>
          </div>
        </section>
        <div className="home-shop-link">
          <Button variant="secondary" onClick={() => onNavigate(routes.shops)}>
            Explore all local shops
          </Button>
        </div>
      </section>
    </>
  );
}
