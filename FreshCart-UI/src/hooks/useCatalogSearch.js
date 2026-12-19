import { useEffect, useState } from "react";
import { routes } from "../config/routes";

function searchFromRoute(route) {
  if (!route.startsWith(routes.productSearchPrefix)) return "";
  try {
    return decodeURIComponent(route.slice(routes.productSearchPrefix.length));
  } catch {
    return "";
  }
}

/** Keeps the header search box in step with the product search route. */
export function useCatalogSearch(route, replaceRoute) {
  const [search, setSearch] = useState(() => searchFromRoute(route));
  useEffect(() => {
    if (route === routes.products || route.startsWith(routes.shopProductsPrefix)) setSearch("");
    else if (route.startsWith(routes.productSearchPrefix)) setSearch(searchFromRoute(route));
  }, [route]);
  const changeSearch = (value) => {
    setSearch(value);
    if (route === routes.products || route.startsWith(routes.productSearchPrefix)) {
      replaceRoute(
        value.trim()
          ? routes.productSearchPrefix + encodeURIComponent(value.trim())
          : routes.products,
      );
    }
  };
  return { search, setSearch, changeSearch };
}
