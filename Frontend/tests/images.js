// Test scaffolding only: image paths, branded placeholder fallback, category and key parity.
const { JSDOM, ResourceLoader, VirtualConsole } = require("jsdom");
const fs = require("fs"), path = require("path");
const ROOT = path.resolve(__dirname, "..");
let failed = 0;
const check = (c, m) => { console.log((c ? "ok   " : "FAIL ") + m); if (!c) failed++; };

class Loader extends ResourceLoader {
  fetch(url) { const u = new URL(url); if (u.hostname === "localhost") return Promise.resolve(fs.readFileSync(path.join(ROOT, u.pathname))); return Promise.resolve(Buffer.from("")); }
}
const page = (base) => `<!DOCTYPE html><html lang="ar" dir="rtl"><body>
<script src="${base}js/config.js"></script><script src="${base}js/i18n.js"></script><script src="${base}js/i18n-pages.js"></script><script src="${base}js/utils.js"></script></body></html>`;

(async () => {
  for (const [pageUrl, base] of [["http://localhost:5500/index.html", "http://localhost:5500/"], ["http://localhost:5500/pages/cities.html", "http://localhost:5500/"]]) {
    const dom = new JSDOM(page(base), { url: pageUrl, runScripts: "dangerously", resources: new Loader(), virtualConsole: new VirtualConsole() });
    await new Promise(r => dom.window.addEventListener("load", r));
    const U = dom.window.Utils;
    check(U.assetBase === "http://localhost:5500/", `assetBase from ${pageUrl.split("5500")[1]}`);
    check(U.img("assets/images/places/giza-pyramids.jpg", "Historical") === "http://localhost:5500/assets/images/places/giza-pyramids.jpg", "relative image path resolves to Frontend root");
    check(U.img("https://example.com/a.jpg") === "https://example.com/a.jpg", "full URL kept");
    check(U.img(null, "Museum").startsWith("data:image/svg+xml"), "missing image -> placeholder");
    // fallback on a broken image
    const img = dom.window.document.createElement("img"); img.dataset.cat = "Beach"; dom.window.document.body.appendChild(img);
    img.dispatchEvent(new dom.window.Event("error"));
    check(img.src.startsWith("data:image/svg+xml") && img.dataset.fallbackDone === "1", "failed image switches to branded placeholder once");
    // every category yields a valid, distinct svg that uses only brand colours
    const cats = ["Historical", "Museum", "Religious", "Market", "Landmark", "Culture", "Park", "Nature", "Beach", "City"];
    const svgs = cats.map(c => decodeURIComponent(U.placeholder(c).split(",").slice(1).join(",")));
    check(new Set(svgs).size === cats.length, "10 distinct placeholders");
    const colours = new Set(svgs.join("").match(/#[0-9a-fA-F]{6}/g).map(x => x.toLowerCase()));
    check([...colours].every(c => ["#00004d", "#eb5436", "#e9e9f0"].includes(c)), "placeholders use only brand colours: " + [...colours].join(" "));
    const parsed = new dom.window.DOMParser().parseFromString(svgs[0], "image/svg+xml");
    check(!parsed.querySelector("parsererror"), "placeholder svg is well-formed");
    dom.window.close();
  }
  // category translations exist in both languages for every category used by the seed data
  const seed = fs.readFileSync(path.join(ROOT, "../Backend/Safarni.Infrastructure/Data/SeedData.cs"), "utf8");
  const cats = [...new Set([...seed.matchAll(/, "(Historical|Museum|Religious|Market|Landmark|Culture|Park|Nature|Beach)", /g)].map(m => m[1]))];
  const pages = fs.readFileSync(path.join(ROOT, "js/i18n-pages.js"), "utf8");
  check(cats.length === 9, "seed uses 9 categories: " + cats.join(", "));
  cats.forEach(c => check((pages.match(new RegExp(`"category\\.${c}"`, "g")) || []).length === 2, `category.${c} translated in ar + en`));
  // every seeded image path is local and under assets/images
  const paths = [...seed.matchAll(/assets\/images\/(?:cities\/[a-z-]+\.jpg|places\/\{slug\}\.jpg)/g)];
  check(paths.length >= 6, "city image paths present in seed");
  console.log(failed ? `\n${failed} FAILED` : "\nALL IMAGE CHECKS PASSED"); process.exit(failed ? 1 : 0);
})();
