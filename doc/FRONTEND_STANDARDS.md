# Frontend standards

Read with the [mandatory rules](AI_RULES.md). Covers the web client in `FreshCart-UI` (React 19, Vite): structure, design system, pages, modals, forms, dropdowns, empty data, errors, messages and text. The page map and the reasons behind these rules are in [Dropdowns, lists and pages](DROPDOWNS_LISTS_PAGES_DESIGN.md).

## Layout

Structure of `FreshCart-UI/src` (`App.jsx` chooses the layout, `AppRoutes.jsx` resolves the route to a page, `main.jsx` imports the three style files):

| Folder | Holds |
| --- | --- |
| `api` | `httpClient.js` (fetch, envelope, errors, bearer token, language header), `ApiError.js`, `allApi.js` (the combined client) and one module per feature area (`accountApi`, `customerApi`, `shopApi`, `adminApi`, `operationsApi`, `loyaltyApi`, `taxApi`, `qualityApi`, `productAlertsApi`, `directPurchaseApi`, ...). API paths are built in these modules, never in pages |
| `components` | Shared primitives, one per file: `Modal`, `ModalFormActions`, `ConfirmDialog`, `Select` (searchable), `DataTable`, `Pager`, `FilterPanel`, `DatePicker`, `DateTimePicker`, `ValidatedForm`, `FormField`, `FormValidation`, `FieldActionRow`, `EntityDetails`, `EmptyState`, `Alert`, `Toast`, `Spinner`, `Skeleton`, `StatusChip`, `ActionMenu`, `Avatar`, `Card`, `Button`, `Icon`, `PasswordInput`, `QuantityStepper`, `ThemeToggle`, `ErrorBoundary`. Feature components live in subfolders: `account`, `auth`, `cart`, `catalog`, `checkout`, `navigation`, `notifications`, `operations` (`EntityManager`, `PageHeader`, `KpiCard`, `BarChart`, report views) and `orders` |
| `config` | `routes.js` (every route key and prefix), `managementNav.js` (management screens and sidebar groups), `layouts.js` (route to layout), `managementRoles.js`, `managementStates.js`, `commerce.js`, `lookup.js`, `gstStates.js`, `detailFields.js`, `quality.js`, `profilePicture.js`, `api.js` (base URL from `VITE_API_BASE_URL`) |
| `context` | `AuthContext` (signed-in user, session restore, notices), `ThemeContext` (light, dark or device), `ToastContext` (toasts) |
| `forms` | Every modal form, one component per file (`AddressForm`, `CategoryForm`, `CouponEditorForm`, `ShopEditorForm`, `StockAdjustmentForm`, ...); each is a `ValidatedForm`. `AddressForm.jsx` also exports `AddressDialog`, the one add or edit address dialog used by the address book and by checkout |
| `hooks` | `useResource` (single reads), `usePagedResource` (one page of a server-paged list), `useListQuery` (page, size, debounced search, sort and filters of a server-paged list), `useAction` (saves and field errors), `useFormAction`, `useFormSubmit`, `useFormValues`, `useHashRoute`, `useLookupSearch`, `useCatalogSearch`, `useNotifications`, `useProfile`, `useProfilePicture`, `useAddress`, `useCartCount` |
| `layouts` | `PublicLayout` (sign-in pages), `StorefrontLayout` (header, search, cart, footer, bottom navigation), `AccountLayout` (profile, your orders list, addresses, wishlists, rewards, notifications; order details, summary and invoice use the storefront layout), `ManagementLayout` (sidebar for the shop desk and administration) |
| `pages` | One page per job, in `public`, `storefront`, `checkout`, `account`, `orders`, `management` (one panel or page per management screen) and `errors` |
| `styles` | `tokens.css` (design tokens, light and dark), `global.css` (reset, typography, layout), `components.css` (component and page rules, mobile first). There is no separate page stylesheet; add rules to the section of the component or page they belong to |
| `translations` | `en.json`, `fr.json`, `hi.json`, `mr.json` and `index.js` (`translate`, `languages`, `currentLanguage`, `formatLocale`, `setLanguage`); all files hold the same keys. English, French, Hindi (`hi`, हिन्दी) and Marathi (`mr`, मराठी) |
| `utils` | Pure helpers (formatting, checkout and purchase selection, payment flow, toast, CSV, image crop, sign-in flow) |

