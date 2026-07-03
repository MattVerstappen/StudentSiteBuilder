# StudentSiteBuilder v0.1.0 Itch.io Draft Release

## What This Release Is

StudentSiteBuilder is an early Windows desktop app for creating local static student portfolio websites. It copies a selected template, edits JSON data files, and previews the generated website through a local server.

This release is intended for first user testing. It is not a full website builder and does not publish directly to GitHub.

## How to Run

1. Download and unzip `StudentSiteBuilder-Windows-v0.1.0.zip`.
2. Open the extracted folder.
3. Open the `app` folder.
4. Run `StudentSiteBuilder.App.exe`.

The package is published as a self-contained Windows build, so users should not need to install the .NET runtime separately.

## What the App Does

- Creates a new website by copying a portfolio template.
- Provides a Quick Start wizard for first-time users.
- Edits profile information, social links, projects, theme settings, images, CV/documents, and README guidance.
- Creates local JSON backups before changed profile, project, or settings files are overwritten.
- Previews the selected website on `localhost` so JSON-driven content loads correctly.

## Publishing Generated Websites

StudentSiteBuilder creates static websites that can be published with GitHub Pages, but it does not commit, push, or publish anything itself.

Recommended beginner workflow:

1. Use StudentSiteBuilder to create and preview a website folder.
2. Open GitHub Desktop.
3. Add the generated website folder as a repository.
4. Commit the website files.
5. Publish or push the repository to GitHub.
6. In GitHub, open the repository settings.
7. Go to **Pages**.
8. Choose the branch and root folder, then save.

## Included Templates

The release includes the reusable templates from `templates/`. These are required by the app when creating new websites.

## Current Limitations

- No direct GitHub publishing.
- No automatic commits.
- No AI features.
- No full visual drag-and-drop designer.
- Generated websites are static HTML, CSS, JavaScript, and JSON.
- This is an early draft release for testing, so users should keep backups of important website folders.

## Release Package Layout

```text
StudentSiteBuilder-Windows-v0.1.0/
app/
  StudentSiteBuilder.App.exe
  runtime and app support files
templates/
  reusable website templates
README.md
RELEASE_NOTES.md
```

## Developer Build Command

```powershell
dotnet build app/StudentSiteBuilder.sln
```
