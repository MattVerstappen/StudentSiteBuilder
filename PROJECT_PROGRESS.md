# StudentSiteBuilder Project Progress

## Project Goal

StudentSiteBuilder is a C# WPF desktop app for creating and managing static GitHub Pages student portfolio websites. It is aimed at students who need a beginner-friendly way to create portfolio sites with plain HTML, CSS, JavaScript, and JSON data.

The app edits generated website folders. Reusable templates in `templates/` should not be edited during normal student work.

## Current Folder Structure

```text
StudentSiteBuilder/
app/
  StudentSiteBuilder.sln
  README.md
  StudentSiteBuilder.App/
    Models/
    Services/
    ViewModels/
    Views/
docs/
  theme-references.md
templates/
  DefaultPortfolio/
  CleanResume/
PROJECT_PROGRESS.md
AGENTS.md
```

Each template contains root HTML pages, `README.md`, `template.json`, and an `assets/` folder with CSS, JavaScript, JSON data, images, and docs.

## Completed App Versions

- v1: Open and validate an existing website folder; load, edit, and save profile data.
- v2: Create New Website by copying a reusable template into a chosen destination.
- v3: Project Manager for loading, adding, editing, removing, featuring, and saving projects.
- v4: Asset Manager for profile image, CV/document, project image uploads, and JSON path updates.
- v5: README and Publish Guide with checklist, folder opening, README opening, and marker-safe README updates.
- v6: Settings / Theme Editor for `assets/data/settings.json`.
- v7: Social Links and Contact Editor using `profile.json`.
- v8: Polish, safety, JSON backups, reusable template warnings, preview button, and app README.
- v9: UI/UX layout polish with clearer sections and status area.
- v10: Custom Theme Builder with built-in presets and JSON-driven template theme support.
- v11: Project gallery image support with project-page gallery rendering.
- v12: Multiple template support with template detection, `template.json` metadata, and `CleanResume`.

## Current Templates

- `templates/DefaultPortfolio/`: flexible general student portfolio.
- `templates/CleanResume/`: clean resume-style portfolio starter.

Both templates support:
- `assets/data/profile.json`
- `assets/data/projects.json`
- `assets/data/settings.json`
- `assets/data/site.json`
- custom theme fields
- project gallery images
- GitHub Pages without a build step

## Theme Preset System

Templates, presets, and custom themes are separate:

- Templates are reusable website structures in `templates/`.
- Theme presets are built-in starting values defined in `ThemePresetService`.
- Custom user theme values are saved only to the selected generated website at `assets/data/settings.json`.

Current presets:
- Neon Arcade
- Soft Studio
- Clean Resume
- Pixel Terminal
- Gallery Bloom
- Bold Indie

Templates apply settings at runtime through `assets/js/main.js` and `--ssb-*` CSS variables in `assets/css/style.css`.

## Current Save Behavior

Actions that save immediately:
- Create Website copies the selected template and loads the generated folder.
- Apply Preset writes the preset directly to `SelectedFolder/assets/data/settings.json`.
- Remove Project updates `SelectedFolder/assets/data/projects.json` after confirmation.
- Choose Profile Image copies the image and updates `profile.json`.
- Choose CV/Document copies the file and updates `profile.json`.
- Choose Project Image copies the image and updates `projects.json`.
- Add/Remove/Reorder Gallery Image updates `projects.json`; removing does not delete the image file from disk.
- Create/Update README writes `SelectedFolder/README.md`.

Actions that require a save button:
- Profile text edits require `Save Profile`.
- Social/contact edits require `Save Social Links`.
- New project and project field edits require `Save Project Changes`.
- Manual theme field edits require `Save Settings`.
- Reset Theme Defaults changes fields in the app only until `Save Settings` is clicked.

Changed JSON files create timestamped backups in `assets/data/backups/` when the saved JSON differs.

## Current Preview Behavior

Preview uses an app-managed localhost static server, not `file:///`.

The preview server:
- serves the current `SelectedFolder`
- opens `http://localhost:<port>/index.html?v=<timestamp>`
- shows selected folder, served root, and preview URL in the status message
- restarts when `SelectedFolder` changes

This allows JSON-driven profile, project, gallery, and theme data to load correctly.

## Current Known Limitations

- The app does not publish directly to GitHub.
- GitHub Desktop is still the recommended commit/push workflow.
- No GitHub API integration.
- No automatic commits.
- No AI features.
- No full visual website designer.
- No multiple-template editing UI beyond template selection for website creation.
- Older generated websites may need to be recreated or manually updated if they lack the current theme-builder JS/CSS support.

## Recommended Next Steps

1. Real-user test the full create/edit/preview workflow on generated sites.
2. Add clearer in-app dirty-state indicators for fields that require Save buttons.
3. Add a guided first-run workflow for create, edit profile, add project, apply theme, and preview.
4. Add a safe template-update or migration workflow for older generated websites.
5. Improve visual distinction between available templates without changing the data contract.
6. Prepare release notes and a beginner testing checklist.

## Build

Build command:

```powershell
dotnet build app\StudentSiteBuilder.sln
```

Latest known build status:

```text
Build succeeded.
0 Warning(s)
0 Error(s)
```
