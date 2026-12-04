# FreshCart project tour

FreshCart is an online market where customers buy produce from local shops. Each shop manages its products, stock, and delivery settings. A customer can check out once with items from several shops. FreshCart creates one customer order and a separate shop order for each participating shop.

To try the tour locally, follow the [Windows setup guide](GETTING_STARTED.md), then open [FreshCart](http://localhost:5173). A fresh database includes account roles. Add a demo shop and product before trying checkout.

## Page map

```mermaid
flowchart TD
    Home["Home"] --> Shop["Shop"]
    Home --> Local["Local shops"]
    Shop --> Category["Category results"]
    Home --> Account["Sign in or create an account"]
    Account --> Customer["Customer: Addresses, Cart, Orders, Wishlists, Notifications, Profile"]
    Account --> Staff["Shop owner or staff: Shop desk"]
    Account --> Admin["Platform administrator: Admin centre"]
    Staff --> ShopWork["Catalog, stock, delivery, shop orders, team, sales reports"]
    Admin --> PlatformWork["Users, approvals, moderation, reports, customer orders, email delivery"]
```

### Storefront and customer account

| Page | What you can do |
| --- | --- |
| **Home** | Use **Explore produce** to open the catalog. Select the FreshCart logo to return here. |
| **Shop** | Browse product cards and filter by search, category, price, or availability. Choose **+** on a card to add an item after signing in. |
| **Category results** | Choose a category card in **Shop** to browse items in that category. **All products** returns to the main catalog. |
| **Local shops** | See approved shops and read their descriptions. |
| **Sign in / Create an account** | Sign in with email and password or register a customer from the same screen. |
| **Addresses** | Add, edit, or remove delivery addresses and set a default. |
| **Cart** | Change quantities and choose an address, delivery date, and a branch and time window for each shop. Apply an optional coupon and choose cash on delivery or Razorpay. |
| **Orders** | See order and payment details, reorder available items, and cancel eligible orders. Delivered orders can offer product reviews, refund requests, and disputes. The server determines eligibility. |
| **Profile** | Open **View profile** from the avatar menu to edit your name, email, or phone, or to sign out. |

### Shop desk and Admin centre

| Area | Who can use it | What you can do |
| --- | --- | --- |
| **Shops & branches** | Shop desk and Admin centre | Manage shop and branch details. Platform administrators can approve or suspend shops. |
| **Products & media** | Shop desk and Admin centre | Create products, manage variants, and upload or link product images. |
| **Inventory** | Shop desk and Admin centre | Create stock rows for a branch and product variant, then adjust quantities. |
| **Delivery** | Shop desk and Admin centre | Set postal-code coverage, delivery fees, minimum order amounts, time windows, and capacity. |
| **Shop orders** | Shop desk and Admin centre | View orders for the selected shop and update their fulfillment status. |
| **Users** | Admin centre | View, edit, and deactivate user accounts. |
| **Categories and Coupons** | Admin centre | Manage catalog groupings and discount codes. |
| **Refunds, Disputes, and Moderation** | Admin centre | Record externally processed refunds, respond to disputes, resolve reported reviews, and manage review visibility. |
| **Audit logs and Reports** | Admin menu | Search recorded actions and review recent platform sales totals and order counts. |

Shop owners and authorized staff see **Shop desk**. Platform administrators see **Admin**. Available actions depend on the account and its [shop permissions](ARCHITECTURE.md#7-shop-access-and-data-boundaries). The [API reference](API_DOCUMENTATION.md) covers endpoints beyond this screen inventory.

## Hands-on walkthrough

Use a local test database and disposable accounts. Open a separate browser profile for the customer and shop owner, or sign out when switching roles.

### 1. Set up a shop

1. Follow the [administrator bootstrap guide](AUTHENTICATION.md#first-platform-administrator). In Swagger, authorize with the administrator’s access token and run `POST /api/users` with `email`, `password`, `displayName`, and `roleName` set to `ShopOwner`. Use a disposable email and a password of at least 12 characters. In the storefront, sign in as the administrator, open **Admin → Categories**, and add a category such as **Fruit**.
2. Sign in as the shop owner. In **Shop desk → Shops & branches**, create a shop such as **Demo Orchard** and add a branch. As the administrator, open **Admin**, then select **Shops & branches** and choose **Approve** for that shop.
3. As the owner, open **Products & media** and create a product such as **Apples** in **Fruit**. In **Inventory**, choose the branch and product variant, select **Create stock row**, then add a positive quantity with **Adjust**.
4. In **Delivery**, save a zone for a test postal code and a time window with spare capacity. Set a minimum order the demo cart can meet. The shop should now appear in **Local shops**.

### 2. Order as a customer

1. Select **Sign in → New here? Create an account**. In **Addresses**, save a test address using the delivery zone’s postal code.
2. Open **Shop**, find **Apples**, and select **+**. Open **Cart**, confirm the quantity, and choose the address, a delivery date, branch, and available time.
3. Choose **Cash on delivery** and select **Place order**. In **Orders**, open **Details & actions** and check the order number, delivery information, and pending cash payment.

### 3. Fulfill the order

1. As the shop owner, open **Shop desk → Shop orders**, select **Demo Orchard**, and find the test order.
2. Use **Update status** at each stage from **New** through **Confirmed**, **Preparing**, **Ready**, **Out for delivery**, and **Delivered**.
3. Return to the customer’s **Orders** page and check that the order shows **Delivered**.

```mermaid
sequenceDiagram
    participant C as Customer
    participant F as FreshCart
    participant S as Shop owner or staff
    C->>F: Add produce and choose delivery
    C->>F: Place cash-on-delivery order
    F-->>C: Show order in Orders
    F-->>S: Show items for this shop in Shop orders
    S->>F: Update fulfillment status
    F-->>C: Show updated status in Orders
```

If the product is missing, check shop approval, product and variant status, and branch stock. If checkout has no available time, check that the branch covers the address postal code and has capacity on the selected date.

## Newly connected screens

The storefront now includes product details/gallery/reviews and named wishlists. Cart lists eligible offers, lets you apply or remove one coupon, and shows the server-calculated delivery, discount and grand total. Orders → Details & actions shows historical purchaser and shipment information, payment/refund amounts and a status timeline; use Download invoice PDF or Print / Save as PDF there.

Notifications displays order updates with unread counts and read/delete actions. Sign-in links to Forgot password, emailed links open the reset form, and Profile includes Change password. Administrators can create accounts, configure platform fees, inspect customer order/payment details, confirm eligible COD receipts, and monitor email delivery. Shop operations include team membership, sales/popular-product/low-stock reports, and scoped order item/status views. See the [complete screen map](../frontend/docs/UI_PAGES.md) for navigation and API behavior.
## December 4 workflow additions

Use **Orders → tracking / returns / refund progress / support**, **Profile → Email and sessions**, and **Shop desk → Setup readiness / Returns / Customer support / Inventory thresholds**. Catalog, customer history, admin order search and account lookup now have pages. Reports export the loaded scope and UTC range. See the [updated UI guide](../frontend/docs/UI_PAGES.md#december-4-hands-on-workflows) and [implementation guide](REQUIREMENTS_IMPLEMENTATION.md) for diagrams, deployment and limits.
