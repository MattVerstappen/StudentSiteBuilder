// Shared helpers for all pages. These functions keep the template easy to edit.

async function loadJson(path) {
  const separator = path.includes("?") ? "&" : "?";
  const freshPath = `${path}${separator}v=${Date.now()}`;
  const response = await fetch(freshPath, { cache: "no-store" });
  if (!response.ok) {
    throw new Error(`Could not load ${path}`);
  }
  return response.json();
}

function setText(selector, text) {
  document.querySelectorAll(selector).forEach((element) => {
    element.textContent = text;
  });
}

function isHexColor(value) {
  return typeof value === "string" && /^#[0-9a-fA-F]{6}$/.test(value.trim());
}

function safeFont(value, fallback) {
  const allowedFonts = ["Inter", "Arial", "Segoe UI", "Georgia", "Verdana", "Trebuchet MS", "Courier New"];
  return allowedFonts.includes(value) ? value : fallback;
}

function applyTheme(settings) {
  const root = document.documentElement;
  const theme = settings || {};
  const colorMap = {
    primaryColor: "--ssb-primary",
    secondaryColor: "--ssb-secondary",
    accentColor: "--ssb-accent",
    backgroundColor: "--ssb-bg",
    surfaceColor: "--ssb-surface",
    textColor: "--ssb-text",
    mutedTextColor: "--ssb-muted"
  };

  Object.keys(colorMap).forEach((key) => {
    if (isHexColor(theme[key])) {
      root.style.setProperty(colorMap[key], theme[key].trim());
    }
  });

  if (isHexColor(theme.secondaryColor)) {
    root.style.setProperty("--ssb-secondary", theme.secondaryColor.trim());
  }

  root.style.setProperty("--ssb-heading-font", `"${safeFont(theme.headingFont, "Arial")}", Arial, sans-serif`);
  root.style.setProperty("--ssb-body-font", `"${safeFont(theme.bodyFont, "Arial")}", Arial, sans-serif`);

  if (typeof theme.borderRadius === "string" && theme.borderRadius.trim()) {
    root.style.setProperty("--ssb-radius", theme.borderRadius.trim());
  }

  const cardStyles = ["soft", "sharp", "glass", "minimal"];
  const cardStyle = cardStyles.includes(theme.cardStyle) ? theme.cardStyle : "soft";
  document.body.classList.remove("card-style-soft", "card-style-sharp", "card-style-glass", "card-style-minimal");
  document.body.classList.add(`card-style-${cardStyle}`);
  document.body.dataset.theme = theme.theme || "default";
}

function createLink(link) {
  if (!link || !link.url) {
    return null;
  }

  const anchor = document.createElement("a");
  anchor.href = link.url;
  anchor.textContent = link.label;
  anchor.target = "_blank";
  anchor.rel = "noopener";
  return anchor;
}

function renderProfile(profile) {
  document.title = document.title.replace("Student Portfolio", profile.name);

  Object.keys(profile).forEach((key) => {
    setText(`[data-profile="${key}"]`, profile[key]);
  });

  const emailLink = document.querySelector("[data-profile-email]");
  if (emailLink) {
    emailLink.href = `mailto:${profile.email}`;
    emailLink.textContent = profile.email;
  }

  const cvLink = document.querySelector("[data-profile-cv]");
  if (cvLink) {
    cvLink.href = profile.cv;
  }

  const initials = profile.name
    .split(" ")
    .map((part) => part[0])
    .join("")
    .slice(0, 2)
    .toUpperCase();
  setText("[data-profile-initials]", initials);

  const skillsList = document.getElementById("skillsList");
  if (skillsList) {
    skillsList.innerHTML = "";
    profile.skills.forEach((skill) => {
      const item = document.createElement("li");
      item.textContent = skill;
      skillsList.appendChild(item);
    });
  }

  const socialLinks = document.getElementById("socialLinks");
  if (socialLinks) {
    socialLinks.innerHTML = "";
    (profile.socialLinks || []).forEach((link) => {
      const anchor = createLink(link);
      if (anchor) {
        socialLinks.appendChild(anchor);
      }
    });
  }

  const contactLinks = document.getElementById("contactLinks");
  if (contactLinks) {
    contactLinks.innerHTML = "";
    const emailAnchor = createLink({ label: profile.email, url: profile.email ? `mailto:${profile.email}` : "" });
    if (emailAnchor) {
      contactLinks.appendChild(emailAnchor);
    }

    (profile.socialLinks || []).forEach((link) => {
      const anchor = createLink(link);
      if (anchor) {
        contactLinks.appendChild(anchor);
      }
    });
  }
}

async function initSite() {
  document.getElementById("currentYear").textContent = new Date().getFullYear();

  try {
    const settings = await loadJson("assets/data/settings.json");
    applyTheme(settings);
  } catch (error) {
    console.error(error);
    applyTheme({});
  }

  try {
    const profile = await loadJson("assets/data/profile.json");
    renderProfile(profile);
  } catch (error) {
    console.error(error);
  }
}

initSite();

