import { httpClient } from "./httpClient";
const options = { suppressErrorToast: true };
const endpoint = (shopId, fromDate, toDate, action) =>
  (shopId ? `/api/shops/${shopId}/reports` : "/api/reports/platform") +
  `/${action}?${new URLSearchParams({ fromDate, toDate })}`;
export const operationsApi = {
  report: (shopId, fromDate, toDate) =>
    httpClient.get(endpoint(shopId, fromDate, toDate, "operations"), options),
  export: (shopId, fromDate, toDate, action = "operations/export") =>
    httpClient.get(endpoint(shopId, fromDate, toDate, action), {
      ...options,
      responseType: "csv",
      headers: { Accept: "text/csv, application/json" },
    }),
};
