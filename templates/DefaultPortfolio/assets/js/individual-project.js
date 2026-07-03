// Reads the project id from the URL and displays the matching project.

function getProjectIdFromUrl() {
  const params = new URLSearchParams(window.location.search);
  return params.get("id");
}

function renderProjectDetail(project) {
  const detail = document.getElementById("projectDetail");
  const skills = project.skills || project.technologies || [];
  const projectLinks = project.links || [];
  const galleryImages = (project.images || []).filter((image) => image);
  const summary = project.summary || project.shortDescription || "";
  const accentColor = project.accentColor || "#3157d5";
  const tags = skills.map((skill) => `<span>${skill}</span>`).join("");
  const links = projectLinks
    .filter((link) => link && link.url)
    .map((link) => `<a class="button secondary" href="${link.url}" target="_blank" rel="noopener">${link.label || "Project link"}</a>`)
    .join("");
  const gallery = galleryImages.length > 0
    ? `
      <section class="project-gallery" aria-label="Project gallery">
        <h2>Gallery</h2>
        <div class="gallery-grid">
          ${galleryImages.map((image, index) => `
            <figure class="gallery-item">
              <img src="${image}" alt="${project.title} gallery image ${index + 1}">
            </figure>
          `).join("")}
        </div>
      </section>
    `
    : "";
  const imageStyle = project.image
    ? `background-image: url('${project.image}')`
    : `background: linear-gradient(135deg, ${accentColor}, #111827)`;

  document.title = `${project.title} | Student Portfolio`;

  detail.innerHTML = `
    <a class="text-link" href="projects.html">Back to projects</a>
    <div class="project-detail-hero" style="${imageStyle}"></div>
    <p class="eyebrow">${project.category}</p>
    <h1>${project.title}</h1>
    <p class="lead">${summary}</p>
    <p>${project.description || ""}</p>
    <h2>Skills Used</h2>
    <div class="tag-row">${tags}</div>
    ${gallery}
    <div class="button-row">${links}</div>
  `;
}

async function initProjectPage() {
  const detail = document.getElementById("projectDetail");
  const projectId = getProjectIdFromUrl();

  if (!projectId) {
    detail.innerHTML = "<h1>Project not found</h1><p>No project id was provided in the URL.</p>";
    return;
  }

  try {
    const projects = await loadJson("assets/data/projects.json");
    const project = projects.find((item) => item.id === projectId);

    if (!project) {
      detail.innerHTML = "<h1>Project not found</h1><p>Please choose a project from the projects page.</p>";
      return;
    }

    renderProjectDetail(project);
  } catch (error) {
    console.error(error);
    detail.innerHTML = "<h1>Unable to load project</h1><p>Please check the project data file.</p>";
  }
}

initProjectPage();
