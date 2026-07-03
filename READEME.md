# StudentSiteBuilder

StudentSiteBuilder is a beginner-friendly Windows desktop app that helps students create personal portfolio websites from templates. It is designed for people who want a clean portfolio site without having to build every page, data file, and folder structure from scratch.

## What the Application Does

StudentSiteBuilder helps users:

- Create a new website from a template.
- Choose from multiple portfolio templates.
- Browse templates in the Template Browser.
- Edit profile information and social/contact links.
- Manage projects.
- Add project images and gallery images.
- Add a profile image and CV/document.
- Customize theme colours, fonts, and card styles.
- Preview the generated website locally.
- Create or update a README for the generated website.
- Prepare the website for GitHub Pages publishing.

## Who It Is For

StudentSiteBuilder is for students, beginner developers, game developers, artists, designers, researchers, and creative students who need a portfolio website but do not want to manually build everything from scratch.

It is especially useful for students who want to show projects, artwork, research, software work, game development work, or general creative work in a simple static website.

## How It Works

The basic workflow is:

1. Choose or create a website folder.
2. Select a template.
3. Edit profile details, social links, projects, assets, and theme settings.
4. Preview the site locally through the app.
5. Publish later using GitHub Desktop and GitHub Pages.

StudentSiteBuilder creates and edits local website files on your computer. The generated website can then be uploaded or published using your preferred workflow.

## Important Note About GitHub

StudentSiteBuilder does not currently publish directly to GitHub and does not push files automatically.

The app creates and edits local static website files. Users can publish those files manually using GitHub Desktop, GitHub Pages, or another workflow they are comfortable with.

## Templates

Templates control the layout and structure of the generated website. Theme settings control colours, fonts, and card styling.

Current templates include:

- CleanResume
- CleanStudentResume
- DefaultPortfolio
- GameArtistGallery
- GameDevShowcase
- PixelDeveloper
- ResearchPortfolio

## Template Browser

The app includes a Template Browser where users can view detected templates, read descriptions, see categories, check support for custom themes and project galleries, and choose which template to use before creating a website.

Template preview images help users compare templates before choosing one.

## Generated Website Structure

Generated websites are static HTML, CSS, JavaScript, and JSON projects. They do not require React, Node, npm, or a build step.

Generated sites include files and folders such as:

- `index.html`
- `about.html`
- `projects.html`
- `project.html`
- `contact.html`
- `assets/css/style.css`
- `assets/js/`
- `assets/data/`
- `assets/images/`
- `assets/docs/`

## Local Preview

StudentSiteBuilder uses a local preview server so generated websites can be previewed correctly in a browser.

This is important because the websites load profile, project, and settings data from JSON files. Opening HTML files directly with `file://` can prevent that data from loading correctly in some browsers.

## Current Status

StudentSiteBuilder is an early version. It may receive updates, fixes, improvements, and new templates over time.

This project is currently focused on helping students create and edit static portfolio websites locally.

## Platform

StudentSiteBuilder is intended for Windows desktop use.

## AI Disclosure

Generative AI tools were used during planning, coding guidance, writing, and template drafting.

The app itself is a traditional desktop tool. It does not generate websites using AI at runtime.
