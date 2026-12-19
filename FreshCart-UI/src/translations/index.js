import en from "./en.json";
import fr from "./fr.json";
import hi from "./hi.json";
import mr from "./mr.json";

const catalogs = { en, fr, hi, mr };
const storageKey = "freshcart.language";

/** Languages the client offers: `name` is written in the language itself, `locale` drives date, number and currency formats. */
export const languages = [
  { code: "en", name: "English", locale: "en-IN" },
  { code: "fr", name: "Français", locale: "fr-FR" },
  { code: "hi", name: "हिन्दी", locale: "hi-IN" },
  { code: "mr", name: "मराठी", locale: "mr-IN-u-nu-latn" },
];

function pick(value) {
  const code = String(value || "").split("-")[0].toLowerCase();
  return languages.some((language) => language.code === code) ? code : "en";
}

/** The language shown now: always what the page element says, so rendering and formatting agree. */
export function currentLanguage() {
  return pick(typeof document === "undefined" ? "en" : document.documentElement.lang);
}

/** BCP 47 locale (`en-IN`, `hi-IN`, `mr-IN`, ...) for Intl and toLocale* calls; Marathi keeps Latin digits so prices match the rest of the page. */
export function formatLocale() {
  return languages.find((language) => language.code === currentLanguage()).locale;
}

/** Runs before the first render: applies the saved language to the page. */
export function applyInitialLanguage() {
  let saved = "en";
  try {
    saved = localStorage.getItem(storageKey) || "en";
  } catch {
    /* No storage: English. */
  }
  document.documentElement.lang = pick(saved);
}

/** Saves the choice and reloads, so every screen, label and cached format is rebuilt in the new language (the hash route is kept). */
export function setLanguage(code) {
  const next = pick(code);
  if (next === currentLanguage()) return;
  try {
    localStorage.setItem(storageKey, next);
  } catch {
    /* The choice still applies for this visit. */
  }
  document.documentElement.lang = next;
  window.location.reload();
}

export function translate(key, values = {}) {
  const message = catalogs[currentLanguage()]?.[key] || en[key] || key;

  return message.replace(/\{(\w+)\}/g, (match, name) => values[name] ?? match);
}
