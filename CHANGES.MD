# CHANGES

## 1.10.0 (2026-12-02)

### Added
- **`return_signals`** support for the Events API: `EventRequest.ReturnSignals` (list of signal aliases)
- `Signals` and `SignalErrors` (`Dictionary<string, string>`) on `ScoreResponse`; a `null` signal value is preserved

## 1.9.0 (2026-12-01)

### Added
- **Global Profile API** support: `GlobalProfileRequest` for
  `GET /v3/accounts/{accountId}/global_profile/users/{userId}` and `GlobalProfileLookupRequest` for
  `POST /v3/accounts/{accountId}/global_profile/lookup`, both returning `GlobalProfileResponse`
- `GlobalOnly` option on both requests, `IncludeOwnData` on the user request
- Lookup requires `Email`; `Phone` is optional and validated as E.164 client-side

## 1.8.0 (2026-08-25)

### Added
- **`$nationality`**, **`$year_of_birth`** fields in `$create_account`, `$update_account` events
- **`$kyc`** complex type in `$create_account`, `$update_account`, `$transaction`, `$create_order`, `$update_order`, `$verification` events
- **`$geo`**, **`$bot_identification`** complex types in `$create_account`, `$update_account`, `$login`, `$transaction`, `$create_order`, `$update_order` events

## 1.7.0 (2025-12-03)

### Added
- **`$ip`** field support in events
- **`$user_email`** field in `$create_content`, `$update_content` events
- **`$verification_phone_number`** field in `$update_content` event
- **`$reviewed_user_id`** field in `$review` complex type

## 1.6.0 (2025-10-18)

### NuGet Package Updates
- Bumped `Newtonsoft.Json` from `13.0.2` to `13.0.4`
- Bumped `System.ComponentModel.Annotations` from `4.5.0` to `5.0.0`

### Breaking Changes
- **`$iata_carrier_code`** moved from `Booking` to `Segment` complex type (API v205 compliance)

### Added
- **`$exchange_rate`** field support in `$create_order`, `$update_order`, `$transaction`, `$wager` events and `$booking`, `$item`, `$discount` complex types
- **`$card_bin_metadata`** field in `$payment_method` complex type
- **`$promotions`** field in `$update_account` event
- **`$iata_carrier_code`** field in `Segment` complex type
- Apple Silicon (ARM64) native support (`osx-arm64` runtime)
- .NET 8.0 support (migrated integration tests from .NET 7)
- Comprehensive integration test coverage for all new fields

### Changed
- Renamed `Test.Integration.Net7` to `Test.Integration.Net` (targeting .NET 8.0)

## 1.5.0 (2024-12-24)

### Added
- iGaming Events API support
- New event type `$wager`
- Extra fields for `$deposit` and `$withdrawal` Transactions

## 1.4.0 (2024-09-27)

### Added
- Support for `$iata_carrier_code` field in `$booking` complex field

## 1.3.0 (2024-06-18)

### Added
- Warnings to Event Response

## 1.2.0 (2023-12-22)

### Fixed
- PSP Merchants API fixes

## 1.1.0 (2023-10-20)

### Added
- Score percentiles support in Score API

## 1.0.0 (2023-09-01)

### Changed
- Updates in Verification API (breaking changes - see README for examples)

## 0.13.0 (2023-08-31)

### Added
- Initial public release

## 0.12.0 (2023-08-28)

### Added
- Pre-release features

## 0.11.0-beta (2023-02-10)

### Added
- Beta release

## 0.10.1-beta (2022-12-05)

### Added
- Beta release
