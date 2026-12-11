# FreshCart frontend architecture and design rules

Apply these rules when adding or changing any customer or management screen. Continue following [the application architecture rules](ARCHITECTURE_RULES.md), including .NET 8, class get/set DTOs, scoped services/repositories and named stored procedures. Keep working source files in Windows CRLF format.

## Human-readable information

- Present business names, product names, shop/branch names, customer names and emails. Do not render technical GUIDs, database keys, actor keys, route identifiers, raw JSON or internal audit flags in visible text.
- Keep identifiers internal to API requests, React keys, select values and navigation. Ownership checks remain on the API.
- Detail views use explicit field definitions in constants/detailFields.js. Do not dump every DTO property with Object.entries. Omit unavailable relationships rather than displaying their IDs. Ignore isActive/isDeleted and generic created/updated timestamps in ordinary record details; meaningful business dates, order numbers and operational status remain available where needed.
- Resolve related names through authorized API data. Audit responses supply actorName and entityDisplayName. Team details receive the selected shop's display name. Display creator/updater names only when a corresponding display-name field exists.

## Shared tables and page layout

- Use DataGrid and EntityRows for resource listings. Keep headers, rows and the empty-results message inside the same semantic table.
- A single resource grid uses the available content width. Two related grids use equal columns at wide widths and stack at smaller widths. Use bounded vertical scrolling and horizontal scrolling when columns cannot fit.
- Use fixed table layout and column definitions. Keep action width fixed. Reserve scrollbar space on the document and grid so searching, loading or an empty result cannot move headers or the toolbar.
- Keep the title/count on the left. Search, the optional filter control and Create/Add belong in that grid's toolbar, with Create/Add on the right. Do not place a detached create button above a different resource or below the grid.
- Pass create/edit dialogs through EntityRows.toolbarActions so their Add trigger shares the search row and common medium control size. Coupon management follows this same pattern; its title is Coupons because both active and inactive records can appear.
- Use the same light surface for grid containers, empty states and their surrounding resource sections. Avoid nested boxes with different background shades and redundant padding.
- Row names open their supported editor/detail route. The three-dot menu groups supported actions; never expose actions the API does not implement.

## Filter popup behavior

- All advanced filters use components/ui/FilterDialog.jsx, backed by the shared Modal. Keep search visible in the toolbar.
- Clicking Filters opens the popup. Draft edits must not apply automatically. Apply submits the selected fields and closes the popup. Close/Escape/backdrop dismiss the popup without applying changes.
- Store draft/applied selections in the owning page or feature component, outside the popup. Closing/reopening and paging must retain selections. Reset clears them; browser refresh restores page defaults. Header text search is represented by its search route.
- Show a small applied-filter indicator. Include Reset in filter forms. Keep ownership, stock, price, tax and payment validation on the API.

## Controls and spacing

- Use the shared Button component or its common button classes. The default medium action is 40px tall, 14px type, 8px/16px padding and a 7px radius. Reuse design-system tokens; do not choose ad hoc sizes in individual pages.
- Buttons do not stretch vertically inside form grids. Full-width buttons require an intentional layout need, such as the checkout sidebar. Icon controls and text links have explicit semantic exceptions.
- Pagination is a separate row after the results. Reserve 24px above it and a 12px gap between Previous, the page label and Next.
- Use accessible labels, visible focus, disabled/submitting states and keyboard-friendly menus. The account dropdown closes on outside pointer interaction, Escape and navigation.

## Product and wishlist pages

- Product catalog requests use pageSize=8. At laptop widths, show four compact cards per row and two rows; use fewer columns responsively. Cards use a consistent compact image, name, pack/GST metadata, price/availability and equal medium Add to cart / Buy now controls.
- Use real image URLs from the paged catalog API. Missing images use the common placeholder; no fabricated product photos or discounts.
- Wishlists have separate list, detail, create/edit and add-product routes. Reuse WishlistNameForm; do not combine every action into one long page.
- Product management opens a dedicated overview. Details, variants/prices, GST and images have separate navigable sections. Keep their forms/components separate. Inactive products remain accessible through the authorized managed-product listing; do not ask users to paste product IDs.

## Color and styling ownership

