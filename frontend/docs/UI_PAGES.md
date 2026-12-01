# FreshCart UI pages

The initial shell is implemented in `src/main.jsx` with route keys in `src/constants/routes.js`. A production router can replace the small route switch without changing page components.

| Page | Purpose | API integration |
| --- | --- | --- |
| Home | Brand introduction and entry points | None |
| Products | Search and browse the catalog | Products and categories |
| Shops | Browse approved local shops | Shops |
| Cart | Review current basket and begin checkout | Cart |
| Orders | View customer order history | Orders |
| Profile | Edit the signed-in account and sign out | Account profile |
| Auth | Sign in or register | Login, register, refresh through the client |
| Shop desk | Visible to `ShopOwner` and `ShopStaff` roles; create products, create inventory rows, adjust stock | Shop mine, products, inventory, reports, shop orders |
| Admin centre | Visible to `PlatformAdmin`; create users and view active-user totals and role assignments | Users, shops, reports, audit, disputes, refunds, review reports |

The API client expects the ASP.NET API at `VITE_API_BASE_URL`, defaulting to `http://localhost:5089`. Every API response is read from the backend `ApiResponse<T>.data` envelope. A `401` automatically attempts one refresh-token rotation and retries the original request once.

The complete controller route surface is available through `src/apis/allApi.js` (users, categories, products/variants/images, shops/branches/memberships/inventory, cart, orders/payments/refunds/disputes, addresses, wishlists, reviews, notifications, coupons, delivery, reports, moderation, and account). Feature pages can import these grouped methods instead of composing URLs manually.

After signing in, the frontend reads the `roles` array returned by the API. Customers see the storefront. Shop owners and staff see `Shop desk`. Platform administrators see `Admin`; the users panel displays the active-user count, role counts, all user rows, and a form for creating Customer, ShopOwner, or ShopStaff accounts.

