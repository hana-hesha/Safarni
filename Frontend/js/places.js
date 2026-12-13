// Place cards + controllers for: city-details, explore, place-details.
window.PlaceUi = {
  cache: {},
  catLabel(c) { const k = "category." + c, v = I18n.t(k); return v === k ? c : v; },
  unknown() { return `<span class="text-muted" title="${Utils.esc(I18n.t("place.unverified"))}">—</span>`; },
  stars(p) { return p.rating == null ? this.unknown() : `<i class="bi bi-star-fill text-warning"></i> ${Utils.num(p.rating, 1)}`; },
  fee(p) { return p.entryFee == null ? this.unknown() : Utils.money(p.entryFee); },
  hours(p) { return p.openingHours ? Utils.esc(p.openingHours) : this.unknown(); },
  card(p, view = "grid") {
    this.cache[p.id] = p;
    const name = Utils.esc(I18n.pick(p, "name"));
    const desc = Utils.esc(I18n.pick(p, "description"));
    const list = view === "list";
    return `<div class="${list ? "col-12" : "col-12 col-md-6 col-lg-4"}">
      <article class="card place-card h-100 ${list ? "flex-md-row" : ""}">
        <img src="${Utils.img(p.imageUrl, p.category)}" data-cat="${Utils.esc(p.category)}" alt="${name}" loading="lazy" class="${list ? "place-img-list" : "card-img-top"}">
        <div class="card-body d-flex flex-column">
          <span class="badge text-bg-light align-self-start mb-2">${Utils.esc(this.catLabel(p.category))}</span>
          <h2 class="h5"><a class="stretched-link-off" href="place-details.html?id=${p.id}">${name}</a></h2>
          <p class="text-muted small">${desc}</p>
          <ul class="list-unstyled small mb-3">
            <li><i class="bi bi-star"></i> <span data-i18n="place.rating"></span>: ${this.stars(p)}</li>
            <li><i class="bi bi-ticket-perforated"></i> <span data-i18n="place.fee"></span>: ${this.fee(p)}</li>
            <li><i class="bi bi-clock"></i> <span data-i18n="place.duration"></span>: ${Utils.minutes(p.averageVisitDuration)}</li>
          </ul>
          <div class="mt-auto d-flex gap-2">
            <a class="btn btn-outline-secondary btn-sm" href="place-details.html?id=${p.id}" data-i18n="common.details"></a>
            <button class="btn btn-safarni btn-sm" type="button" data-add="${p.id}" data-i18n="place.addToTrip"></button>
          </div>
        </div>
      </article></div>`;
  }
};

document.addEventListener("click", e => {
  const b = e.target.closest("[data-add]");
  if (!b) return;
  const p = PlaceUi.cache[b.dataset.add];
  if (p) { Draft.add(p); Utils.toast("draft.added"); }
});

document.addEventListener("DOMContentLoaded", () => {
  const page = document.body.dataset.page;
  if (page === "city-details") cityDetails();
  if (page === "explore") explore();
  if (page === "place-details") placeDetails();
});

async function cityDetails() {
  const id = Utils.qs("id"), status = document.getElementById("status");
  let city, places, featured, map, group;
  function render() {
    document.title = I18n.pick(city, "name") + " | Safarni";
    document.getElementById("city-name").textContent = I18n.pick(city, "name");
    document.getElementById("city-desc").textContent = I18n.pick(city, "description");
    document.getElementById("city-country").textContent = city.country;
    document.getElementById("city-count").textContent = Utils.num(city.placesCount, 0);
    document.getElementById("city-img").src = Utils.img(city.imageUrl);
    document.getElementById("explore-link").href = "explore.html?cityId=" + city.id;
    const counts = {};
    places.forEach(p => counts[p.category] = (counts[p.category] || 0) + 1);
    document.getElementById("categories").innerHTML = Object.entries(counts).map(([c, n]) =>
      `<a class="badge text-bg-light fs-6 text-decoration-none" href="explore.html?cityId=${city.id}&category=${encodeURIComponent(c)}">${Utils.esc(PlaceUi.catLabel(c))} (${Utils.num(n, 0)})</a>`).join(" ");
    document.getElementById("featured").innerHTML = featured.map(p => PlaceUi.card(p)).join("");
    if (group) map.removeLayer(group);
    group = MapKit.addMarkers(map, places, false, "");
    I18n.apply();
  }
  try {
    [city, places, featured] = await Promise.all([Api.getCity(id), Api.getCityPlaces(id), Api.getCityRecommendations(id, 3, I18n.lang)]);
    map = MapKit.create("map", [city.latitude, city.longitude], 11);
    render();
    document.addEventListener("languagechange", async () => { featured = await Api.getCityRecommendations(id, 3, I18n.lang); render(); });
  } catch (err) { Utils.showError(status, err); }
}

