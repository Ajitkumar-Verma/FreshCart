# FreshCart presentation

`FreshCart-Presentation.pdf` is a 32-slide, 16:9 client presentation. `deck.html` is its source; `screenshots/` holds the real captures of the running application (1440x900 desktop, 390x844 phone at 2x, 820x1180 tablet).

## Regenerate the PDF

Needs Node.js and Microsoft Edge. Install `playwright-core` outside the repository (no browser download, it drives Edge):

```powershell
npm install --prefix $env:TEMP\deck-tools playwright-core
node doc/presentation/render-pdf.mjs $env:TEMP\deck-tools\node_modules\playwright-core
```

Add `--slides <folder>` to also write one PNG per slide for a visual check.

## Re-capture screenshots

Run the API and the web client against a database loaded with the demo data (see Build and test), sign in through the real forms as the demo accounts and save PNGs into `screenshots/`. The deck uses the file names referenced in `deck.html`. The demo data has no product photos, so product tiles show a placeholder.

## Facts used

Counts come from the repository: 50 controllers and 207 API operations (Swagger of the running API), 40 services, 34 repositories, 59 tables, 289 stored procedures, 262 foreign keys, 56 pages, 35 forms, 1,804 translation keys per language, package versions from the csproj files and `FreshCart-UI/package.json`.

## Speaker notes

1. Title: one checkout across several local shops; three kinds of users.
2. Agenda: product, shop desk, experience, technology, quality.
3. One slide: objective from Requirement Details; numbers are real counts.
4. Users: two-layer access (role, then per-shop).
5-10. Customer journey: browse, product, cart and address, payment and review, orders, invoices on screen and as PDF (slide 10). Razorpay is supported but not configured in this demo.
11. Account area.
12-16. Shop desk: overview, catalog and stock, fulfilment, coupons and GST, reports and audit. Demo data carries sample GST rates and a demo GSTIN per branch (added to Seed/DemoData.sql).
17-19. Phone layout, themes, four languages, shared form components.
20-21. Architecture and the checkout transaction (Serializable, deadlock retry, idempotent request).
22-25. Backend, frontend, database families and relationships.
26-27. Security and reliability, including Base64 file transfer and the 413 handling.
28. Verification: be explicit that there is no unit-test project and that online payment and e-mail were not exercised.
29-30. Stack versions; configuration needed and open items.
31. Walk-through order for the live demo.

Management list screens use the single-row header (title and record count left, search, Filters, selects and Add right); the slides show crops of the main area (`*-c.png`) so the text stays readable. Files are sent as JSON with Base64 (fileName, contentType, size, contentBase64); catalog photo URLs stay URLs. Ports used while capturing: API 5141, web client 5177.
