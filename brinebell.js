const viewer = document.querySelector("dialog");
const video = viewer.querySelector("video");
const photo = viewer.querySelector("img");
const title = document.getElementById("media-title");

if (viewer.showModal) {
  for (const link of document.querySelectorAll("[data-preview]")) {
    link.addEventListener("click", (event) => {
      if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
      event.preventDefault();

      const thumbnail = link.querySelector("img");
      video.hidden = Boolean(thumbnail);
      photo.hidden = !thumbnail;
      if (thumbnail) {
        title.textContent = link.textContent.trim();
        photo.alt = thumbnail.alt;
        photo.src = link.href;
      } else {
        title.textContent = "Brinebell trailer";
      }

      viewer.showModal();
      if (!thumbnail) {
        // Native controls remain available if the browser requires another tap.
        video.play().catch(() => {});
      }
    });
  }

  viewer.addEventListener("close", () => video.pause());
  viewer.addEventListener("click", (event) => {
    if (event.target === viewer) viewer.close();
  });
}

function downloadUrl(value) {
  if (typeof value !== "string" || !value.trim() || value.trim().startsWith("#")) return null;
  try {
    const url = new URL(value, document.baseURI);
    if (url.protocol === "https:" || url.protocol === "http:") return url.href;
  } catch {
    // Leave just this platform unavailable for a malformed release URL.
  }
  return null;
}

async function loadDownloads() {
  const response = await fetch("./downloads.json");
  if (!response.ok) return;
  const releases = await response.json();
  if (!Array.isArray(releases)) return;

  const platforms = Array.from(document.querySelectorAll("[data-platform]"));
  for (const release of releases) {
    const href = downloadUrl(release?.url);
    if (!href || typeof release.name !== "string") continue;

    const [name] = release.name.trim().toLowerCase().split(/\b/);
    const key = name === "mac" ? "macos" : name;
    const item = platforms.find((entry) => entry.dataset.platform === key);
    if (!item || item.querySelector("a")) continue;

    const link = document.createElement("a");
    link.href = href;
    item.querySelector("h3").textContent = release.name.trim();
    item.querySelector("span").textContent = typeof release.detail === "string" ? release.detail : "";
    link.append(...item.children, document.querySelector(".get .icon").cloneNode(true));
    item.append(link);
  }
}

loadDownloads().catch(() => {
  // Leave the static unavailable states if the manifest fails to load.
});
