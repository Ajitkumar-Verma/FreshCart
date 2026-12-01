# Tenant stored procedure audit

This audit records the stored procedure families that must be reviewed before multi-tenant isolation can be enabled. Current procedure count: 166. Tenant host/slug lookup procedures are the only deliberate pre-context exceptions.

## Required procedure groups

| Family | Count | Required tenant review |
| --- | ---: | --- |
| Address | 6 | Scope by tenant and owner user; persist tenant on create. |
| AuditLog | 2 | Scope reads and writes; platform audit listing must be explicitly platform-only. |
| Auth | 16 | Scope account lookup, creation, management, role assignment and refresh tokens. Global role-definition lookups may remain platform configuration. |
| Cart and CartItem | 7 | Scope cart ownership and all item reads/writes. |
| Category | 7 | Scope catalog categories, uniqueness, hierarchy and mutations. |
| Coupon and CouponUsage | 7 | Scope validation, management, usage counts and order association. |
| DeliverySlot and DeliveryZone | 11 | Scope by tenant and branch, including public postal-code lookup. |
| Inventory and StockMovement | 7 | Scope every inventory read, stock write, and movement record. |
| Notification | 3 | Scope by tenant and user. |
| Order, OrderDispute, OrderItem, OrderStatusHistory, Payment, Refund, ShopOrder | 27 | Scope all order graphs and settlement/report operations; writes must persist tenant. |
| Product, ProductImage, ProductPriceHistory, ProductVariant | 21 | Scope catalog reads, management, uniqueness, and all related writes. |
| Report | 3 | Shop reports require tenant scope; platform report must explicitly require PlatformAdmin. |
| Review and ReviewReport | 12 | Scope review data, reports, moderation and customer ownership. |
| Shop, ShopBranch, ShopMembership | 22 | Scope tenant shops, branch records, memberships, status and permission checks. |
| Wishlist and WishlistItem | 11 | Scope list, item, and product joins by tenant and owner. |

The family counts are a review inventory, not a claim that every procedure must receive identical SQL. For each procedure, inspect its target table, joins, output, and caller. Exclude only operations that are genuinely global and document that exception.

## Per-procedure change checklist

1. Add required `@TenantId UNIQUEIDENTIFIER` when the procedure touches tenant-owned data.
2. Filter the primary row and tenant-sensitive joins by `TenantId`; do not rely only on a globally unique GUID.
3. Include `TenantId` in inserts and ensure updates/deletes cannot affect another tenant's row.
4. Fail closed when tenant ID is missing. Do not allow an optional predicate to bypass isolation.
5. Update the repository method and Dapper parameters to pass `ITenantContext.TenantId`.
6. Verify all call paths, including checkout transactions, refresh, admin operations, and anonymous catalog access.
7. Validate cross-tenant read and write denial before marking the procedure complete.

## Not yet verified

No procedure family is marked complete by this inventory. Existing schema columns, tenant lookup, or JWT claims do not establish full isolation without matching stored procedure filters and repository parameters.
