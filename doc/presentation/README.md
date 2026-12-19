# FreshCart presentation

`FreshCart-Presentation.pdf` is a 31-slide, 16:9 client presentation. `deck.html` is its source; `screenshots/` holds the real captures of the running application (1440x900 desktop, 390x844 phone at 2x, 820x1180 tablet).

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

Counts come from the repository: 50 controllers and 207 API operations (Swagger of the running API), 40 services, 34 repositories, 59 tables, 289 stored procedures, 262 foreign keys, 56 pages, 35 forms, 1,742 translation keys per language, package versions from the csproj files and `FreshCart-UI/package.json`.

## Speaker notes

1. Title: one checkout across several local shops; three kinds of users.
2. Agenda: product, shop desk, experience, technology, quality.
3. One slide: objective from Requirement Details; numbers are real counts.
4. Users: two-layer access (role, then per-shop).
5-9. Customer journey: browse, product, cart and checkout, payment and review, orders and invoice. Razorpay is supported but not configured in this demo.
10. Account area.
11-15. Shop desk: overview, catalog and stock, fulfilment, coupons and GST, reports and audit. Demo data carries sample GST rates and a demo GSTIN per branch (added to Seed/DemoData.sql).
16-18. Phone layout, themes, four languages, shared form components.
19-20. Architecture and the checkout transaction (Serializable, deadlock retry, idempotent request).
21-24. Backend, frontend, database families and relationships.
25-26. Security and reliability.
27. Verification: be explicit that there is no unit-test project and that online payment and e-mail were not exercised.
28-29. Stack versions; configuration needed and open items.
30. Walk-through order for the live demo.
