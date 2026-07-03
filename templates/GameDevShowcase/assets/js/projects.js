// Project list rendering for the home page and projects page.

function projectCardTemplate(project, settings) {
  const skills = project.skills || project.technologies || [];
  const summary = project.summary || project.shortDescription || "";
  const accentColor = project.accentColor || "#3157d5";
  const category = settings.showProjectCategories
    ? `<p class="project-category">${project.category}</p>`
    : "";
  const tags = settings.showProjectSkills
    ? `<div class="tag-row">${skills.map((skill) => `<span>${skill}</span>`).join("")}</div>`
    : "";
  const imageStyle = project.image
    ? `background-image: url('${project.image}')`
    : `background: linear-gradient(135deg, ${accentColor}, #111827)`;

  return `
    <article class="project-card">
      <a class="project-art" href="project.html?id=${project.id}" style="${imageStyle}" aria-label="View ${project.title}"></a>
      <div class="project-card-body">
        ${category}
        <h3>${project.title}</h3>
        <p>${summary}</p>
        ${tags}
        <a class="text-link" href="project.html?id=${project.id}">View project</a>
      </div>
    </article>
  `;
}

async function renderProjects() {
  try {
    const [projects, site, settings] = await Promise.all([
      loadJson("assets/data/projects.json"),
      loadJson("assets/data/site.json"),
      loadJson("assets/data/settings.json")
    ]);

    const featuredContainer = document.getElementById("featuredProjects");
    if (featuredContainer) {
      const showFeaturedProjects = settings.showFeaturedProjects !== false;
      const featured = showFeaturedProjects
        ? projects.filter((project) => project.featured).slice(0, site.featuredProjectCount || 3)
        : [];
      featuredContainer.innerHTML = featured.map((project) => projectCardTemplate(project, settings)).join("");
    }

    const projectsGrid = document.getElementById("projectsGrid");
    if (projectsGrid) {
      projectsGrid.innerHTML = projects.map((project) => projectCardTemplate(project, settings)).join("");
    }
  } catch (error) {
    console.error(error);
  }
}

renderProjects();
