window.Utils = {
  locale() { return I18n.lang === "ar" ? "ar-EG" : "en-US"; },
  num(n, d = 1) { return n == null ? "—" : new Intl.NumberFormat(this.locale(), { maximumFractionDigits: d }).format(n); },
  money(n) { return n == null ? "—" : new Intl.NumberFormat(this.locale(), { style: "currency", currency: "EGP", maximumFractionDigits: 0 }).format(n); },
  date(d) { return new Date(d).toLocaleDateString(this.locale(), { year: "numeric", month: "long", day: "numeric" }); },
  minutes(m) {
    if (m == null) return "—";
    const total = Math.round(m), h = Math.floor(total / 60), mm = total % 60;
    const f = x => new Intl.NumberFormat(this.locale()).format(x);
    return h > 0 ? `${f(h)} ${I18n.t("unit.h")} ${f(mm)} ${I18n.t("unit.min")}` : `${f(mm)} ${I18n.t("unit.min")}`;
  },
  km(n) { return n == null ? "—" : `${this.num(n, 1)} ${I18n.t("unit.km")}`; },
  esc(s) { return String(s ?? "").replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c])); },
  qs(name) { return new URLSearchParams(location.search).get(name); },
  // Folder that contains index.html (works from / and from /pages/). Image paths in the database are relative to it.
  assetBase: (typeof document !== "undefined" && document.currentScript && document.currentScript.src) ? new URL("../", document.currentScript.src).href : "",

  // Branded placeholder (palette colours + a simple icon for the category). Used when a photo is missing or not added yet.
  placeholder(category) {
    const N = "#00004d", O = "#eb5436", T = "#e9e9f0";
    const icons = {
      Historical: `<path d="M70 190 L150 90 L230 190Z" fill="${N}"/><path d="M190 190 L250 120 L330 190Z" fill="${N}" opacity=".7"/>`,
      Museum: `<path d="M100 100 L200 55 L300 100Z" fill="${N}"/><rect x="112" y="108" width="20" height="62" fill="${N}"/><rect x="156" y="108" width="20" height="62" fill="${N}"/><rect x="224" y="108" width="20" height="62" fill="${N}"/><rect x="268" y="108" width="20" height="62" fill="${N}"/><rect x="95" y="175" width="210" height="16" fill="${N}"/>`,
      Religious: `<path d="M120 190 V135 A55 55 0 0 1 230 135 V190Z" fill="${N}"/><rect x="262" y="70" width="16" height="120" fill="${N}"/><path d="M258 70 L270 45 L282 70Z" fill="${N}"/>`,
      Market: `<rect x="90" y="85" width="220" height="24" fill="${N}"/><rect x="90" y="109" width="44" height="18" fill="${O}"/><rect x="178" y="109" width="44" height="18" fill="${O}"/><rect x="266" y="109" width="44" height="18" fill="${O}"/><rect x="100" y="130" width="200" height="60" fill="${N}" opacity=".75"/>`,
      Landmark: `<path d="M185 190 L193 95 H207 L215 190Z" fill="${N}"/><ellipse cx="200" cy="82" rx="38" ry="16" fill="${N}"/><rect x="196" y="40" width="8" height="30" fill="${N}"/>`,
      Culture: `<path d="M200 80 C170 62 130 64 100 76 V182 C130 170 170 170 200 188Z" fill="${N}"/><path d="M200 80 C230 62 270 64 300 76 V182 C270 170 230 170 200 188Z" fill="${N}" opacity=".7"/>`,
      Nature: `<path d="M0 200 L110 110 L190 180 L270 95 L400 195 V240 H0Z" fill="${N}" opacity=".85"/><circle cx="320" cy="60" r="24" fill="${O}"/>`,
      Park: `<rect x="190" y="130" width="20" height="62" fill="${N}"/><circle cx="200" cy="100" r="46" fill="${N}"/><circle cx="130" cy="140" r="28" fill="${N}" opacity=".7"/><circle cx="272" cy="142" r="26" fill="${N}" opacity=".7"/>`,
      Beach: `<circle cx="300" cy="75" r="28" fill="${O}"/><path d="M0 150 q50-24 100 0 t100 0 t100 0 t100 0 V240 H0Z" fill="${N}" opacity=".85"/><path d="M0 185 q50-24 100 0 t100 0 t100 0 t100 0 V240 H0Z" fill="${N}"/>`,
      City: `<rect x="80" y="110" width="50" height="80" fill="${N}"/><rect x="140" y="70" width="60" height="120" fill="${N}"/><rect x="210" y="100" width="46" height="90" fill="${N}" opacity=".75"/><rect x="264" y="130" width="56" height="60" fill="${N}"/>`
    };
    const icon = icons[category] || icons.City;
    const svg = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 400 240"><rect width="400" height="240" fill="${T}"/><circle cx="68" cy="52" r="22" fill="${O}" opacity=".9"/>${icon}<rect y="228" width="400" height="12" fill="${O}"/></svg>`;
    return "data:image/svg+xml;utf8," + encodeURIComponent(svg);
  },
  // url: path from the database (relative to the Frontend folder, or a full URL). Returns an <img src>.
  img(url, category) {
    if (!url) return this.placeholder(category);
    if (/^(https?:|data:|\/\/)/i.test(url)) return url;
    return this.assetBase + url.replace(/^\/+/, "");
  },

  toast(key, type = "success") {
    let box = document.getElementById("toast-box");
    if (!box) {
      box = document.createElement("div");
      box.id = "toast-box";
      box.className = "toast-container position-fixed bottom-0 end-0 p-3";
      document.body.appendChild(box);
    }
    const el = document.createElement("div");
    el.className = `toast show align-items-center text-bg-${type} border-0`;
    el.setAttribute("role", "alert");
    el.innerHTML = `<div class="d-flex"><div class="toast-body"></div><button type="button" class="btn-close btn-close-white me-2 m-auto" aria-label="${this.esc(I18n.t("common.close"))}"></button></div>`;
    el.querySelector(".toast-body").textContent = I18n.t(key);
    el.querySelector("button").addEventListener("click", () => el.remove());
    box.appendChild(el);
    setTimeout(() => el.remove(), 4500);
  },

  // Translate an API error (stable code) into the current language.
  errorMessage(err) {
    if (!err) return I18n.t("err.generic");
    if (err.code === "VALIDATION_ERROR" && err.errors) {
      const first = Object.values(err.errors).flat()[0];
      if (first) { const k = "err." + first; const v = I18n.t(k); if (v !== k) return v; }
      return I18n.t("err.VALIDATION_ERROR");
    }
    const k = "err." + err.code, v = I18n.t(k);
    return v !== k ? v : I18n.t("err.generic");
  },
  showError(el, err) {
    el.className = "alert alert-danger";
    el.setAttribute("role", "alert");
    el.textContent = this.errorMessage(err);
    el.hidden = false;
  },
  debounce(fn, ms = 300) { let t; return (...a) => { clearTimeout(t); t = setTimeout(() => fn(...a), ms); }; }
};

// If a photo file is missing (or fails to load), show the branded placeholder instead of a broken image. Runs once per image.
if (typeof document !== "undefined") {
  document.addEventListener("error", e => {
    const t = e.target;
    if (!t || t.tagName !== "IMG" || t.dataset.fallbackDone) return;
    t.dataset.fallbackDone = "1";
    t.src = Utils.placeholder(t.dataset.cat);
  }, true);
}
