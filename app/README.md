# StudentSiteBuilder App

StudentSiteBuilder is a C# WPF desktop app for creating and editing static student portfolio websites that can be published with GitHub Pages.

## Open the Solution

Open `app/StudentSiteBuilder.sln` in Visual Studio. Set `StudentSiteBuilder.App` as the startup project if Visual Studio does not select it automatically.

## Run the App

Press `F5` in Visual Studio, or run:

```bash
dotnet run --project app/StudentSiteBuilder.App
```

## Current Features

- Create a new website by copying a selected template from `templates/`.
- Create a first website through the Quick Start onboarding wizard.
- Validate an existing StudentSiteBuilder website folder.
- Edit profile data, social links, projects, settings, and README publish guidance.
- Copy profile images, project images, and CV/document files into the website assets folders.
- Open the selected folder and preview it through an app-managed localhost server.
- Create timestamped backups before changing `profile.json`, `projects.json`, or `settings.json`.

## Theme Architecture

- Templates are reusable website blueprints in `templates/`.
- Theme presets are built-in starting values defined in the app's `ThemePresetService`.
- Custom student themes are saved only in the selected website folder at `assets/data/settings.json`.
- Applying a preset fills the editable theme fields and saves those values to the selected website's `assets/data/settings.json`.
- Applying a preset does not create a template or modify reusable template folders.

## Current Limitations

- The app does not publish directly to GitHub.
- Use GitHub Desktop to commit and push website files.
- Automatic commits, AI features, and a full visual website designer are not included yet.
- Theme, profile, project, and social edits update JSON files in the selected website folder. The app does not physically rewrite HTML or CSS for normal content changes; templates apply JSON settings at runtime.
- Older generated websites may need to be recreated or updated if they do not contain the current theme-builder JavaScript and CSS variable support.

## Recommended Testing Workflow

1. Run the app.
2. Use Create New Website to copy `DefaultPortfolio` or `CleanResume` into a test folder.
3. Select the copied website folder and validate it.
4. Edit profile, social links, projects, settings, and assets.
5. Check `assets/data/backups/` after saving changed JSON files.
6. Open Website Preview. The app serves the selected website folder on `localhost` so JSON-driven profile, project, and theme data can load correctly.
