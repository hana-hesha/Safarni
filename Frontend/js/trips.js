// Draft selection (client-side only, before a trip exists) + create-trip, trip-builder, saved-trips controllers.
window.Draft = {
  get() { try { return JSON.parse(localStorage.getItem("safarni.draft")) || { cityId: null, placeIds: [] }; } catch (e) { return { cityId: null, placeIds: [] }; } },
  save(d) { localStorage.setItem("safarni.draft", JSON.stringify(d)); },
  add(place) {
    const d = this.get();
    if (d.cityId !== place.cityId) { d.cityId = place.cityId; d.placeIds = []; }
    if (!d.placeIds.includes(place.id)) d.placeIds.push(place.id);
    this.save(d);
  },
  clear() { localStorage.removeItem("safarni.draft"); }
};

document.addEventListener("DOMContentLoaded", () => {
  const page = document.body.dataset.page;
  if (page === "create-trip" && Auth.require()) createTrip();
  if (page === "trip-builder" && Auth.require()) tripBuilder();
  if (page === "saved-trips" && Auth.require()) savedTrips();
});

async function createTrip() {
  const $ = id => document.getElementById(id), msg = $("form-msg");
  const draft = Draft.get();
  let cities = [], places = [], selected = new Set(draft.placeIds);
  $("trip-start").value = new Date().toISOString().slice(0, 10);

  function drawPlaces() {
    $("places-list").innerHTML = places.map(p => `<div class="form-check">
      <input class="form-check-input" type="checkbox" id="pl-${p.id}" value="${p.id}" ${selected.has(p.id) ? "checked" : ""}>
      <label class="form-check-label" for="pl-${p.id}">${Utils.esc(I18n.pick(p, "name"))} <span class="text-muted small">· ${Utils.esc(PlaceUi.catLabel(p.category))}</span></label></div>`).join("");
  }
  async function loadPlaces() {
    places = await Api.getCityPlaces($("trip-city").value);
    drawPlaces();
  }
  try {
    cities = await Api.getCities();
    const fill = () => {
      const cur = $("trip-city").value || (draft.cityId ? String(draft.cityId) : "");
      $("trip-city").innerHTML = cities.map(c => `<option value="${c.id}" ${String(c.id) === cur ? "selected" : ""}>${Utils.esc(I18n.pick(c, "name"))}</option>`).join("");
    };
    fill();
    await loadPlaces();
    document.addEventListener("languagechange", () => { fill(); drawPlaces(); });
  } catch (err) { Utils.showError(msg, err); return; }

  $("trip-city").addEventListener("change", () => { selected = new Set(); loadPlaces(); });
  $("places-list").addEventListener("change", e => { const id = Number(e.target.value); e.target.checked ? selected.add(id) : selected.delete(id); });

  $("trip-form").addEventListener("submit", async e => {
    e.preventDefault();
    msg.hidden = true;
    const name = $("trip-name").value.trim(), days = Number($("trip-days").value);
    if (!name) { msg.className = "alert alert-danger"; msg.textContent = I18n.t("err.REQUIRED"); msg.hidden = false; $("trip-name").focus(); return; }
    if (!(days >= 1 && days <= 30)) { msg.className = "alert alert-danger"; msg.textContent = I18n.t("err.INVALID_DAYS"); msg.hidden = false; return; }
    try {
      const trip = await Api.createTrip({
        name, cityId: Number($("trip-city").value), startDate: $("trip-start").value, numberOfDays: days,
        placeIds: places.filter(p => selected.has(p.id)).map(p => p.id)
      });
      Draft.clear();
      location.href = "trip-builder.html?id=" + trip.id;
    } catch (err) { Utils.showError(msg, err); }
  });
}