## Design system

- Every colour, space, radius, shadow, font size and z-index is a token in `styles/tokens.css`; components never hard-code them. The dark theme only redefines tokens (`:root[data-theme='dark']`), never in `prefers-color-scheme` queries.
- Visual language: soft surfaces and cards with rounded corners, layered soft or glass shadows, a fresh green brand palette with an accent, generous spacing, clear hierarchy, smooth short transitions that respect `prefers-reduced-motion`.
- Status uses `StatusChip` colours consistently (success, warning, danger, info, neutral) for orders, payments, refunds, returns and shop status.
- Icons come from `Icon`; images carry alt text and reserve space to avoid layout shift.
- `ThemeContext` keeps the choice in `localStorage` and sets `data-theme` on `<html>` before the first render so the page does not flash.
- Check every changed page in light and dark.

## Mobile-first responsive design

Most customers shop on a phone, so the phone layout is the base and wider screens add space.

| Breakpoint | Width | Layout |
| --- | --- | --- |
| Base | below 640 px | Phone: one column, bottom or compact navigation, tables as cards, modals centred and scrollable |
| `sm` | 640 px and up | Tablet: two-column forms and card grids, wider modals |
| `lg` | 1024 px and up | Desktop and laptop: full header navigation, side panels, tables as tables, multi-column dashboards |

- Write base styles for the phone and add `@media (min-width: 640px)` and `@media (min-width: 1024px)` rules; no `max-width` overrides that undo desktop styles.
- Every tappable control (buttons, links in lists, tabs, `Select` options, checkboxes with their labels) is at least 44 x 44 px.
- Inputs use the right `type`, `inputmode` and `autocomplete`; text inputs are at least 16 px so iOS does not zoom.
- Respect safe areas (`viewport-fit=cover`, `env(safe-area-inset-*)`). `index.html` declares `width=device-width, initial-scale=1, viewport-fit=cover` and a `theme-color`.
- `DataTable` shows each row as a card on narrow screens (label and value pairs) and as a table from 640 px. Give every column a header that reads well as a card label.
- Tapping a card or row opens its details modal. Other row actions go in one `ActionMenu`; mark deletes `danger`; hide what the user may not do.
- `Modal` is a dialog centred at every width, as tall as its content up to the screen less safe areas, its body scrolling; sizes `sm`, `md`, `lg` from 640 px. No bottom sheets.
- **List header (one shared toolbar).** Every management list is a `DataTable` (through `EntityManager`) and gets its header from `DataTable`'s `data-grid__toolbar`; no screen builds its own. It holds the title with a subtle "x of y records" chip, then the controls: search, `FilterPanel` (**Filters** with the count badge), scope selects (`ScopeSelect`, label inside the trigger as a prefix such as "SHOP | All shops"; the full label stays the accessible name) and the primary Add button, all 40-44 px high and vertically centred. Layout follows the width of the card (container query): 1000 px and up one row (title left, controls right, Add last); from 640 px a title row, then a wrapping row with a full-width search and below it the selects, Filters and Add; below 640 px title, full-width search, Filters and select side by side, Add full width. Pass selects through `toolbar` and filters through `filters`; do not wrap controls in extra labels or rows. A server-searched list that is not a `DataTable` (customer order search) reuses the same `data-grid__toolbar` markup.
- List filters sit in `FilterPanel` (a **Filters** button with the count in use; closed by default).
- A required field marks its label with an asterisk; date and time fields use `DatePicker` and `DateTimePicker`. Dates and date-times open `CalendarDialog`, an app-drawn calendar in a centred `Modal` (month, year, Today, Clear, 44 px day buttons, `min` and `max` respected, a time row for `DateTimePicker`) so it fits every screen; the real input stays in the form for typing and validation. Time-only fields keep the browser's time picker.
- No horizontal page scroll at 360 px. Check every changed page at 360-414 px, 768 px and 1280 px.

