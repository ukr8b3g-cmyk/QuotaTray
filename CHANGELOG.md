# Changelog

## 0.2.14 - 2026-12-15

- Detect the CLI bundled with the official Microsoft Store / MSIX Codex desktop app after existing CLI paths.

## 0.2.13 - 2026-11-27

- Add opt-in Windows tray notifications for new stable releases. While running, QuantaTray checks the public GitHub latest-release API at most once every 24 hours.
- Remember notified versions across restarts and keep the release page accessible from the tray menu. Downloads and installation remain manual.

## 0.2.12 - 2026-11-27

- Show all reset-credit cards in the detailed overview, wrapping extra rows and grouping credits whose expiry details were omitted.
- Show reported five-hour windows, reset times, limit-reached reasons and spending-limit notices in the overview.
- Distinguish `xhigh` from `max` and Fast from Ultrafast in local usage analysis. Rebuild older scan caches on the first enabled scan.

## 0.2.11 - 2026-10-24

- Close history-export streams before moving temporary files on Windows, clean temporary files on failure/cancellation, and report export outcomes without crashing the app.
- Require a fresh successful quota observation before confirming a reset; cached results from timeouts, disconnections or missing weekly buckets cannot confirm it.
- Preserve newer polling success, failure and updating states while reset-history persistence completes, using the latest successful observation as the baseline.
- Apply retention consistently to stored aggregates, cached contributions and activity counts, including unchanged scans and cache rebuilds.
- Automatically reparse truncated caches when retention is extended or made unlimited, including after restart; retry failed reparses without claiming complete coverage.
- Resolve the current usage period from matching, confirmed resets within the current quota window instead of stale, future or unrelated history.
- Keep whole-period token, time, turn and reasoning totals independent of top-model display/grouping; use the full-period denominator for model shares.
- Preserve effective token totals when reported totals are absent in part of the input, without double-counting cached-input or reasoning-output subsets.
- Dispose replaced dashboard controls and their owned fonts to bound resources during repeated refreshes.
- Add regression coverage for all nine fixes. Windows validation: 256 distinct C# tests passed, plus the original three reproduction checks; the 2,000-refresh test kept GDI/USER counts stable. Full-day soak, real-account operation and installer execution remain unverified.
- Publish locally built Windows x64 installer and portable packages from the release tag, verify uploaded bytes by re-download, and preserve previous releases and settings compatibility.

## 0.2.10 - 2026-10-06

- Contain per-file `InvalidDataException`, including the 512 MiB decompression limit, so healthy files and scan-cache writes can complete after a rejected file.
- Retain compatible previous contributions on file errors without restoring incompatible old parser caches or counting partially read failed files.
- Keep the 512 MiB output, 64 MiB decoder-window and 4 MiB metadata-line bounds unchanged.
- Replace misleading disabled placeholders with explicit waiting, scanning, failed, empty, partial-result and previous-result states; retain prior results on failed refreshes.
- Show current scan state when Settings is opened during a scan, and keep diagnostics limited to error stage/type rather than session content or paths.
- Add synthetic scanner and Windows UI regressions, including one streamed test beyond the real 512 MiB limit.
- Publish new verified 0.2.10 packages without changing previous release assets.

## 0.2.9 - 2026-10-06

- Tolerate null, absent and malformed optional quota-window/reset-credit fields without discarding valid weekly quota data.
- Prefer best-effort observed `token_usage_record` response usage; legacy snapshot fallback no longer adds repeated notifications or context-only estimates.
- Read service tier from `thread_settings_applied` while preserving older turn-context metadata support.
- Read optional `.jsonl.zst` rollouts with bounded streaming decompression and count raw/compressed siblings once; rebuild old parser caches.
- Retry incomplete trailing JSONL/UTF-8 rows on the next scan rather than checkpointing past them.
- Keep account usage refresh RPC/timeout failures and shutdown cancellation inside a privacy-safe UI boundary, retaining the last successful snapshot.
- Bundle native .NET libraries for self-contained portable launches, copy complete publish output, and include third-party notices in the installer.
- Verify Windows x64 package metadata, archive contents, and SHA-256 checksums before publishing a new release.
- Repair invalid YAML in two legacy DPI maintenance workflows and make both explicitly manual-only.

## 0.2.8 - 2026-09-27

- Fixed the usage-analysis reasoning breakdown chart when a token category is too small for GDI+ to draw as an arc.

## 0.2.7 - 2026-08-28

- Enlarged and rebalanced the tray icon artwork so its numeric value remains legible, including `100`, without changing the Windows tray slot.
- Changed recent reset history to four rows and made the full-history window owned, reusable, and modeless.
- Added read-only purchased-credit balance and official account token usage from Codex App Server.
- Added opt-in, privacy-limited local plugin/tool and skill counters.
- Extended the usage dashboard vertically with DPI-aware scrolling while keeping Mini and Compact unchanged.
- Added independent remembered positions for Mini, Compact, and Detail so switching panel sizes no longer moves another mode.
- Added settings schema 7 migration for the v0.2.7 defaults and per-mode positions.

## 0.2.6 - 2026-07-30

- Replaced custom PerMonitorV2 top-level window resizing with OS-managed DPI-unaware GDI scaling so each complete window and its controls scale together.
- Removed the v0.2.5 logical DPI window manager and its duplicate `WM_DPICHANGED` size calculations.
- Added a one-time settings migration that resets potentially doubled Detail and Settings heights saved by v0.2.5.
- Added regression checks for the GDI-scaling manifest, startup path, and DPI-height migration.
- Updated source and installer metadata to 0.2.6.

## 0.2.5 - 2026-07-30

