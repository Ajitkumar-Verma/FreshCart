# FreshCart frontend

React + Vite storefront for the FreshCart ASP.NET Core API. The default visual direction is light sky-gray with deep teal actions. It is responsive from desktop down to small mobile screens.

## Windows setup

Install Node.js 20 or newer, then run from this folder:

```powershell
npm install
Copy-Item .env.example .env.local
npm run dev
```

Open `http://localhost:5173`. The API URL is controlled by `VITE_API_BASE_URL` and defaults to `http://localhost:5089`.

## Storybook

```powershell
npm run storybook
```

The reusable form controls are documented in `src/components/ui/FormField.stories.jsx`. Page and API conventions are in `docs/UI_COMPONENTS.md` and `docs/UI_PAGES.md`.