- FreshCart sells vegetables, fruit and food: use the deep forest header (#183d30), leaf navigation (#29503d), muted leaf action accent (#456d50), white panels and a soft warm background (#f5f7f3). Use pale sage for the search action; avoid the previous yellow search block.
- The shared tokens and component rules live in frontend/src/design-system.css and load after feature styles. New feature styles should consume these tokens rather than add competing palettes or control dimensions. Reserve red for errors/destructive actions and semantic green for availability.
- Keep body text readable and use smaller metadata only for secondary information. Do not make account/header text low contrast.

## API and verification

The header search accepts product name, description, shop name, category name or SKU. It calls the existing paged product API; public results still require approved shops and active categories/products/default variants. Wildcard characters are treated as literal search text. The paged API supplies real shop/category names and image metadata.

Product management uses GET /api/products/managed. The service determines manageable shops and repository calls use the named Product_GetManagedByShop procedure. Customer accounts without manageable shops receive an empty list. No authorization decisions belong only in the UI.

Build the API, database and frontend. Run the existing frontend and coding-standards checks, then exercise changed workflows with disposable local data. Browser checks should include laptop/mobile geometry, equal column widths before and after an empty search, filter apply/close/reopen/reset, outside-click dismissal, named record details and the separate pages. Do not add tracked test files unless the owner requests them.


## Shops and branches

Shops and Branches always use two stacked full-width grids with matching toolbar/table dimensions. Put the named shop scope selector inside the Branches toolbar beside Search and Add branch. Do not mix a half-width Shops card with a spanning Branches card. Zones and delivery time windows retain their equal side-by-side layout at wide widths.

Input-and-action rows must use FieldActionRow: put labels above the input, align the medium action with the 40px control row, and place helper/error text underneath. Do not bottom-align the button against the combined label/input/hint height. Narrow screens may put the action on its own following row.

## Profile and delivery addresses

- Profile is a read-only overview with named links to separate routes for Personal details, Profile picture, Remove picture, Change password, Email verification and Active sign-ins. Do not place these forms together on the overview.
- Delivery addresses use a full-width Saved addresses grid with Search and Add address in its toolbar. View, Create, Edit, Delete confirmation and Set default confirmation have separate routes. Keep the selected address internal; render recipient/location names, never IDs. Reuse AccountPageLayout, AddressForm, AddressSummary and AccountFormActions.
- ProfileAvatar is shared by the profile and account header. Read private photo bytes using the authenticated API client and a temporary object URL; revoke URLs on cleanup, clear the avatar on sign-out, and fall back to initials. Do not put photos or bearer tokens in public image URLs, local storage or form JSON.
- Profile photo selection accepts JPEG/PNG up to 10 MB locally. Reuse ProfilePictureCropper for a square crop, drag/arrow positioning, zoom, reset and the round visible-area mask. Use this crop prepares a 512 × 512 JPEG and enables Save picture; the API still enforces its 2 MB upload limit and file signature. Revoke temporary object URLs and retain the prepared crop on upload failure. Display a persistent error/support reference alongside the shared API toast.

## Quiet cart updates and notification reading

- Adding a product, buying again or changing a positive cart quantity updates the cart rows, subtotal and header count without a success toast or inline success message. Keep loading/disabled states, authentication redirects and API error feedback. Deletion and save-for-later confirmations remain separate actions.
- Clicking an unread notification card or pressing Enter/Space while the card is focused calls the existing owner-authorized mark-read API. Apply the returned readAt only after success so the unread indicator and bell count update together; failed calls retain unread state and display the API error. View orders also marks the card read before navigating. Delete performs only deletion. Do not nest buttons inside a button or issue duplicate requests during an update.

Unread notification cards use a pale sage background and a visible Unread label; read cards return to the normal white card surface. Do not rely only on a narrow border to communicate unread state.

Customer-order search stays a listing. Open order navigates to a dedicated managed-order route with shipment status controls above invoices/support. Reuse OrderStatusForm in this page and Shop orders, and share orderTransitions in constants. A combined order is updated per shipment; the API validates ownership and transitions, synchronizes the overall status, records history and queues customer notifications. Payment confirmation remains a separate authorized operation.

## Product purchase actions and setup labels

Keep the product price on its own line, followed by one Product purchase actions group containing the shared medium Add to cart, Buy now and secondary View cart controls. Reserve 360px for the desktop purchase panel. Use a wrapping flex row so controls stay together when space permits and wrap without shrinking text or overflowing on small screens. Do not force these actions into an unconditional vertical column.

Readiness labels distinguish Email setup from Database maintenance. Identity index-width checks are database maintenance, even when the current readiness API does not classify them as a required order-acceptance check. Do not label them as an email integration or alter database keys merely to remove the warning.

## Shop desk application access

Keep shop membership roles separate from application roles. Only platform administrators see Enable shop desk in Users/Shop team row menus for accounts lacking eligible application access. Reuse EnableShopDeskDialog for confirmation, names/email, busy/error states and the sign-out/in instruction. Use the shared EntityRows rowActions extension; do not duplicate tables or inline privileged forms. Authorization and the additive ShopStaff grant are enforced by the API, not by UI visibility. Keep technical account identifiers internal.

## Rewards and operational reports

- Keep Rewards wallet as its own account route. Reuse the shared grid and buttons, show order numbers and activity descriptions, and keep ledger/customer identifiers out of displayed fields.
- Put checkout redemption in a focused shared component. Use API eligibility and limits, support removing points after quote failures, and show reward discounts as part of the existing discount total. Applying coupons clears points. Do not perform wallet accounting in the browser.
- Shop participation must clearly state that the shop funds discounts and be editable only when the API returns canEdit. Default participation is off.
- Report filters retain their established popup behavior. Freeze scope/date parameters with the displayed result; exports query the API using those parameters and permission-check again.
- Use the shared authenticated HTTP client for CSV with content-type validation, token recovery and one error surface. Financial totals stay separated by currency. Label UTC cohorts, sample counts, current stock snapshots, reference capacity and truncation explicitly; never present unavailable historical events as measured facts.
- Render reporting metrics and slot usage in focused common components with the existing full-width grids and medium buttons. Do not display customer personal information in aggregate exports.


## Mandatory repository-wide standard update — 11 December 2026

Follow [the consolidated coding standards](../src/docs/CODING_STANDARDS.md) for existing code and all future changes. These rules supersede earlier exceptions: one class per file (including exceptions, helpers and procedure constants); block-bodied methods; one blank line between properties/methods; complete XML summaries, parameters and returns; localized property validation; explicit request/entity/DTO/response mapping; one-table writes with separate read procedures; fresh service-generated row IDs; database-backed editable dropdowns; readable multiline C#/SQL/JSX and Windows CRLF. Retain service-side authorization, existence and concurrency checks.

Identity tables now use unprefixed names. The [manual per-table migration guide](../src/docs/migrations/identity-table-names/README.md) must be followed before publishing the renamed schema to an existing database. Source refactoring is not a live database migration. The consolidated document records remaining behavioral migrations separately from completed formatting changes.

### Central catalogs — latest user convention

Keep stored procedure constants in one StoredProcedure.cs class with commented domain sections. Keep all configured AutoMapper mappings in one ProfileMapper class with commented domain sections. Do not duplicate names or rules in separate domain catalogs/profiles. MappingRegistration is infrastructure only. Services use injected IMapper; assign authorized roles/localized values explicitly after mapping to the DTO. Never reverse-map sensitive account, ownership or financial fields from a request.

## Contract mapping conventions — 11 December 2026

Use one central AutoMapper Profile named ProfileMapper under FreshCart.Service/Mapping/ProfileMapper.cs, grouped by domain comments. Define CreateMap<TSource, TDestination>(MemberList.Destination) with ForMember/MapFrom for mapped fields and ForMember/Ignore for service-owned or excluded fields. MappingRegistration configures the singleton IConfigurationProvider and scoped IMapper; the API validates and compiles the configuration at startup. Do not create separate domain profiles, use static global mappers, duplicate rules in services, map onto tracked entities, or reverse-map account, ownership or financial fields from requests. Services retain permissions, identity generation, transactions, pricing and localized descriptions; controllers project application DTOs to public responses.

Class/file names do not end in Dto or Entity. Namespaces distinguish layers: using DTOs = FreshCart.Common.Dto; using Entities = FreshCart.Common.Entities; using GetDTOs = FreshCart.Common.Requests.Get; using PostDTOs = FreshCart.Common.Requests.Post; using PutDTOs = FreshCart.Common.Requests.Put; using DeleteDTOs = FreshCart.Common.Requests.Delete; using ResponseDTOs = FreshCart.Common.Responses;. Import only aliases used by that file. Use short qualified names such as DTOs.Tax.OrderTaxLine; do not write global:: or full namespace paths in method signatures. Keep one class per file and no leading blank lines.

All DataAnnotations length/range bounds and literal format patterns, including zero bounds, reference named ValidationLimits/ValidationPatterns or an existing policy constant. Common defaults reference ContractDefaults, ConfigurationDefaults or their domain policy. Use public localized ValidationMessages resources and ValidationKeys; decimal Range limits use invariant parsing. Property validation supplements service checks for persisted state and authorization.

Route-only writes with identifiers have operation-specific request classes under the matching HTTP verb/domain and input DTOs. Bind these with [FromRoute], map explicitly, and keep route names, authentication and ownership checks intact. Operations without request data do not require empty request classes. Multipart upload models stay in the API where IFormFile belongs; file responses remain binary.

Leave exactly one blank line between consecutive repository calls. Expand controller conversion chains into separate service-result, DTO and public-response statements. Constant declarations remain consecutive within their commented sections; the blank-line property rule does not apply to constants.

AutoMapper is pinned to 16.3.0 for .NET 8. Its license can be supplied outside source control through AUTOMAPPER_LICENSE_KEY; see https://docs.automapper.io/en/stable/License-configuration.html. Do not embed a key or suppress missing-license diagnostics. No license was purchased or activated by this refactor.

## Backend persistence contract — 12 December 2026

The API retains the existing routes and JSON response envelopes while services coordinate separate write/read stored procedures through a scoped Unit of Work. Database connections and transactions stay server-side; the UI must not send organisation identifiers or connection strings. Omitted nullable selections and explicit empty selections remain distinct in mapping. Use returned public response classes and human-readable names; persistence output flags and technical row IDs are not new display fields.
