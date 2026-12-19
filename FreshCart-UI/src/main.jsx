import { createRoot } from "react-dom/client";
import { App } from "./App";
import { ErrorBoundary } from "./components/ErrorBoundary";
import { AuthProvider } from "./context/AuthContext";
import { ThemeProvider, applyInitialTheme } from "./context/ThemeContext";
import { ToastProvider } from "./context/ToastContext";
import { applyInitialLanguage } from "./translations";
import "./styles/tokens.css";
import "./styles/global.css";
import "./styles/components.css";

applyInitialLanguage();
applyInitialTheme();

createRoot(document.getElementById("root")).render(
  <ErrorBoundary>
    <ThemeProvider>
      <ToastProvider>
        <AuthProvider>
          <App />
        </AuthProvider>
      </ToastProvider>
    </ThemeProvider>
  </ErrorBoundary>,
);
