import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
export function useAddress(addressId) {
  const [address, setAddress] = useState(null),
    [loading, setLoading] = useState(Boolean(addressId)),
    [error, setError] = useState("");
  useEffect(() => {
    let active = true;
    if (addressId)
      allApi.addresses
        .get(addressId)
        .then((result) => {
          if (active) setAddress(result.data);
        })
        .catch((exception) => {
          if (active) setError(exception.message);
        })
        .finally(() => {
          if (active) setLoading(false);
        });
    return () => {
      active = false;
    };
  }, [addressId]);
  return { address, loading, error };
}
