import { useEffect, useRef, useState } from "react";
import { allApi } from "../../api/allApi";
import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { Icon } from "../Icon";

export function HeaderSearch({ search, onSearchChange, onNavigate, onOpen }) {
  const area = useRef(null);
  const [open, setOpen] = useState(false);
  const [suggestions, setSuggestions] = useState([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const outside = (event) => {
      if (!area.current?.contains(event.target)) setOpen(false);
    };
    const escape = (event) => {
      if (event.key === "Escape") setOpen(false);
    };
    document.addEventListener("pointerdown", outside);
    document.addEventListener("keydown", escape);
    return () => {
      document.removeEventListener("pointerdown", outside);
      document.removeEventListener("keydown", escape);
    };
  }, []);

  useEffect(() => {
    const query = search.trim();
    if (!query) {
      setSuggestions([]);
      setLoading(false);
      return undefined;
    }
    let active = true;
    setLoading(true);
    const timer = setTimeout(() => {
      allApi.browse
        .products({ query, page: 1, pageSize: 5 })
        .then((result) => {
          if (active) setSuggestions(result.data.items || []);
        })
        .catch(() => {
          if (active) setSuggestions([]);
        })
        .finally(() => {
          if (active) setLoading(false);
        });
    }, 220);
    return () => {
      active = false;
      clearTimeout(timer);
    };
  }, [search]);

  const goToSearch = () => {
    setOpen(false);
    onNavigate(
      search.trim()
        ? routes.productSearchPrefix + encodeURIComponent(search.trim())
        : routes.products,
    );
  };

  return (
    <div className="header-search-area" ref={area}>
      <form
        className="header-search"
        role="search"
        onSubmit={(event) => {
          event.preventDefault();
          goToSearch();
        }}
      >
        <label className="sr-only" htmlFor="market-search">
          {translate("nav.search")}
        </label>
        <Icon name="search" size={20} />
        <input
          id="market-search"
          type="search"
          inputMode="search"
          enterKeyHint="search"
          maxLength={160}
          value={search}
          placeholder={translate("nav.searchPlaceholder")}
          autoComplete="off"
          aria-autocomplete="list"
          aria-expanded={open && Boolean(search.trim())}
          aria-controls="market-search-suggestions"
          onFocus={() => {
            setOpen(true);
            onOpen?.();
          }}
          onChange={(event) => {
            onSearchChange(event.target.value);
            setOpen(true);
          }}
        />
        <button type="submit" className="header-search__submit" aria-label={translate("nav.search")}>
          <Icon name="arrow" size={18} />
        </button>
      </form>
      {open && search.trim() && (
        <div
          className="header-search-suggestions"
          id="market-search-suggestions"
          role="listbox"
          aria-label={translate("nav.suggestions")}
        >
          {loading && <p className="header-search-suggestions__status">{translate("nav.searching")}</p>}
          {!loading &&
            suggestions.map((product) => (
              <button
                key={product.productVariantId || product.productId}
                type="button"
                role="option"
                aria-selected="false"
                onClick={() => {
                  setOpen(false);
                  onNavigate(routes.productPagePrefix + product.productId);
                }}
              >
                <span className="header-search-suggestions__name">{product.name}</span>
                <span className="header-search-suggestions__meta">
                  {product.shopName || translate("nav.localShop")}
                </span>
              </button>
            ))}
          {!loading && !suggestions.length && (
            <p className="header-search-suggestions__status">{translate("nav.noMatches")}</p>
          )}
          <button className="header-search-suggestions__all" type="button" onClick={goToSearch}>
            {translate("nav.results", { value: search.trim() })}
          </button>
        </div>
      )}
    </div>
  );
}
