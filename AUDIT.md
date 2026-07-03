# StudentSiteBuilder Audit - feature/audit-and-improvements

This document is the working plan for the audit-and-improvements branch. It records what was
found during the read-only audit phase and the order in which fixes and improvements are applied.
Hyphens are used throughout instead of dashes.

## Overall assessment

The app is more solid than the "correctness problems" report suggested. It was built over 15
versions and already has: JSON backups before writes, no-op write skipping, template-folder write
guards with confirmation, preview-server path-traversal protection, and graceful handling of most
missing files. The real issues are a smaller set of genuine bugs plus the structural and UX gaps
listed in the improvement brief.

## 1A - Critical bug findings

1. Preview server is never stopped when the main window closes. There is no Closed/Exit handler in
   MainWindow or App. The HttpListener background loop only dies on process exit. (Confirmed)
2. ProjectDataService.LoadProjectsAsync calls NormalizeForEditing on every deserialized element
   without filtering nulls. A `[null]` entry or a null element in projects.json throws
   NullReferenceException during load. (Confirmed, edge case)
3. GetNextGalleryImageIndex returns existing-count + 1 rather than max-existing-index + 1, so after
   a middle gallery image is removed the next add can target an already-used index. A while-loop
   masks the collision, but the index numbering becomes misleading. (Confirmed, low severity)
4. Reads use File.OpenRead directly (LoadProfileAsync, LoadProjectsAsync, LoadSettingsAsync). A
   missing or malformed file throws; callers wrap in try/catch, but there is no central,
   null-returning, logged read path as the brief requests.

Not bugs (verified safe): template-folder writes are intentionally allowed behind a confirmation;
no-op saves are skipped by JsonBackupService; social links with blank values are omitted on save;
ShortBio/Image/Cv are preserved across profile saves (not overwritten with blanks); JsonExtensionData
preserves unknown JSON fields (for example settings.showProjectCategories).

## 1B - UX and flow gaps

- Tabs are always enabled even with no valid website loaded (individual controls are gated, but the
  tab headers are not).
- Status is a single wrapped label in the header, not a proper status bar with colour states and a
  preview-server Running/Stopped indicator.
- No completion screen or per-step gating in Quick Start.
- Template Browser has no search/filter, no category sort, no styled placeholder when a preview
  image is missing (the Image control just renders blank), and no galleries/theme badges.

## 1C - Code quality

- Magic strings for JSON and asset paths are scattered across ValidationService, AssetManagerService,
  PreviewServerService, TemplateService, and the ViewModel.
- No central logging.
- MainViewModel is 2385 lines (acceptable for a single-window MVVM app, but large).

## 1D - Template system

- LoadTemplateInfo already handles missing template.json, malformed JSON, missing metadata fields,
  and missing preview images by adding warnings and falling back to folder-derived values. Good.
- Preview image path resolves to "" when missing; the UI needs a visible placeholder.

## Delivery order

- audit: this document
- fix: preview server lifecycle, null-safe project load, gallery index numbering
- refactor: AppConstants, Logger, JsonHelper, WebsiteFolderValidator wired into existing services
- feat: UX (tab enabling, status bar states, preview indicator), template browser, quick start
- chore: dead code and doc comments
