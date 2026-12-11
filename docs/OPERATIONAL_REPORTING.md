# Operational reporting and exports

Implemented on 10 December 2026 in the existing Sales & stock reports workflow. Publish the three new report procedures with the SSDT project before using the UI.

## Using the reports

Open **Administration / shop desk → Sales reports**, choose a shop (or platform scope as a platform administrator), select an inclusive UTC date range and run the report. The maximum span between start and end is 366 days. Editing filters does not change the parameters of the report already shown; exports use those saved parameters and query fresh data.

The existing sales, popular product and current low-stock views remain available. Operational overview adds shipment cancellation/delivery counts, fulfilment timing, proposed/approved substitutions, support first response, current stockouts, currency-separated money and slot reference usage.

## Definitions and boundaries

- Shipments use shipment creation dates in UTC. Cancelled and delivered are their current statuses. Fulfilment is elapsed time from shipment creation to its earliest recorded Delivered history event. Missing history is excluded and the timed sample count is shown.
- Substitutions use proposal creation dates; approval is the current proposal status.
- Support uses case creation dates. First response is the earliest noncustomer message at or after case creation. Unanswered cases are excluded from averages and the answered count is shown. Shop scope contains only cases linked to that shop’s shipments; general cases stay platform-only.
- Stockouts are current zero-quantity inventory records in active, nondeleted branches. Historical stockout duration cannot be reconstructed from this snapshot and is not claimed.
- Money uses the order creation cohort and includes subsequent receipts/completed refunds through report generation. Primary paid payments and extra revision receipts count as platform cash collected; pending payments do not. Refunds use completed records only. Currencies are separate with no conversion.
- Shop refund amounts/counts include only refund records linked to that shop’s return requests. Parent cash payments, unallocated manual refunds and price-revision credits are excluded from the shop view. This prevents exposing money belonging to another shop in a shared purchase.
- Slot bookings use delivery dates within the range and exclude cancelled shipments. Daily capacity is the slot’s current configuration. Reference capacity multiplies it by all days in the range; usage is explicitly a planning reference because historical capacity and closures were not recorded. Peak daily bookings are also shown. Deleted/inactive slots with recorded bookings remain visible.
- Slot results and their export show at most 1,000 ordered rows with an explicit truncation indicator. Narrow to one shop where necessary.

Reports use read-only stored procedures in one service-coordinated serializable transaction for a consistent result. They contain aggregates and display names rather than customer addresses, emails or support message contents.

## API

Shop base: /api/shops/{shopId}/reports. Platform base: /api/reports/platform (PlatformAdmin only).

- GET operations?fromDate=2026-12-01&toDate=2026-12-10 returns the standard JSON envelope.
- GET operations/export with the same parameters returns UTF-8 BOM CSV. Permission is checked again and the export is audited before bytes are returned.
- GET exports/sales returns the existing sales definition as CSV. Shop scope additionally supports exports/products (up to 100 ranked products) and exports/stock (current snapshot; date filters do not alter stock).
- Successful downloads return text/csv; charset=utf-8 and an attachment filename. Failures return the standard JSON error envelope. Private no-store headers apply.

CSV cells quote embedded commas, quotes and newlines. Formula-looking values and leading control characters are escaped. Dates, scope, generation time, currency and metric definitions are included; customer personal information is omitted. The frontend uses the authenticated HTTP client’s CSV mode, verifies content type, handles session refresh and displays failures once.

## Manual release checks

Publish the database project, restart the API and compare metrics to known orders, status history, proposals, support messages, paid payments, revision receipts and completed refunds. Include multiple currencies, shared multi-shop orders, unanswered support, missing delivery history, cancelled bookings, deleted slots and zero stock. Try direct API exports as an unrelated shop user and a nonadmin platform caller; both must be rejected. Verify audit entries for each successful export and use a shop name starting with a spreadsheet formula character to check CSV escaping.

No test files were added or automated test suites run. API/frontend builds and Visual Studio SSDT compilation passed, including DACPAC generation. SQL manifest entries, paired localization keys and whitespace were checked. Database publication and the live checks above remain release work.
