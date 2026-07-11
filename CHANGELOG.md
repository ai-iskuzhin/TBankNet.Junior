# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.0] - 2026-07-11

### Added

- `TBankJuniorEnvironment.Sandbox` — targets the T-API sandbox
  (`https://business.tbank.ru/openapi/sandbox/secured/`), which authenticates with
  only the `TBankSandboxToken` bearer token and needs no GOST mTLS certificate.
  Handy for verifying an integration end to end before wiring up certificates.
- `Pan` and `Hpan` properties on `TBankJuniorSchoolCard`, carrying the card number
  and its hash returned by the school-cards method. Both are treated as sensitive
  and redacted from diagnostic error-body previews.

## [1.0.1] - 2026-07-01

### Fixed

- Response list properties (`SchoolCardsResponse.Cards`, `SchoolsResponse.Schools`,
  `CreateSchoolsResponse.Schools`) no longer become `null` when the API returns an
  explicit `"cards": null` / `"schools": null`; such values normalize to an empty
  list, so consumers can safely enumerate them.

## [1.0.0] - 2026-07-01

### Added

- Initial release of `TBankNet.Junior`: an unofficial .NET SDK for the T-Bank
  T-API "Джуниор" (Junior) school-cards methods on the GOST host.
- `TBankJuniorClient` with typed methods:
  - `GetSchoolCardsAsync` — `GET /api/v3/sc/school-cards`
  - `GetSchoolsAsync` — `GET /api/v3/sc/partner/schools`
  - `CreateSchoolsAsync` — `POST /api/v3/sc/partner/schools`
  - `DeleteSchoolAsync` — `DELETE /api/v3/sc/partner/schools`
- Bearer-token authentication and automatic `X-Request-Id` generation
  (overridable per call). All methods require a GOST mTLS client certificate
  configured on the `HttpClient`.
- Transport / protocol / validation / API exception hierarchy.
- Multi-targeting for `netstandard2.0`, `net8.0` and `net10.0`.