async function explore() {
  const status = document.getElementById("status"), grid = document.getElementById("grid");
  const f = { q: "", category: Utils.qs("category") || "", maxFee: "", minRating: "", sortBy: "name", desc: false };
  let view = "grid", cityId = Utils.qs("cityId"), cities = [], places = [];
  const $ = id => document.getElementById(id);

  function draw() {
    status.hidden = places.length > 0;
    status.className = "text-muted";
    status.textContent = places.length ? "" : I18n.t("state.empty");
    grid.innerHTML = places.map(p => PlaceUi.card(p, view)).join("");
    $("count").textContent = Utils.num(places.length, 0);
    I18n.apply();
  }
  async function load() {
    status.hidden = false; status.textContent = I18n.t("state.loading");
    try {
      places = await Api.getPlaces({ cityId, category: f.category, q: f.q, maxFee: f.maxFee, minRating: f.minRating, sortBy: f.sortBy, desc: f.desc, lang: I18n.lang });
      draw();
    } catch (err) { Utils.showError(status, err); }
  }
  async function fillCategories() {
    const all = await Api.getPlaces({ cityId });
    const cats = [...new Set(all.map(p => p.category))];
    $("f-category").innerHTML = `<option value="" data-i18n="filter.allCategories"></option>` +
      cats.map(c => `<option value="${Utils.esc(c)}" ${c === f.category ? "selected" : ""}>${Utils.esc(PlaceUi.catLabel(c))}</option>`).join("");
    I18n.apply();
  }
  try {
    cities = await Api.getCities();
    if (!cityId && cities.length) cityId = String(cities[0].id);
    const fillCities = () => { $("f-city").innerHTML = cities.map(c => `<option value="${c.id}" ${String(c.id) === cityId ? "selected" : ""}>${Utils.esc(I18n.pick(c, "name"))}</option>`).join(""); };
    fillCities();
    await fillCategories();
    await load();
    document.addEventListener("languagechange", () => { fillCities(); fillCategories(); load(); });
  } catch (err) { Utils.showError(status, err); return; }

  $("f-city").addEventListener("change", async e => { cityId = e.target.value; f.category = ""; await fillCategories(); load(); });
  $("f-q").addEventListener("input", Utils.debounce(e => { f.q = e.target.value.trim(); load(); }));
  $("f-category").addEventListener("change", e => { f.category = e.target.value; load(); });
  $("f-fee").addEventListener("input", Utils.debounce(e => { f.maxFee = e.target.value; load(); }));
  $("f-rating").addEventListener("change", e => { f.minRating = e.target.value; load(); });
  $("f-sort").addEventListener("change", e => { f.sortBy = e.target.value; load(); });
  $("f-desc").addEventListener("change", e => { f.desc = e.target.checked; load(); });
  $("view-grid").addEventListener("click", () => { view = "grid"; draw(); });
  $("view-list").addEventListener("click", () => { view = "list"; draw(); });
}

