# FreshCart UI pages

The initial shell is implemented in `src/main.jsx` with route keys in `src/constants/routes.js`. A production router can replace the small route switch without changing page components.

| Page | Purpose | API integration |
| --- | --- | --- |
| Home | Brand introduction and entry points | None |
| Products | Search and browse the catalog | Products and categories |
| Shops | Browse approved local shops | Shops |
| Cart | Review current basket and begin checkout | Cart |
| Orders | View customer order history | Orders |
| Profile | Edit the signed-in account and sign out | Account profile |
| Auth | Sign in or register | Login, register, refresh through the client |

The API client expects the ASP.NET API at `VITE_API_BASE_URL`, defaulting to `http://localhost:5089`. Every API response is read from the backend `ApiResponse<T>.data` envelope. A `401` automatically attempts one refresh-token rotation and retries the original request once.

