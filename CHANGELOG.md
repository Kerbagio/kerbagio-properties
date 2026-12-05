# Changelog

## 2.0.0 — December 2026

A rebuild of the 2025 project. It is still a Windows Forms app, now on .NET 10.

### Added
- SQLite database for users, listings, photos, documents, favorites, sales, messages and face templates.
- Roles: the first account is the administrator, who can make other users administrators.
- Listing approval: new listings wait for review and can be published or sent back with requested changes.
- Dashboard with platform totals and a listings-by-status chart.
- Inbox for messages from interested buyers, with unread counts in the sidebar.
- Sales records with a sold-versus-asking comparison and a full CSV report export.
- Mortgage calculator with a principal and interest breakdown and a buy-or-rent comparison.
- Optional sample data on first launch.
- Light and dark themes, plus a "match Windows" setting.
- 94 automated tests for the core logic.

### Changed
- Passwords use PBKDF2-SHA256 with 600,000 iterations and a salt per user, instead of plain SHA-256.
  Five wrong passwords lock the account for 30 seconds.
- The administrator is a real account instead of a hard-coded password.
- Face ID uses the pretrained YuNet and SFace models and stores 128-number face templates instead of photos.
- Every screen was redesigned: a resizable window with sidebar navigation, custom controls that stay
  sharp at any display scaling, inline error messages, and keyboard and screen-reader support.
- The start-screen skyline is drawn by code instead of loaded from an image.
- Prices are always shown in US dollars, whatever the Windows region settings.
- App data lives in `%LOCALAPPDATA%\KerbagioProperties` instead of next to the program.

### Fixed
- Lists showing stale data after changes.
- Broken or repeated text from joining strings for the CSV files.
- Listings not tied to the user who created them.
- Buttons running their action twice and duplicate message boxes.
- Unexpected errors closing the app. They are now logged to `logs\errors.log`.

## 1.0.0 — May 7, 2025

The original first-year project (USJ, INCI), built May 2–7, 2025. Windows Forms on .NET 8, CSV
files for storage, SHA-256 password hashing and an experimental OpenCvSharp Face ID. The code is in
[`v1/`](v1) and the report is in [`docs/2025/`](docs/2025).
