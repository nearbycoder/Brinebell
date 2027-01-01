const calm = matchMedia("(prefers-reduced-motion: reduce)").matches;

const seen = new IntersectionObserver((entries) => {
  for (const entry of entries) {
    if (!entry.isIntersecting) continue;
    entry.target.classList.add("seen");
    seen.unobserve(entry.target);
    for (const number of entry.target.querySelectorAll("[data-count]")) count(number);
  }
}, { threshold: 0.15 });
for (const item of document.querySelectorAll(".reveal")) seen.observe(item);

function count(node) {
  const goal = Number(node.dataset.count);
  if (calm) return;
  const start = performance.now();
  const step = (now) => {
    const t = Math.min(1, (now - start) / 1400);
    node.textContent = Math.round(goal * (1 - (1 - t) ** 3));
    if (t < 1) requestAnimationFrame(step);
  };
  requestAnimationFrame(step);
}

const canvas = document.querySelector(".bubbles");
if (canvas && !calm) {
  const pen = canvas.getContext("2d");
  const hero = canvas.parentElement;
  let width = 0, height = 0, pointerX = 0, pointerY = 0;
  const bubbles = Array.from({ length: 70 }, () => ({
    x: Math.random(), y: Math.random(), r: 2 + Math.random() ** 2 * 16,
    speed: 0.02 + Math.random() * 0.06, sway: Math.random() * 6.28
  }));
  const resize = () => {
    const ratio = Math.min(devicePixelRatio, 2);
    width = hero.clientWidth; height = hero.clientHeight;
    canvas.width = width * ratio; canvas.height = height * ratio;
    pen.setTransform(ratio, 0, 0, ratio, 0, 0);
  };
  addEventListener("resize", resize);
  resize();
  hero.addEventListener("pointermove", (event) => {
    pointerX = event.clientX / width - 0.5;
    pointerY = event.clientY / height - 0.5;
  });
  let last = performance.now();
  const draw = (now) => {
    const dt = Math.min(0.05, (now - last) / 1000);
    last = now;
    if (scrollY < height) {
      pen.clearRect(0, 0, width, height);
      for (const b of bubbles) {
        b.y -= b.speed * dt * (1 + b.r / 10);
        if (b.y < -0.05) { b.y = 1.05; b.x = Math.random(); }
        const x = (b.x + Math.sin(now / 1300 + b.sway) * 0.012 + pointerX * b.r * 0.002) * width;
        const y = b.y * height;
        pen.beginPath();
        pen.arc(x, y, b.r, 0, 6.283);
        pen.fillStyle = "rgba(190,250,255,.10)";
        pen.fill();
        pen.lineWidth = 1.2;
        pen.strokeStyle = "rgba(220,255,255,.55)";
        pen.stroke();
        pen.beginPath();
        pen.arc(x - b.r * 0.35, y - b.r * 0.35, b.r * 0.22, 0, 6.283);
        pen.fillStyle = "rgba(255,255,255,.75)";
        pen.fill();
      }
    }
    requestAnimationFrame(draw);
  };
  requestAnimationFrame(draw);
}
