import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { cartEvents } from "../features/cartSelection";
export function useCartCount(userId) {
  const [count, setCount] = useState(0);
  useEffect(() => {
    let active = true,
      revision = 0;
    setCount(0);
    const load = async () => {
      const current = ++revision;
      try {
        const result = await allApi.cart.get();
        if (active && current === revision)
          setCount(
            result.data.items.reduce(
              (total, item) => total + Number(item.quantity),
              0,
            ),
          );
      } catch {
        /* The request layer reports failures. */
      }
    };
    if (userId) load();
    const unsubscribe = cartEvents.subscribe(() => {
      if (userId) load();
    });
    return () => {
      active = false;
      unsubscribe();
    };
  }, [userId]);
  return count;
}
