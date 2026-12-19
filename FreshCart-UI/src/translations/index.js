import en from "./en.json";
import fr from "./fr.json";

const catalogs = { en, fr };

export function translate(key, values = {}) {
  const language = document.documentElement.lang.split("-")[0].toLowerCase();
  const message = catalogs[language]?.[key] || en[key] || key;

  return message.replace(/\{(\w+)\}/g, (match, name) => values[name] ?? match);
}