async function tripBuilder() {
  const $ = id => document.getElementById(id), msg = $("status"), id = Utils.qs("id");
  let trip, cityPlaces = [], order = [], dirty = false;

  const placeOf = pid => trip.places.find(tp => tp.placeId === pid).place;

  function render() {
    const rows = order.map((pid, i) => {
      const tp = trip.places.find(x => x.placeId === pid);
      return `<li class="list-group-item d-flex align-items-center gap-2">
        <span class="badge text-bg-secondary">${Utils.num(i + 1, 0)}</span>
        <a class="flex-grow-1" href="place-details.html?id=${pid}">${Utils.esc(I18n.pick(tp.place, "name"))}</a>
        <span class="small text-muted">${Utils.minutes(tp.plannedVisitDuration)}</span>
        <button class="btn btn-sm btn-outline-secondary" data-up="${i}" ${i === 0 ? "disabled" : ""} data-i18n-aria-label="builder.moveUp" aria-label="up"><i class="bi bi-arrow-up"></i></button>
        <button class="btn btn-sm btn-outline-secondary" data-down="${i}" ${i === order.length - 1 ? "disabled" : ""} data-i18n-aria-label="builder.moveDown" aria-label="down"><i class="bi bi-arrow-down"></i></button>
        <button class="btn btn-sm btn-outline-danger" data-remove="${pid}" data-i18n-aria-label="common.remove" aria-label="remove"><i class="bi bi-trash"></i></button></li>`;
    }).join("");
    $("trip-places").innerHTML = rows || `<li class="list-group-item text-muted" data-i18n="builder.empty"></li>`;
    $("t-name").value = trip.name;
    $("t-start").value = trip.startDate.slice(0, 10);
    $("t-days").value = trip.numberOfDays;
    $("s-count").textContent = Utils.num(order.length, 0);
    $("s-dist").textContent = trip.totalDistanceKm == null ? "—" : Utils.km(trip.totalDistanceKm);
    $("s-travel").textContent = trip.estimatedTravelMinutes == null ? "—" : Utils.minutes(trip.estimatedTravelMinutes);
    $("s-visit").textContent = Utils.minutes(trip.estimatedVisitMinutes);
    $("s-budget").textContent = trip.estimatedBudget == null ? "—" : Utils.money(trip.estimatedBudget);
    $("s-route-hint").hidden = trip.totalDistanceKm != null;
    const inTrip = new Set(order);
    $("add-select").innerHTML = cityPlaces.filter(p => !inTrip.has(p.id))
      .map(p => `<option value="${p.id}">${Utils.esc(I18n.pick(p, "name"))}</option>`).join("");
    $("add-btn").disabled = !$("add-select").options.length;
    $("optimize-btn").disabled = order.length < 2;
    I18n.apply();
  }
  async function reload(t) {
    trip = t || await Api.getTrip(id);
    order = trip.places.map(tp => tp.placeId);
    dirty = false;
    render();
  }
  async function saveAll() {
    const t = await Api.updateTrip(id, { name: $("t-name").value.trim(), startDate: $("t-start").value, numberOfDays: Number($("t-days").value), placeOrder: dirty ? order : null });
    await reload(t);
  }

  try {
    trip = await Api.getTrip(id);
    cityPlaces = await Api.getCityPlaces(trip.cityId);
    await reload(trip);
    document.addEventListener("languagechange", render);
  } catch (err) { Utils.showError(msg, err); return; }

  $("trip-places").addEventListener("click", async e => {
    const up = e.target.closest("[data-up]"), down = e.target.closest("[data-down]"), rm = e.target.closest("[data-remove]");
    if (up) { const i = Number(up.dataset.up); [order[i - 1], order[i]] = [order[i], order[i - 1]]; dirty = true; render(); }
    if (down) { const i = Number(down.dataset.down); [order[i + 1], order[i]] = [order[i], order[i + 1]]; dirty = true; render(); }
    if (rm) { try { await reload(await Api.removeTripPlace(id, Number(rm.dataset.remove))); } catch (err) { Utils.showError(msg, err); } }
  });
  $("add-btn").addEventListener("click", async () => {
    try { await reload(await Api.addTripPlace(id, { placeId: Number($("add-select").value) })); } catch (err) { Utils.showError(msg, err); }
  });
  $("trip-form").addEventListener("submit", async e => {
    e.preventDefault();
    try { await saveAll(); Utils.toast("builder.saved"); } catch (err) { Utils.showError(msg, err); }
  });
  $("optimize-btn").addEventListener("click", async () => {
    try { if (dirty) await saveAll(); location.href = "route-planner.html?tripId=" + id + "&auto=1"; } catch (err) { Utils.showError(msg, err); }
  });
}

async function savedTrips() {
  const $ = id => document.getElementById(id), msg = $("status");
  let trips = [], cities = {};
  function render() {
    msg.hidden = trips.length > 0;
    msg.className = "text-muted";
    msg.textContent = trips.length ? "" : I18n.t("trips.empty");
    $("trips-grid").innerHTML = trips.map(t => {
      const r = t.latestRoute;
      return `<div class="col-12 col-md-6 col-lg-4"><div class="card trip-card h-100"><div class="card-body d-flex flex-column">
        <h2 class="h5">${Utils.esc(t.name)}</h2>
        <p class="small text-muted mb-2">${Utils.esc(cities[t.cityId] ? I18n.pick(cities[t.cityId], "name") : "")} · ${Utils.date(t.startDate)} · ${Utils.num(t.numberOfDays, 0)} ${I18n.t("trips.days")}</p>
        <p class="small mb-2"><i class="bi bi-geo-alt"></i> ${Utils.num(t.places.length, 0)} ${I18n.t("trips.places")}</p>
        <p class="small mb-3">${r
          ? `<i class="bi bi-signpost-split"></i> ${I18n.t("trips.lastRoute")}: ${Utils.km(r.totalDistanceKm)} · ${Utils.minutes(r.estimatedDurationMinutes)}${r.isEstimate ? ` <span class="badge text-bg-warning">${Utils.esc(I18n.t("route.estimateBadge"))}</span>` : ""}`
          : `<span class="text-muted">${Utils.esc(I18n.t("trips.noRoute"))}</span>`}</p>
        <div class="mt-auto d-flex flex-wrap gap-2">
          <a class="btn btn-safarni btn-sm" href="trip-builder.html?id=${t.id}" data-i18n="trips.open"></a>
          <a class="btn btn-outline-secondary btn-sm" href="route-planner.html?tripId=${t.id}" data-i18n="trips.viewRoute"></a>
          <a class="btn btn-outline-secondary btn-sm ${t.places.length < 2 ? "disabled" : ""}" href="route-planner.html?tripId=${t.id}&auto=1" data-i18n="trips.recalculate"></a>
          <button class="btn btn-outline-danger btn-sm" data-del="${t.id}" data-i18n="common.delete"></button>
        </div></div></div></div>`;
    }).join("");
    I18n.apply();
  }
  try {
    const [ts, cs] = await Promise.all([Api.getTrips(), Api.getCities()]);
    trips = ts; cs.forEach(c => cities[c.id] = c);
    render();
    document.addEventListener("languagechange", render);
  } catch (err) { Utils.showError(msg, err); return; }

  $("trips-grid").addEventListener("click", async e => {
    const b = e.target.closest("[data-del]");
    if (!b || !confirm(I18n.t("trips.confirmDelete"))) return;
    try { await Api.deleteTrip(b.dataset.del); trips = trips.filter(t => String(t.id) !== b.dataset.del); render(); Utils.toast("trips.deleted"); }
    catch (err) { Utils.showError(msg, err); }
  });
}
