# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.1.0] - 2026-12-01

### Changed
- The payment gateway uses Stripe test mode (`StripePaymentGateway`) instead of Culqi sandbox, because Culqi requires a RUC to enable its test environment. Only `sk_test_` keys are accepted and no card data is stored.
- Quotations, subscriptions, renewals and sign-up charges confirm a Stripe PaymentIntent in PEN with the test PaymentMethod (`pm_...`); the receipt is the PaymentIntent id.
- Docker compose files pass the `Stripe__SecretKey` setting to the API container.

## [2.0.0] - 2026-11-30

### Added
- Culqi sandbox payment gateway (`IPaymentGateway` and `CulqiPaymentGateway`) in the Quotations and Payments context; only `sk_test_` keys are accepted and no card data is stored.
- Approved quotations are charged with a Culqi test card token; the receipt is the Culqi charge id.
- Plan subscriptions and renewals are charged with Culqi before they are activated.
- Company sign-up with a plan charges the first month before the company is created.

### Changed
- Payment errors are localized: declined card (`402`) and gateway not configured or unreachable (`503`).
- Docker compose files pass the `Culqi__SecretKey` setting to the API container.

## [1.0.0] - 2026-11-30

### Added
- Shared bounded context: `AggregateRoot`, `Result<T>`/`Error`, `IBaseRepository<TEntity>`, domain event dispatch and audit-timestamp EF Core interceptors, RFC 9457 problem details, Scalar/OpenAPI.
- IAM bounded context: company registration with an optional plan, sign-in with JWT issuance, employees, technicians, profile and password updates, one-time password recovery tokens, and role-aware request authorization.
- Companies bounded context: companies, locations, and equipment, with an assignment history per device and a status derived from its open tickets.
- Subscriptions bounded context: the published plan catalog, company subscriptions with idempotent support-hour consumption, renewals, and preventive maintenance visits.
- ServiceRequests bounded context: the ticket lifecycle (report, assign, start diagnosis, resolve, cancel) with a status timeline and an 80% coverage alert.
- Quotations bounded context: itemized quotations, approval or rejection (pausing the ticket while a quotation is rejected), and a simulated payment receipt.
- Notifications bounded context: in-app notifications per user.
- Cross-context collaboration through anti-corruption-layer facades and published-language records.
- Localized error messages (`en`, `es`) and aggregate unit tests.
