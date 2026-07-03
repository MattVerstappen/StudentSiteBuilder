# StudentSiteBuilder Static Portfolio Template

This is the first generated static website template for StudentSiteBuilder. It is a plain HTML, CSS, and JavaScript student portfolio that works on GitHub Pages.

## File Structure

```text
index.html
about.html
projects.html
contact.html
project.html
README.md
assets/css/style.css
assets/js/main.js
assets/js/projects.js
assets/js/individual-project.js
assets/data/site.json
assets/data/profile.json
assets/data/projects.json
assets/data/settings.json
assets/images/profile/
assets/images/projects/
assets/images/general/
assets/docs/
assets/docs/sample-cv.txt
```

## How to Edit

- Edit `assets/data/profile.json` to change the student's name, bio, skills, email, CV link, and social links.
- Edit `assets/data/projects.json` to add, remove, or update projects.
- Edit `assets/data/site.json` for site-wide wording.
- Edit `assets/data/settings.json` for display settings.
- Place profile images in `assets/images/profile/`.
- Place project images in `assets/images/projects/`.
- Place PDFs and documents in `assets/docs/`.
- Replace `assets/docs/sample-cv.txt` with the student's real CV, then update the `cv` value in `assets/data/profile.json`.

Keep HTML files at this template root, beside `assets/`. Keep CSS in `assets/css/`, JavaScript in `assets/js/`, and JSON in `assets/data/`.

## Preview Locally

Open `index.html` from `templates/DefaultPortfolio/` in a browser. If your browser blocks loading local JSON files, run a simple static server from this folder and open the shown local URL.

## Publish with GitHub Pages

1. Create a GitHub repository.
2. Upload these files and folders to the repository root.
3. In GitHub, open Settings, then Pages.
4. Set the source to the main branch and root folder.
5. Save and wait for GitHub Pages to publish the site.

Use relative paths like `assets/css/style.css` so the site works from a GitHub Pages project URL.
