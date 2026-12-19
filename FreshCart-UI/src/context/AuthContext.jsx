import { createContext, useCallback, useContext, useEffect, useMemo, useState } from "react";
import { authStorage } from "../api/freshcartApi";

const AuthContext = createContext({
  auth: null,
  userId: null,
  roles: [],
  isAuthenticated: false,
  isAdmin: false,
  isShopMember: false,
  signOut() {},
});

const shopRoles = ["ShopOwner", "ShopStaff", "ShopManager"];

export function AuthProvider({ children }) {
  const [auth, setAuth] = useState(() => authStorage.read());
  useEffect(() => authStorage.subscribe(setAuth), []);
  const signOut = useCallback(() => authStorage.clear(), []);
  const value = useMemo(() => {
    const roles = auth?.roles || [];
    return {
      auth,
      userId: auth?.userId ?? null,
      roles,
      isAuthenticated: Boolean(auth?.accessToken),
      isAdmin: roles.includes("PlatformAdmin"),
      isShopMember: roles.some((role) => shopRoles.includes(role)),
      signOut,
    };
  }, [auth, signOut]);
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  return useContext(AuthContext);
}