## Pages, routes and modals

- **One job per page.** A page shows one feature: the product list, one order, the address book, the shop's inventory. Adding, editing, deleting and viewing details open in `Modal` over that page; deleting, cancelling, removing and other irreversible confirmations ask in `ConfirmDialog`. Never put every feature on one page.
- Every route is a key or prefix in `config/routes.js` (for example `routes.orders`, `routes.orderDetailPrefix + id`); never write a route string in a page. The client uses hash routes read by `useHashRoute`; `AppRoutes.jsx` maps them to pages and `config/layouts.js` to layouts. The route and page table is in [Dropdowns, lists and pages](DROPDOWNS_LISTS_PAGES_DESIGN.md#3-one-job-per-page).
- Management is one route and one screen per feature (`config/managementNav.js`) in a sidebar layout; do not add a feature as a tab inside another screen.
- After a save: `action.run(call, successText)` shows a toast, the modal closes and the page refreshes. A notice that must survive navigation (password changed) lives in `AuthContext`.
- Ids in routes are the API's GUIDs, always strings.
- A page a signed-out visitor must return to after signing in carries a safe `returnTo` (an in-app path only).
- The reset and verification pages read their token from the emailed URL and clear it from the address bar.

## Loading data

- Show a loading state (`Spinner` or `Skeleton`) on the first fetch and keep existing rows on screen during refreshes.
- Read with `useResource(path)`. Do not call the client in a `useEffect` for page data.
- Lists are paged, searched, filtered and sorted by the API, never in the browser. A management list is an `EntityManager` with `pagedPath` (for example `pagedPath="/api/users/page"`), optional `pagedFilters` (an object of the feature's own query values), `defaultSort`/`defaultDirection`, `reloadRef` (to reload from the panel) and `sortKey` on every sortable column; it runs `useListQuery` and gives `DataTable` its `server` prop. Other pages call `useListQuery(path, { filters, sort, direction, pageSize })` themselves (it returns `items`, `totalCount`, `hasMore`, `page`, `pageSize`, `query`, `sort`, `direction`, `loading`, `error`, `reload`, setters and the `server` object) or `usePagedResource` with `Pager` where there is no search or sort. The hook debounces the search (300 ms), returns to page 1 when the search, sort, page size or filters change, keeps the rows on screen while the next page loads, drops stale responses and falls back to page 1 when a page past the end is empty.
- `DataTable` has two modes. Without `server` it searches and sorts the `items` it is given in the browser (small local lists only). With `server={{ page, pageSize, totalCount, hasMore, query, sort, direction, loading, onQueryChange(text), onSortChange(key, direction), onPageChange(page), onPageSizeChange(size) }}` it shows the rows as given, the search box is controlled by the parent, header sort buttons appear only on columns with `sortKey` (ascending, descending, back to the default; phones get a Sort select instead), the records chip reads "x-y of N", and a footer shows rows per page (10, 20, 50, 100) and `Pager` with "Page n of m".
- Pickers that need every option use the full options endpoint, not a page.
- Private pictures (profile pictures, support attachments, invoices) load with the bearer token, never a plain `<img src>` to the API. They arrive as JSON files (`fileName`, `contentType`, `size`, `contentBase64`); show one with `fileObjectUrl(file)` and revoke the URL when finished. The profile picture is cached once per user (`utils/profilePictureCache.js`) so the header and profile page share one download.

## Files

Files are never sent or received as raw bytes, blobs or multipart forms. Every download is a JSON file read with `httpClient.get` and saved with `saveFile(response.data)`; every upload is `httpClient.post(path, await fileToUpload(browserFile))` (with the feature's extra fields next to the three file fields). Helpers live in `utils/fileContent.js`. Catalog photos in lists keep their `imageUrl`.

## Empty data

No rows: `<EmptyState hint={t('x.none')} />` shows **"No data available"** with the page's hint as a smaller second line. `DataTable` does this from its empty text; a filter with no matches shows "No matches". Never write ad-hoc empty texts.

## Errors

| Failure | Shown as |
| --- | --- |
| A page's first load fails (no connection, 403, 404, 5xx) | The error page (`routes.error`) with **Try again** and **Go to home** |
| A page crashes while rendering | The same screen, through `ErrorBoundary` |
| A form's save fails (business rule, no connection, 5xx) | The message inside that form, above its buttons; the form keeps what was typed |
| The API rejects fields (400 with `errors`) | The message under each field |
| An action without a form fails (delete, download, mark read) | A toast with the message |
| Background refreshes (unread count, session refresh, lookups) fail | Nothing visible; an ended session sends the user to sign in with a notice |

- Toasts are for the result of something the user did; they close after a few seconds, pause on hover and can be dismissed.
- Users never see technical wording. No connection and 5xx map to translated generic messages; the client logs status and path to the console for developers.
- `useAction` decides where a failure shows: an action started by a `ValidatedForm` submit reports to that form, so save handlers call `action.run` before their first `await`.

## Forms and field messages

- Every form that saves data is a `ValidatedForm` with `errors={action.fieldErrors}` from `useAction`. It sets `noValidate`, checks every named field on submit and shows each message under its field; `onSubmit` runs only when the form is valid.
- Put each control inside `FormField` (label, control, message); a checkbox in its own checkbox field.
- `name` is the API request property in camelCase so API messages land under the right field.
- Keep HTML constraints (`required`, `minLength`, `maxLength`, `pattern`) in step with the request's DataAnnotations. Cross-field checks use the form's own message and the server still checks them.
- Add, edit and delete forms live in `forms/` and open inside `Modal` (list screens get this from `EntityManager`); deletes confirm in `ConfirmDialog`.
- One dialog per job: the address dialog is `AddressDialog` from `forms/AddressForm.jsx`. The address book and checkout both open it; its `onSaved(address)` receives the saved address (checkout reloads the list and selects it) and the dialog closes itself afterwards. Do not copy a form into another page.
- A setting or confirmation that saves is a `ValidatedForm` too (a form with no fields still shows the API's message above its buttons). The only plain forms are search boxes that navigate (`HeaderSearch`, the home hero search); an inline edit that saves on blur (wish-list quantity) is not a form.
- No `window.confirm`, `alert()`, native `<select>`, `<datalist>` or `<input type="date">`; use `ConfirmDialog`, toasts and alerts, `Select`, `DatePicker` and `DateTimePicker`.

## Invoice page

`InvoicePage` shows `OrderDocumentView` (the invoice as a document: header with title "Tax invoice" or "Invoice", facts, Billed to and Delivered to, one section per shop with items, GST summary and shop total, payment details, order summary) under a sticky bar with **Download PDF** (primary), **Print** and **Back to order**. Row logic lives in `utils/invoiceLines.js` and reads the stored snapshot only. The PDF comes from `allApi.orders.invoicePdf` as JSON with Base64 content and is saved with `saveFile`; a failed download shows a toast. The first load shows a sheet skeleton and a failure shows `EmptyState` with **Try again** (the page opts out of the error page). Tables become cards below 640 px. `@media print` applies only while `html.is-invoice-view` is set, prints the sheet alone on white in light colours and repeats table headers. All text is `inv.*` keys in the four languages.

## Dropdowns

- Every dropdown is `components/Select.jsx`: searchable (type to filter, accents ignored), keyboard operable, opens directly below its field. Never write a native `<select>` or `<datalist>` in a page.
- It keeps a hidden native select so `name`, `value`, `onChange`, `required`, form reset and field messages work unchanged.
- Options come from the API (categories, shops, branches, delivery slots, status lists, states) through hooks or the options endpoints; a list of option values is never written into a page. Large lists are searched on the server (`useLookupSearch`).
- Code values the logic compares with (`ROLES`, order and payment states) come from `config` constants.

## Authentication in the browser

- The access token lives in memory; the refresh token is handled by the API contract in `httpClient` and rotated on refresh. A failed refresh clears the session and returns to sign-in. Parallel requests share one refresh.
- After change or reset password every session is signed out.
- Passwords are entered in a password input with a show and hide control; never log or store them.
- Roles gate navigation (`Customer`, `ShopOwner`, `ShopStaff`, `PlatformAdmin`), but the API stays the authority.

## Text and translations

No user-facing text in code: every string is a key in `translations/en.json` and `fr.json`, read with `translate('area.key')`. Add all four languages (`en`, `fr`, `hi`, `mr`) in the same change. API messages arrive already localized (`httpClient` sends the chosen language code as `Accept-Language`; the API localizes `en` and `fr` and falls back to English for `hi` and `mr`); show them as they are.

- Strings in `.js` files (HTTP client, payment flow, sign-in prompts, formatting) use `translate()` at the moment they are shown, never a module constant that holds English; constants hold codes, and the label is `translate('area.key.' + code)`.
- Management detail labels (`{ label: "Shop role", ... }`) are looked up as `mgmt.field.<label in lower case, spaces as _>`; add that key when you add a label.
- Not translated: official reference data (`gstStates.js`), the brand name, tax acronyms (CGST, SGST, IGST), API values and codes, route names, CSS classes and console messages.
- Every locale file in `translations` holds exactly the keys of `en.json` with the same `{placeholders}`; a new language is a new `<code>.json` imported in `translations/index.js`, checked by `tools/Test-Frontend.mjs`.
- **Language switch.** `LanguageSwitcher` (a globe icon with a menu of native names: English, Français, हिन्दी, मराठी) is in the storefront and public headers and in the management top bar. The choice is saved in `localStorage` (`freshcart.language`), applied to `<html lang>` before the first render (`applyInitialLanguage` in `main.jsx`) and the page reloads so every screen is rebuilt in that language; the hash route is kept. `currentLanguage()` reads `<html lang>`; `formatLocale()` gives `en-IN`, `fr-FR`, `hi-IN` or `mr-IN` (Latin digits) to `money`, `dateOnly`, `dateTime` and report numbers. A new language needs its entry in `languages` (code, native name, locale), its catalog and the same keys.
- Devanagari text uses the `--font-sans` stack in `tokens.css`, which falls back to Noto Sans Devanagari, Nirmala UI, Mangal or Kohinoor Devanagari from the device; no web font is downloaded.

## Build and check

```powershell
npm --prefix FreshCart-UI ci
npm --prefix FreshCart-UI run build
node tools/Test-Frontend.mjs
```

`tools/Test-Frontend.mjs` also runs static checks over `FreshCart-UI/src`: every `translations/*.json` has the same keys and `{placeholders}` as `en.json` and is imported by `translations/index.js`, every `translate('x')` literal (and the prefix of `translate('x.' + y)`) exists in `en.json`, detail labels have their `mgmt.field.*` key, and there is no `confirm()`, `alert()`, native `<select>`, `<datalist>` or date input outside `Select`, `DatePicker` and `DateTimePicker`.

Check a change in a browser against an API on a disposable database: the page loads, an empty list shows "No data available", a modal form shows messages under its fields, dropdowns filter as you type, and the page works at phone, tablet and desktop widths in both themes. Files are CRLF.