- Added one shared logical-DPI window-sizing manager for Mini, Compact, Detail, and Settings.
- Explicitly scales top-level client, minimum, and maximum sizes from the 96-DPI design baseline on initial display and after `WM_DPICHANGED`.
- Preserves user-resized logical heights for Detail and Settings while changing monitor DPI.
- Added regression tests covering all four primary windows and 200% scaling conversions.
- Updated source, installer, README, and release metadata to 0.2.5.

## 0.2.4 - 2026-07-30

- Reworked the shared frameless-form DPI foundation so all custom windows use a consistent 96-DPI design baseline with PerMonitorV2 scaling.
- Removed the custom physical-width lock and manual `WM_DPICHANGED` width handling that could keep top-level widths from following child-control scaling at 200%.
- Kept fixed-width behavior through DPI-scaled `MinimumSize` and `MaximumSize` constraints managed by current WinForms.
- Corrected the application manifest to declare the supported Windows 10/11 compatibility identifier.
- Added regression coverage for the shared DPI baseline, removal of physical width locking, fixed-width constraints, and manifest declarations.
- Updated the source and packaging version to 0.2.4.

## 0.2.3 - 2026-07-30

- Increased the compact panel's logical width and card space to prevent clipped headings, reset dates, quota information, and toolbar controls on high-DPI displays.
- Enabled explicit DPI autoscaling for the compact form while retaining the existing PerMonitorV2 process configuration.
- Allowed reset and reset-credit text to use additional vertical space instead of being truncated.
- Updated the release version to 0.2.3.

## 0.2.2 - 2026-07-29

- Fixed the Overview "Show all" action so it opens every retained reset-history record instead of only the recent in-memory subset.
- Read all retained monthly history JSONL files in newest-first order while skipping only damaged or unsupported rows.
- Kept the compact and detailed recent-history limits unchanged.
- Added regression coverage for multi-month history, damaged rows, recent-count behavior, and the Show all click event.

## 0.2.1 - 2026-07-26

- Finalized the overview and usage-analysis layouts, compact presentation, colors, icons, and spacing.
- Restricted the shipped UI languages to Japanese and English, with Windows-language auto selection and English fallback.
- Added localized mouse-over help to view controls, tabs, usage-analysis fields, and key settings.
- Fixed mini click-through previews becoming transparent or visually lost while switching views or opening Settings.
- Increased and migrated the settings-window height, derived its content area from the runtime client size, and prevented initial scrollbars and overlapping controls.
- Added regression coverage for language choices, localized help, layered-window opacity, settings migration, scrolling, spacing, and overlap.

## 0.2.0 - 2026-07-26

- Rebuilt the detailed view as a fixed-width overview and per-model usage-analysis dashboard.
- Added opt-in, read-only local Codex session aggregation for model, reasoning level, service tier, token breakdown, elapsed time, and turn count.
- Added persistent offline reset detection, 20-second confirmation, classification, and restart-safe deduplication.
- Expanded Settings to thirteen categories with cancelable live previews, separate height persistence, retention, exports, diagnostics, and cache controls.
- Added atomic state, settings, aggregate, and scan-index storage with incremental append scanning and bounded retention.
- Preserved mini and compact behavior and added regression coverage for sizing, click-through, theme, accent, opacity, and localization.
- Updated the portable and installer release version to 0.2.0.

## 0.1.3 - 2026-07-25

- Expanded the Japanese README with contextual settings screenshots, recovery guidance, reset-history behavior, and issue-reporting instructions.
- Added an opt-in titleless mini view with compact/detail recovery actions.
- Added an opt-in mini-view click-through mode recoverable from the tray.
- Fixed click-through mini panels becoming faint, disappearing behind other windows, or failing to return after Settings closes.
- Serialized live settings previews and safely restored the active panel after repeated theme, accent, or language changes.
- Added shared mini/compact/detail positioning, missing-monitor recovery, and position-only/full reset actions.
- Added a clickable GitHub repository link to the About dialog.
- Fixed live theme, accent, language, and display changes that could close Settings, raise WinForms handle errors, or terminate the app.
- Kept Settings modeless so compact and detailed panels remain interactive, and restricted click-through to the mini panel.
- Fixed localized quota headings overlapping the remaining percentage.
- Applied opacity, always-on-top, position lock, position memory, and edge snap to quota panels while keeping Settings opaque.
- Applied the selected accent to normal quota values and added optional one-decimal quota display.

## 0.1.2 - 2026-07-25

- Fixed the opacity control so changes apply while the slider is moving.
- Added live dark, light, and Windows-system theme switching.
- Added live accent-color and language switching for panels, settings, and the tray menu.
- Added runtime appearance and localization regression tests.

## 0.1.1 - 2026-07-25

- Renamed the product, executable, and release assets from QuantaTrain to QuantaTray.
- Fixed shutdown deadlock that could leave an invisible process blocking relaunch.
- Added an explicit detailed-to-compact view control and reduced both panel sizes.
- Made the recent reset history card grow only as entries are added.
- Keep compact and detailed panels open until their close button is pressed.
- Continue Codex CLI discovery past inaccessible PATH entries.
- Detect the official per-user standalone Codex CLI package cache.
- Retry Codex discovery and connection when Refresh is pressed before polling starts.

## 0.1.0 - 2026-07-25

- Added a Windows tray monitor for the Codex weekly usage limit.
- Added compact and detailed panels, reset-credit metadata, and local reset history.
- Added official Codex App Server authentication and stdio JSONL integration.
- Added ten UI languages and per-user/portable data modes.
- Added x64 installer and portable packaging automation.
- Fixed unstable selection when App Server returns multiple seven-day limits.
- Fixed corrupted settings navigation labels.
- Added graceful shutdown and installer force-close fallback for upgrades.
