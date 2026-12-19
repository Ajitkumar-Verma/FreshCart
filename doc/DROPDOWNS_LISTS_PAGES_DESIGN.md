# Dropdowns, lists and pages: design

Status: the design the FreshCart web client implements; what is still open (server paging of most management lists, a few forms, browser verification) is in the [implementation plan](IMPLEMENTATION_PLAN.md) and the [migration plan](MIGRATION_PLAN.md). It adapts DineOps' design of the same name to a multi-shop marketplace. Routes are hash routes defined in `FreshCart-UI/src/config/routes.js`.

## Decisions

| # | Question | Decision |
| --- | --- | --- |
| 1 | Where dropdown values live | Editable option lists (categories, delivery slots, shop and branch lists, states) come from the API and its tables. Code-owned values (order, payment, refund and return states, roles) are constants shared by API and client. No list of values is written into a page. |
| 2 | Maintaining options | Categories by platform administrators; branches, zones, slots by the shop's authorized team; never deleted, soft-deleted and hidden instead. |
| 3 | Paging, sorting, searching | The API pages, sorts and filters every list that can grow (1-100 rows, 20 by default). Pages read them with `usePagedResource` and `Pager`. |
| 4 | Crowded pages | Nothing shows everything on one page. Each feature has its own route; adding, editing, deleting and viewing details happen in modals over that page. Management has one screen per feature in a sidebar layout (`ManagementLayout`, `config/managementNav.js`). |
| 5 | Wide grids | Phones first: `DataTable` shows each row as a card below 640 px and a table on wider screens. |
| 6 | Phone use | The phone layout is the base: compact navigation, centred modals, dropdowns below the field, folding filters, 44 px touch targets. See [Frontend standards](FRONTEND_STANDARDS.md#mobile-first-responsive-design). |
| 7 | Dates and times | `DatePicker` and `DateTimePicker`; delivery dates are calendar days, slot times are shop-local windows, stored and exchanged in UTC where an instant is meant. |

## 1. Dropdowns

- Every dropdown is the searchable `components/Select.jsx`.
- Categories, shops, branches, delivery slots and states are loaded from the API; the shop's own products, branches and team come from shop-scoped endpoints so a shop sees only its own options.
- A record's current value stays selectable even when it has been hidden or deactivated.
- Labels come from translations by code where there is one, falling back to the API name.

## 2. Lists

| List | Source | Filters | Sorts |
| --- | --- | --- | --- |
| Products (storefront) | `GET api/products/page` | search, category, shop, price range, available only | server-allowed sorts |
| My orders | `GET api/orders/page` | search, status | newest first |
| Customer orders (administrator) | `GET api/orders/search/page` | order number, customer, product | newest first |
| Team candidates | `GET api/shops/{shopId}/memberships/candidates/page` | name or email | name |
| Shop products, inventory, coupons, branches, zones, slots, shop orders, returns, support cases | their shop-scoped endpoints; these return whole arrays and the screen searches them (migration plan item 4) | search and status where the endpoint supports it | the endpoint's allowed sorts |
| Notifications, refunds, disputes, review reports, order emails, audit logs, users | their endpoints | status, search, date range where supported | newest first |

- Every management list shares one header (see the list header rule in [Frontend standards](FRONTEND_STANDARDS.md#mobile-first-responsive-design)): title and records chip, search, **Filters**, scope selects with the label inside the select and the primary Add button, in one aligned row on a wide card and wrapping on narrower ones.
- Filters sit behind a **Filters** button that shows how many are in use; they update as fields change (search after a short pause) and go back to page 1; **Clear filters** restores the full list.
- Each page answers items, page, page size and whether more exist; `Pager` shows previous and next.
- No rows shows "No data available" with the page's hint; filters with no matches show "No matches".
- Only products, the customer's orders, administrator order search and shop member candidates are server-paged today (`usePagedResource`, `Pager`). The other lists return whole arrays and are tracked in the [migration plan](MIGRATION_PLAN.md); they move to server paging one at a time.

## 3. One job per page

### Storefront, account and order routes

| Area | Route keys (`config/routes.js`) | Page | Modals and dialogs |
| --- | --- | --- | --- |
| Public | `home`, `products`, `products:<search>`, `product:<id>`, `category:<id>`, `shops`, `shop-products:<shopId>:<name>` | Home, Products, Product details, Category products, Shops | Add to cart, save to wishlist, product alerts, report a review |
| Sign-in | `sign-in`, `forgot-password`, `reset-password`, `verify-email` | Sign in and register (`AuthPage`), forgot and reset password, verify email | none |
| Checkout | `cart`, `buy-now`, `checkout`, `order-summary:<orderId>` | Cart, Buy now, Checkout, Order summary | Save for later, choose or add an address, remove item (confirm), cancel Buy now (confirm) |
| Orders | `orders`, `order:<orderId>`, `invoice:<orderId>` | My orders, Order details, Invoice and revision history | Cancel order (confirm), refund, dispute, return, quality issue, review, support case, substitution approval |
| Account | `profile`, `profile-edit`, `profile-picture`, `profile-picture-remove`, `profile-password`, `profile-email`, `profile-sessions` | Profile and its edit, picture, password, email and sessions pages | Edit profile, change picture, remove picture (confirm), change password, end session (confirm) |
| Addresses | `addresses`, `address-new`, `address:<id>`, `address-edit:<id>`, `address-delete:<id>`, `address-default:<id>` | Address book plus add, details, edit, delete and set-default routes | Address form, delete (confirm) |
| Wishlists | `wishlists`, `wishlist-new`, `wishlist:<id>`, `wishlist-edit:<id>`, `wishlist-add:<id>` | Wishlists, details, editor, add product | Create, rename, delete (confirm), add product, reminders |
| Rewards and notices | `/profile/rewards`, `notifications` | Rewards wallet, Notifications | Delete a notification (confirm) |
| System | `error` | Error page (**Try again**, **Go to home**) | none |

Account pages sit in `AccountLayout`, public and sign-in pages in `PublicLayout`, everything else customer-facing in `StorefrontLayout`; `config/layouts.js` chooses the layout from the route.

### Management screens

`ManagementLayout` shows a sidebar (collapsible, a drawer on phones) built from `config/managementNav.js`; each entry is one route and one screen rendered by `ManagementPage`. `visibleScreens(roles)` hides what the role may not open; the API stays the authority. Each list screen uses `EntityManager`: a `DataTable` with search, an **Add** button and one `ActionMenu` per row (view details, edit, extra actions, delete). Add, edit, details and extra actions open in a `Modal`; deletes ask in `ConfirmDialog`.

| Group | Screen (route key) | Who |
| --- | --- | --- |
| Overview | Overview (`management`) | shop team, administrator |
| Shop | Shops (`admin-shops`), Branches (`admin-branches`), Team (`admin-team`), Readiness (`admin-readiness`) | shop team, administrator |
| Catalog | Products (`admin-products`, and `manage-product:<id>[:section]` for one product's variants, images, tax and reviews), Categories (`admin-categories`), Inventory (`admin-inventory`) | products and inventory: shop team; categories: administrator |
| Sales | Shop orders (`admin-shop-orders`), Customer orders (`admin-orders`, and `manage-order:<id>`), Returns (`admin-returns`), Support (`admin-support`), Delivery zones (`admin-delivery-zones`), Delivery slots (`admin-delivery-slots`), Coupons (`admin-coupons`), Loyalty (`admin-loyalty`), GST settings (`admin-tax`) | shop team; customer orders: administrator; coupons: shop owner or administrator |
| Insight | Reports (`admin-reports`) | shop team, administrator |
| Platform | Users (`admin-users`), Refunds (`admin-refunds`), Disputes (`admin-disputes`), Review moderation (`admin-reviews`), Review visibility (`admin-review-visibility`), Order emails (`admin-emails`), Audit log (`admin-audit`) | administrator |

- A modal's form is a `ValidatedForm`; after a successful save the modal closes, a toast shows the result and the list refreshes.
- Small confirmations (delete, cancel, remove, deactivate) use `ConfirmDialog`.
- Every modal is a dialog centred on the screen, on phones too.

## 4. Errors, empty data and field messages

These follow [Frontend standards](FRONTEND_STANDARDS.md): a failed first load opens the error page, a failed save shows its message inside the form above the buttons, rejected fields show messages under the field, empty data shows "No data available".

## Phases

| Phase | Change | API change | Status |
| --- | --- | --- | --- |
| A | Folder structure, shared primitives and design tokens (`styles`, `components`, `layouts`, `forms`) | none | Done |
| B | One route per feature with add, edit, delete and details in modals | none | Done for management; address and wishlist keep their own routes beside the modals |
| C | Server paging for the management lists that still return arrays | paged endpoints with the shared page query | Open |
| D | Searchable `Select` everywhere, `DatePicker` and `DateTimePicker`, translations for every string | none | `Select`, `DatePicker` and `DateTimePicker` are in place; string audit open |
