# Kerbagio Properties

[![Build and test](https://github.com/Kerbagio/kerbagio-properties/actions/workflows/build.yml/badge.svg)](https://github.com/Kerbagio/kerbagio-properties/actions/workflows/build.yml)

**Real Estate You Can Trust.** A Windows desktop app for listing, browsing, comparing and selling
properties, with an approval workflow for administrators and an optional Face ID sign-in.

![Kerbagio Properties dashboard](docs/screenshots/2026-dashboard.png)

Kerbagio Properties started in May 2025 as my first-year computer science project. In December
2026 I came back to it and rebuilt it as version 2, keeping Windows Forms so the two versions can
be compared side by side.

| | Version 1 | Version 2 |
|---|---|---|
| **Built** | May 2–7, 2025 | December 2026 |
| **Context** | First-year final project, USJ, INCI | Rebuild of the same project |
| **Code** | [`v1/`](v1), tag [`v1.0.0`](../../tree/v1.0.0) | [`src/`](src), [`tests/`](tests) |
| **Write-up** | [Project report (PDF)](docs/2025/AK17_Report.pdf) | This README, [CHANGELOG](CHANGELOG.md), [project overview (PDF)](docs/project-overview.pdf) |

## From 2025 to 2026

The 2025 report ended with a list of challenges and limitations. Version 2 was built to answer them
one by one.

| What the 2025 report said | What version 2 does |
|---|---|
| All data lived in CSV files. The list "did not properly refresh" and joined strings "often resulted in broken formatting or repeated data". | A SQLite database with real tables for users, listings, photos, documents, favorites, sales, messages and face templates. Every screen reads straight from it. |
| Passwords were hashed with plain SHA-256, without a salt. | PBKDF2-SHA256 with 600,000 iterations and a random salt per user. Five wrong passwords lock the account for 30 seconds. |
| The administrator password was hard-coded, "which is insecure and not suitable for real-world deployment". | Real roles. The first account created is the administrator, who can make other users administrators. Permissions are checked in the core services, not just hidden in the UI. |
| "Listings were not always correctly tied to individual users." | Every listing has an owner. Members manage their own listings, and new listings wait for an administrator to publish them or request changes. |
| Face ID compared saved photos pixel by pixel and had "poor recognition accuracy under different lighting or angles". | Pretrained neural networks: YuNet finds and aligns the face, SFace turns it into 128 numbers. Sign-in needs several matching camera frames in a row. No photo of anyone is ever stored. |
| Buttons fired more than once and "message boxes appeared twice". | Every screen was rebuilt. Mistakes show up as messages under the field they are about, not as stacks of pop-ups. |
| The goal was "a more polished UI". | A resizable window with sidebar navigation, light and dark themes, custom-drawn controls that stay sharp at any display scaling, keyboard navigation and screen-reader names. |
| *(not in the report)* Prices followed the Windows region settings, so they could show as £. | Prices are always shown in US dollars. |
| *(not in the report)* An unexpected error closed the app. | Errors are written to `logs\errors.log` and the app shows a short message instead of closing. |
| *(not in the report)* No automated tests. | 97 automated tests cover accounts, listings, approvals, sales, messages, reports, the mortgage maths and Face ID matching. |

### Before and after

| 2025 | 2026 |
|---|---|
| ![2025 start screen](docs/screenshots/2025-start.png) | ![2026 start screen](docs/screenshots/2026-start.png) |
| ![2025 property list](docs/screenshots/2025-properties.png) | ![2026 browse page](docs/screenshots/2026-browse-light.png) |

The night skyline from 2025 is still there. The original was a generated picture. In version 2 it
is drawn by code in the brand's navy and gold, so it stays sharp at any window size.

## What it does

**For everyone**
- Browse published listings with search, price and bedroom filters, sorting and saved favorites.
- Compare up to three properties side by side, with the best value in each row marked.
- Open a listing for its photos, details and documents, and contact the owner.
- Estimate a mortgage payment and compare it with renting.

**For listing owners**
- Create and edit listings with photos (JPG, PNG or WebP) and documents (PDF, Word or image files).
- Track each listing's review state, read messages from interested buyers and record sales.

**For administrators**
- See platform totals and listings by status on the dashboard.
- Publish listings or send them back with requested changes.
- Manage user accounts and roles.
- Review recorded sales and export a full CSV report.

<table>
  <tr>
    <td><img src="docs/screenshots/2026-listing.png" alt="Listing details"></td>
    <td><img src="docs/screenshots/2026-editor.png" alt="Listing editor"></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/2026-approvals.png" alt="Approvals"></td>
    <td><img src="docs/screenshots/2026-inbox-light.png" alt="Inbox in the light theme"></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/2026-mortgage-light.png" alt="Mortgage calculator"></td>
    <td><img src="docs/screenshots/2026-faceid-setup.png" alt="Face ID setup"></td>
  </tr>
</table>

The screenshots use the sample data the app offers on first launch. The people and listings in them
are made up.

## Face ID

Face ID is optional. It is set up from Settings and always sits next to a normal password sign-in.

1. **Setup.** After confirming your password, the camera takes 5 captures. For each one, YuNet
   finds the face and its landmarks, the face is aligned, and SFace turns it into a list of 128
   numbers.
2. **Storage.** Only those numbers are saved, in the local database. No photo or video frame is
   written to disk.
3. **Sign-in.** Each camera frame is compared with the saved templates using cosine similarity, and
   the user is signed in when 3 frames in a row match the same account.

Face ID is a convenience, not a security guarantee: it cannot tell a real face from a photo of
one, so a strong password still matters. The two models come from the
[OpenCV Model Zoo](https://github.com/opencv/opencv_zoo) and run on the computer, offline.

## Build and run

You need Windows 10 or 11 and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
dotnet run --project src/Kerbagio.App
```

The first build downloads the two face models (about 37 MB) and checks them against known SHA-256
hashes. To run the tests:

```powershell
dotnet test --project tests/Kerbagio.Core.Tests
```

On first launch the app asks you to create the administrator account and offers sample listings.

| What | Where |
|---|---|
| Database, photos, documents, logs | `%LOCALAPPDATA%\KerbagioProperties` (set `KERBAGIO_DATA` to use another folder) |
| Exported reports | `Documents\Kerbagio Properties\Reports` |

## Project structure

```
src/
  Kerbagio.Core/     accounts, listings, approvals, sales, messages, reports, mortgage maths (SQLite + Dapper)
  Kerbagio.FaceId/   camera capture, YuNet face detection and alignment, SFace embeddings (OpenCvSharp)
  Kerbagio.App/      the Windows Forms app: theme, custom controls, pages and dialogs
tests/
  Kerbagio.Core.Tests/   automated tests (xUnit)
v1/                  the original May 2025 project, unchanged except for a redacted password
docs/2025/           the original 2025 report and README
```

## License

Copyright © 2025–2026 Anthony Kerbage. All rights reserved. The code is published to be read, not
reused. See [LICENSE](LICENSE). Third-party components keep their own licenses, listed in
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
