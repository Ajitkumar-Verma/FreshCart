import { useTheme } from "../context/ThemeContext";
import { translate } from "../translations";
import { Icon } from "./Icon";

export function ThemeToggle() {
  const { resolved, toggle } = useTheme();
  const label = translate(resolved === "dark" ? "theme.useLight" : "theme.useDark");
  return (
    <button type="button" className="icon-button" onClick={toggle} aria-label={label} title={label}>
      <Icon name={resolved === "dark" ? "sun" : "moon"} size={20} />
    </button>
  );
}