async function placeDetails() {
  const id = Utils.qs("id"), status = document.getElementById("status");
  let p, nearby = [], map;
  function render() {
    PlaceUi.cache[p.id] = p;
    const name = I18n.pick(p, "name");
    document.title = name + " | Safarni";
    document.getElementById("p-name").textContent = name;
    document.getElementById("p-desc").textContent = I18n.pick(p, "description");
    document.getElementById("p-cat").textContent = PlaceUi.catLabel(p.category);
    const pImg = document.getElementById("p-img");
    pImg.dataset.cat = p.category;
    delete pImg.dataset.fallbackDone;
    pImg.src = Utils.img(p.imageUrl, p.category);
    pImg.alt = name;
    pImg.onload = () => { const n = document.getElementById("p-photo-note"); if (n) n.hidden = !pImg.dataset.fallbackDone; };
    buildGallery(p, pImg);
    const addr = I18n.pick(p, "address");
    document.getElementById("p-address").innerHTML = addr ? Utils.esc(addr) : PlaceUi.unknown();
    document.getElementById("p-rating").innerHTML = PlaceUi.stars(p);
    document.getElementById("p-fee").innerHTML = PlaceUi.fee(p);
    document.getElementById("p-hours").innerHTML = PlaceUi.hours(p);
    document.getElementById("p-duration").textContent = Utils.minutes(p.averageVisitDuration);
    document.getElementById("p-coords").textContent = `${p.latitude.toFixed(4)}, ${p.longitude.toFixed(4)}`;
    document.getElementById("add-btn").dataset.add = p.id;
    document.getElementById("explore-back").href = "explore.html?cityId=" + p.cityId;
    document.getElementById("nearby").innerHTML = nearby.length
      ? nearby.map(n => `<div class="col-12 col-md-6"><a class="card card-body text-decoration-none" href="place-details.html?id=${n.place.id}">
          <strong>${Utils.esc(I18n.pick(n.place, "name"))}</strong>
          <span class="small text-muted">${Utils.num(n.straightLineDistanceKm, 1)} ${I18n.t("unit.km")} · ${I18n.t("place.straightLine")}</span></a></div>`).join("")
      : `<p class="text-muted" data-i18n="state.empty"></p>`;
    I18n.apply();
  }
  try {
    p = await Api.getPlace(id);
    nearby = await Api.getNearby({ lat: p.latitude, lng: p.longitude, radiusKm: 15, limit: 4, excludeId: p.id });
    map = MapKit.create("map", [p.latitude, p.longitude], 14);
    MapKit.addMarkers(map, [p]);
    render();
    document.addEventListener("languagechange", render);
  } catch (err) { Utils.showError(status, err); }
}

// Optional extra photos: <name>-2.jpg, <name>-3.jpg, <name>-4.jpg next to the main photo. Only the ones that exist are shown.
function buildGallery(p, mainImg) {
  const box = document.getElementById("p-gallery");
  if (!box || !p.imageUrl || /^(https?:|data:|\/\/)/i.test(p.imageUrl)) return;
  box.innerHTML = "";
  const found = [p.imageUrl];
  let pending = 3;
  [2, 3, 4].forEach(n => {
    const rel = p.imageUrl.replace(/(\.[a-z0-9]+)$/i, `-${n}$1`);
    const probe = new Image();
    probe.onload = () => { found[n - 1] = rel; done(); };
    probe.onerror = done;
    probe.src = Utils.img(rel);
  });
  function done() {
    if (--pending) return;
    const list = found.filter(Boolean);
    if (list.length < 2) return;
    list.forEach((rel, i) => {
      const b = document.createElement("button");
      b.type = "button";
      b.setAttribute("aria-current", i === 0 ? "true" : "false");
      b.setAttribute("aria-label", I18n.pick(p, "name") + " " + (i + 1));
      const im = document.createElement("img");
      im.src = Utils.img(rel); im.alt = "";
      b.appendChild(im);
      b.addEventListener("click", () => {
        mainImg.src = Utils.img(rel);
        box.querySelectorAll("button").forEach(x => x.setAttribute("aria-current", "false"));
        b.setAttribute("aria-current", "true");
      });
      box.appendChild(b);
    });
  }
}
