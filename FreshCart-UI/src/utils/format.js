import { API_BASE_URL } from "../config/api";
import { formatLocale, translate } from "../translations";

export function assetUrl(value) {
  if (!value) return "";
  try {
    const url = new URL(value, API_BASE_URL);
    return ["http:", "https:"].includes(url.protocol) ? url.href : "";
  } catch {
    return "";
  }
}

export function money(value, currency = "INR") {
  try {
    return new Intl.NumberFormat(formatLocale(), {
      style: "currency",
      currency,
    }).format(Number(value || 0));
  } catch {
    return `${currency} ${Number(value || 0).toFixed(2)}`;
  }
}

export function dateOnly(value) {
  return value
    ? new Date(`${String(value).slice(0, 10)}T00:00:00`).toLocaleDateString(formatLocale())
    : translate("common.notRecorded");
}

export function dateTime(value) {
  if (!value) return translate("common.notRecorded");
  const utcValue =
    /T/.test(value) && !/(Z|[+-]\d{2}:\d{2})$/.test(value)
      ? `${value}Z`
      : value;
  return new Date(utcValue).toLocaleString(formatLocale());
}

export function localDate(daysAhead = 0) {
  const date = new Date();
  date.setDate(date.getDate() + daysAhead);
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}-${String(date.getDate()).padStart(2, "0")}`;
}

export function downloadBlob(blob, filename) {
  const url = URL.createObjectURL(blob);
  const link = document.createElement("a");
  link.href = url;
  link.download = filename.replace(/[^a-zA-Z0-9_.-]/g, "_");
  document.body.appendChild(link);
  link.click();
  link.remove();
  setTimeout(() => URL.revokeObjectURL(url), 60000);
}
