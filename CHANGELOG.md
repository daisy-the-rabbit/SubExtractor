# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.0.2] - 2026-12-07

### Security

- Fixed a path traversal where the language in a crafted VobSub `.idx` file could make the SRT or ASS file save outside the output folder.
- Disc volume labels are now cleaned before they are used in `.mpg` and `.bin` file names, so they cannot point outside the output folder.
- Fixed a possible out-of-bounds write when decoding a crafted Blu-ray (PGS) subtitle object placed away from the left edge.

### Fixed

- A malformed or truncated DVD no longer closes the application during extraction. An error message is shown, the run stops, and the status shows "Encoding failed" instead of "Encoding complete!".
- OCR no longer hangs on a subtitle image made of many scattered pixels. Such an image now shows no sections.
- Automatic character splitting now stops at its 2-second limit and skips very large blocks, so OCR no longer freezes on them.
- Blocks 1000 pixels or wider are now skipped by OCR instead of causing an error.
- Loading a Blu-ray `.sup` file with many palette updates no longer uses memory that grows with the square of the update count.
- Loading a VobSub `.idx` file with many timestamps no longer rescans the whole `.sub` file for each timestamp.

## [2.0.1] - 2026-07-09

### Security

- Fixed an out-of-bounds write in the DVD subtitle RLE decoder where a crafted subtitle packet could corrupt memory.
- Fixed an integer-overflow out-of-bounds write when decoding a Blu-ray (PGS) subtitle whose dimensions exceed supported limits.
- Hardened the DVD subtitle packet parser against malformed headers and a control-sequence loop that could hang the application.

## [2.0.0] - 2026-02-03

Major modernization of the codebase, bringing the application from .NET Framework to .NET 10 with extensive code and UI improvements.

### Added

- Light/dark theme support with restart-to-apply behaviour
- High-DPI support with configurable DPI mode setting:
  - **Per-Monitor** - Each monitor uses its own DPI scale; the application rescales when moved between monitors
  - **System** - Uses the DPI of the primary monitor for all displays
  - **Disabled** - No DPI scaling applied
- Option to hide the help text panel
- Dynamic listbox widths and aligned Settings dropdowns
- Unicode toolbar buttons

### Changed

- Retargeted from .NET Framework 4.0 to .NET 10 (`net10.0-windows`)
- Migrated all 3 projects (~31,000 LOC) from classic `.csproj` to SDK-style format
- All forms switched to `AutoScaleMode.Dpi` with 96 DPI baseline for consistent scaling
- Modern fonts: Segoe UI, Consolas, and Segoe UI Symbol
- Theme-aware system colors replacing hardcoded colour values
- C# records for data classes (`CellIdVobId`, `DemuxResult`, `EncodeMatch`, `CreateSubOptions`, `PartOfTitle`)
- `BinaryPrimitives` for big-endian binary reads/writes, replacing manual bit shifting
- `Span<T>` and managed arrays replacing `unsafe` pointer code
- Task-based `ReadAsync` replacing APM `BeginRead`/`EndRead`
- `using` declarations and `Dispose()` replacing manual `Close()`/`try-finally`
- File-scoped namespaces and collection expressions
- `FrozenDictionary` for static lookup tables
- `SortedSet` replacing `SortedDictionary` with null values
- Global usings to reduce per-file boilerplate
- Switch expressions, pattern matching, string interpolation, null-conditional event invocation

### Removed

- Legacy ClickOnce and bootstrapper properties
- Visual Studio installer project
- `GC.Collect()` calls and OOM-retry allocation patterns
- Dead code and unused project files
- OcrMap seed build steps that required a local `OcrMap.bin` file to build from source

### Fixed

- Various layout fixes and control anchoring improvements

## [1.0.3.2-beta] - 2013-01-26

Final release by Christopher R Meadowcroft on CodePlex. Targeted .NET Framework 4.0.

[Unreleased]: https://github.com/daisy-the-rabbit/SubExtractor/compare/v2.0.2...HEAD
[2.0.2]: https://github.com/daisy-the-rabbit/SubExtractor/releases/tag/v2.0.2
[2.0.1]: https://github.com/daisy-the-rabbit/SubExtractor/releases/tag/v2.0.1
[2.0.0]: https://github.com/daisy-the-rabbit/SubExtractor/releases/tag/v2.0.0
[1.0.3.2-beta]: https://web.archive.org/web/20171224054057/http://subextractor.codeplex.com/
