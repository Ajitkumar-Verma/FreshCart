import { useEffect, useRef, useState } from "react";
import { currentLanguage, languages, setLanguage, translate } from "../translations";
import { Icon } from "./Icon";

/** Header control that lists every language by its own name; choosing one saves it and reloads in that language. */
export function LanguageSwitcher() {
  const [open, setOpen] = useState(false);
  const [position, setPosition] = useState({});
  const ref = useRef(null);
  const active = currentLanguage();

  useEffect(() => {
    if (!open) return undefined;
    const dismiss = (event) => {
      if (!ref.current?.contains(event.target)) setOpen(false);
    };
    const escape = (event) => {
      if (event.key === "Escape") {
        event.preventDefault();
        event.stopPropagation();
        setOpen(false);
        ref.current?.querySelector("button")?.focus();
      }
    };
    const close = () => setOpen(false);
    document.addEventListener("pointerdown", dismiss);
    document.addEventListener("keydown", escape);
    window.addEventListener("resize", close);
    window.addEventListener("scroll", close, true);
    return () => {
      document.removeEventListener("pointerdown", dismiss);
      document.removeEventListener("keydown", escape);
      window.removeEventListener("resize", close);
      window.removeEventListener("scroll", close, true);
    };
  }, [open]);

  const toggle = () => {
    const rect = ref.current.getBoundingClientRect();
    setPosition({
      left: Math.max(8, Math.min(window.innerWidth - 188, rect.right - 180)),
      top: rect.bottom + 4,
    });
    setOpen(!open);
  };

  return (
    <div className="language-switcher" ref={ref}>
      <button
        type="button"
        className="icon-button"
        aria-label={translate("language.change")}
        title={translate("language.change")}
        aria-haspopup="menu"
        aria-expanded={open}
        onClick={toggle}
      >
        <Icon name="globe" size={20} />
      </button>
      {open && (
        <div className="row-menu__list language-switcher__list" role="menu" aria-label={translate("language.label")} style={position}>
          {languages.map((language) => (
            <button
              key={language.code}
              type="button"
              role="menuitemradio"
              aria-checked={language.code === active}
              lang={language.code}
              className={language.code === active ? "is-active" : ""}
              onClick={() => {
                setOpen(false);
                setLanguage(language.code);
              }}
            >
              <span>{language.name}</span>
              {language.code === active && <Icon name="check" size={16} />}
            </button>
          ))}
        </div>
      )}
    </div>
  );
}
