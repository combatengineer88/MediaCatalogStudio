# Media Catalog Studio 1.0.0 — initial source release

Windows 10/11 x64, C# WPF, .NET 10, SQLite. This package is source, not a compiled installer. No Windows build or live API test was possible in the authoring environment.

## Build on Windows
1. Install the .NET 10 SDK and optionally Inno Setup 6.
2. Extract this archive, open PowerShell in the extracted folder, run `powershell -ExecutionPolicy Bypass -File .\Build.ps1`.
3. Run `dist\MediaCatalogStudio_1.0.0_Setup.exe` if Inno Setup was installed, or extract the generated portable ZIP and launch MediaCatalogStudio.exe.
Alternatively push all contents (including .github) to a GitHub repository and run the Windows build workflow. Tag v1.0.0 for a release.

## First use
Add folders on Dashboard. In Settings enter a TMDB API read access token from https://www.themoviedb.org/settings/api and save. Optional FFprobe executable path (otherwise PATH is tried). Scan; review uncertain matches in Metadata. Double-click to edit and lock metadata or search alternative matches. Collections include TMDB franchises, genres, decades, series, custom groups, possible duplicates. To add to a custom group, select catalog rows, switch to Collections, select the custom group and click Add selected catalog items. Missing Media checks TMDB franchise and series episode lists (including specials and potentially future entries). Not cataloged does not mean definitely absent from disk. Exports operate on the active view. Printable HTML can be printed to PDF using a browser.

Catalog and settings reside in %LOCALAPPDATA%\MediaCatalogStudio. Token is stored in local settings JSON in plaintext; do not share it. Backups cover SQLite catalog only; separately copy settings.json for custom groups and folders. No media files are modified by scanning, metadata edits or collection management. Disconnected files are retained with availability status; removing a source does not purge its catalog entries.

## Known limitations / future work
- Initial implementation uses TMDB and basic same-name NFO only. TVmaze, TVDB, OMDb, richer NFO and ID lookup remain to be implemented.
- Poster path is stored but poster browsing is not yet implemented. Theme changes window background only. Custom group creation, addition and deletion work in source; rename/removal of individual memberships not yet included. Universe groups can be created manually. No automatic universe mapping.
- No native PDF generation (print HTML instead), per-drive charts, collection completeness percentage, persistent column layouts, direct in-app installation of updates or update integrity verification yet. GitHub release checking and release-page opening are implemented. 
- Multi-episode filename parsing handles first episode only. Duplicate candidates are not content-hash verified. Cataloging large collections may be slow. API errors and unavailable files require review.
- Future extension interfaces for media server integrations and folder planning are present; no physical move/copy/delete implementation. Future folder organization should use preview, collision detection, explicit confirmation, verified transfers and a recovery journal.

## Acceptance checks (not yet executed on Windows)
- Build and launch; installer custom location and uninstall (catalog should remain).
- Scan folders on two drives with movie and episode samples; check file hashes before and after.
- Verify restart persistence, incremental scan, cancellation, locked metadata, disconnected drive behavior.
- With valid TMDB token, compare results with actual titles; verify ambiguous matches require review, franchise grouping and missing title results.
- Test editing via double-click, custom collection membership, duplicate candidates, filtering, exports and backup/restore.
- Test update checker with a configured GitHub repo.

## v1.1.1 — franchise and text catalog update
- Install over v1.0.0 using the same destination; catalog and settings remain in LocalAppData. Close the app before installation and back up the database plus settings.json first.
- Collections > Refresh franchises online checks existing movies by TMDB ID, retries unresolved matches, and checks known collection member IDs. Locked records are preserved. TMDB does not define every franchise; select movies and use Assign franchise to group these manually. This action locks the selected metadata; an empty name removes the assignment. Unambiguous title-only matches are marked probable and should be reviewed.
- Collections > New custom collection, select it, then Edit custom collection members. Search, check/uncheck titles, and save. Rename and delete are also available. No files are moved.
- File > Export organized text catalog (all media) exports available titles from the entire catalog, with franchises alphabetical and movies chronological within them, standalone movies alphabetical, TV series by season/episode, and other media last. Duplicate identified media are consolidated. Unavailable files are excluded and counted in the header. Current-view TXT export uses the same formatting except the missing media view.
- This release is source only; Windows compilation and runtime acceptance testing are required. Existing limitations in the previous release remain unless explicitly described above.

