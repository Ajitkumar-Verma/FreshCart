import { Component } from "react";
import { routes } from "../config/routes";
import { ErrorPage } from "../pages/errors/ErrorPage";

export class ErrorBoundary extends Component {
  state = { hasError: false };
  static getDerivedStateFromError() {
    return { hasError: true };
  }
  render() {
    if (this.state.hasError)
      return (
        <ErrorPage
          onRetry={() => window.location.reload()}
          onHome={() => {
            window.location.hash = routes.home;
            window.location.reload();
          }}
        />
      );
    return this.props.children;
  }
}
