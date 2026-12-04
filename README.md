# FreshCart

FreshCart is a multi-shop fresh-produce marketplace with a React/Vite frontend, an ASP.NET Core API, and a SQL Server database.

- Customers browse the catalog, manage addresses and a cart, place orders, and request refunds.
- Shop owners and authorized staff manage their shops’ catalog, stock, delivery setup, and orders.
- Platform administrators approve shops and manage users, categories, reports, and refund settlement records.

## Start here

Read the [application requirements and workflows](docs/APPLICATION_REQUIREMENTS.md) for current features, setup checklists, role-based workflows, and prioritized improvements with acceptance criteria.

Read the [illustrated project tour](docs/PROJECT_TOUR.md) for the page map and a hands-on walkthrough from shop setup to delivery.

Follow the [Windows setup and smoke checks](docs/GETTING_STARTED.md) to publish a local database and run the API and storefront. Swagger is available in Development at `http://localhost:5089/swagger`.

## Project layout

| Location | Responsibility |
| --- | --- |
| [`frontend/`](frontend/) | React storefront and management screens |
| [`src/FreshCart.Api/`](src/FreshCart.Api/) | HTTP endpoints, authentication, and application startup |
| [`src/FreshCart.Common/`](src/FreshCart.Common/) | Shared models, API contracts, and infrastructure interfaces |
| [`src/BusinessLayer/`](src/BusinessLayer/) | Service contracts and business rules |
| [`src/DataLayer/`](src/DataLayer/) | Repository contracts, SQL Server access, and the SSDT database project |

The API targets .NET 10. Install the matching SDK/runtime and follow the [requirements implementation and deployment guide](docs/REQUIREMENTS_IMPLEMENTATION.md). [Microsoft .NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)

## Developer guides

- [Architecture and shop access](docs/ARCHITECTURE.md)
- [Architecture rules](docs/ARCHITECTURE_RULES.md)
- [API and Swagger reference](docs/API_DOCUMENTATION.md)
- [Authentication and local secrets](docs/AUTHENTICATION.md)
- [Database source of truth](database/README.md)
- [Project review and improvement priorities](docs/PROJECT_REVIEW.md)

- [Invoice, order tracking, and notification roadmap](docs/FEATURE_ROADMAP.md)