### v1.1.1
Adds in-app installer download, SHA-256 validation when GitHub supplies a digest, local catalog/settings backup, and interactive installation into the current installation directory. Relaunch through the installer checkbox. Windows runtime verification required.

### v1.2.0
Collection completeness distinguishes verified incomplete franchises from singleton unverified assignments. Use Refresh franchises online to discover membership and Refresh completeness to cache released TMDB collection parts; no media rescan required. Curated Star Wars and cinematic-universe lists cover theatrical films including selected releases through December 2026, not every spin-off or future release. Missing titles and percentages count distinct identified films, not files; unknown totals stay unknown. Existing metadata is not rewritten by the collection grouping layer.

### v1.3.0
Modernized sidebar, rounded controls, light/dark palettes, collection progress cards and bars. All curated universes are visible even with zero matched titles. Title/year fallback handles selected aliases. Hide selected genre, toggle all genres, or restore hidden genres in Collections; preferences persist and do not alter media or metadata.

### v1.3.1
Explicit foreground bindings for collection cards and completeness labels, plus theme-aware menu and status surfaces. Installer identity and catalog storage remain unchanged.

### v1.3.2
TV episode checks recover numbering from filenames and local episode NFOs, support combined episode files, respect locked corrections, include unambiguously matching unidentified series rows, and omit unaired episodes and specials. Unresolved local numbering is reported for review rather than guessing missing episodes. Existing media stays unchanged; rerun Check missing TV episodes.

### v1.4.0
Optional licensed TheTVDB v4 credentials in local settings; TVDB/TMDB selection, series identity assignment and aired/DVD/alternate order selection, TV series completeness summaries. TVDB data supplied by TheTVDB (https://thetvdb.com/). No key embedded. Existing files unchanged.

### v1.4.1
Provider attribution beside version badge and About > Credits. Official TMDB long logo source: https://www.themoviedb.org/assets/2/v4/logos/v2/blue_long_2-9665a76b1ae401a510ec1e0ca40ddcb3b0cfe45f1d51b77a308fea0845885648.svg (bundled SVG copied from arc-media-server attribution assets). This product uses the TMDB API but is not endorsed or certified by TMDB. Metadata provided by [TheTVDB](https://thetvdb.com).

### v1.4.2
TV series grouping prioritizes confirmed TVDB IDs, with unambiguous local TMDB crosswalks and conservative title fallback. Shared episode ordering and combined series collections; different confirmed identities stay separate. No file moves or title rewrites.

### v1.4.3
Combined TV episodes support spaced and compact E-prefixed ranges. Matching locked metadata preserves filename coverage; conflicting corrections remain authoritative.

### v1.4.4
Recalculate television completeness against current grouped local records using the fetched episode checklist; Collections refresh now checks TV when a series is selected. Episode diagnostics shows stored and counted episode numbers and provider checklist. Conflicting NFO is ignored only when filename and stored numbering agree.

### v1.4.5
Recover missing TMDB collection IDs by exact collection search and verified member identity, including locked records without IDs. Jurassic Park curated checklist, Mandalorian title alias, editable collection IDs, and explicit Link missing movie action. No media files changed.

### v1.4.6
Embedded approved Windows application, window and installer artwork.

### v1.5.0
Offline Help Center: full-text search, linked topics, persistent getting-started checklist, context-sensitive F1, direct tab navigation, and copyable instructions. Existing API settings unchanged.

### v1.5.1
High-contrast menu styling in both themes; persistent TV episode checklist cache with named episode properties, series identity/order/provider validation, last successful check date and recalculation on startup. Refresh TV episodes once after upgrade to populate the new cache. Failed or canceled refreshes retain compatible previous results.

### v1.5.2
Edit metadata now accepts explicit same-season episode lists (1,2), ranges (1-4), and mixed lists (1-3,5). Blank or -1 restores automatic filename/sidecar coverage. Explicit coverage takes precedence over automatic detection, persists in the existing JSON catalog records, and is shown in the Episodes column and counted uniquely in TV completeness and organized text export. Existing caches are recalculated without a new online scan when identity/order is unchanged. No original media files are changed.

### v1.5.3
Catalog maintenance: unlock selected metadata, remove selected catalog records without deleting media, filter unavailable files, review confirmed-missing records, and optionally retain missing records on rescan. Default automatic cleanup removes only files positively confirmed absent under successfully scanned accessible roots; unavailable, inaccessible, skipped or removed roots are retained. Catalog removal is backed up before SQLite deletion and custom memberships are cleaned. Explicit episode lists remain intact when unlocking.
