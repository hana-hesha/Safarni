// Smart Route Planner: numbered markers, road line (OSRM geometry in the browser), optimize / compare / manual order.
document.addEventListener("DOMContentLoaded", () => {
  if (document.body.dataset.page === "route-planner" && Auth.require()) routePlanner();
});

async function routePlanner() {
  const $ = id => document.getElementById(id), msg = $("status"), tripId = Utils.qs("tripId");
  let trip, order = [], startId = null, comparison = null, map, markerLayer, routeLayer, approximate = false, drawToken = 0;

  const placeById = pid => trip.places.find(tp => tp.placeId === pid).place;
  const orderedPlaces = () => order.map(placeById);
  const sameOrder = (a, b) => a.length === b.length && a.every((v, i) => v === b[i]);

  async function drawMap() {
    const token = ++drawToken;
    if (markerLayer) map.removeLayer(markerLayer);
    if (routeLayer) map.removeLayer(routeLayer);
    const places = orderedPlaces();
    markerLayer = MapKit.addMarkers(map, places, true, "");
    const r = await MapKit.drawRoute(map, places);
    if (token !== drawToken) { if (r.layer) map.removeLayer(r.layer); return; }   // a newer draw started
    routeLayer = r.layer;
    approximate = r.approximate;
    $("map-note").hidden = !approximate;
  }

  function runRow(labelKey, r) {
    return `<tr><th scope="row" data-i18n="${labelKey}"></th><td>${Utils.km(r.distanceKm)}</td><td>${Utils.minutes(r.durationMinutes)}</td>
      <td>${Utils.num(r.iterations, 0)}</td><td>${Utils.num(r.improvements, 0)}</td><td>${Utils.num(r.elapsedMs, 3)} ${I18n.t("unit.ms")}</td></tr>`;
  }

  function render() {
    const route = trip.latestRoute;
    const places = orderedPlaces();
    $("trip-title").textContent = trip.name;
    $("order-list").innerHTML = order.map((pid, i) => `<li class="list-group-item d-flex align-items-center gap-2">
      <span class="badge text-bg-secondary">${Utils.num(i + 1, 0)}</span><span class="flex-grow-1">${Utils.esc(I18n.pick(placeById(pid), "name"))}</span>
      <button class="btn btn-sm btn-outline-secondary" data-up="${i}" ${i === 0 ? "disabled" : ""} aria-label="up"><i class="bi bi-arrow-up"></i></button>
      <button class="btn btn-sm btn-outline-secondary" data-down="${i}" ${i === order.length - 1 ? "disabled" : ""} aria-label="down"><i class="bi bi-arrow-down"></i></button></li>`).join("");
    $("start-select").innerHTML = places.map(p => `<option value="${p.id}" ${p.id === startId ? "selected" : ""}>${Utils.esc(I18n.pick(p, "name"))}</option>`).join("");

    const banner = $("provider-banner");
    if (route) {
      banner.hidden = false;
      banner.className = "alert " + (route.isEstimate ? "alert-warning" : "alert-info");
      banner.textContent = route.isEstimate ? I18n.t("route.estimateWarning") : I18n.t("route.providerInfo").replace("{provider}", route.provider);
    } else banner.hidden = true;

    const current = route && sameOrder(route.placeIds, order);
    $("totals").innerHTML = current
      ? `<div class="col"><div class="stat"><div class="small text-muted" data-i18n="route.totalDistance"></div><strong>${Utils.km(route.totalDistanceKm)}</strong></div></div>
         <div class="col"><div class="stat"><div class="small text-muted" data-i18n="route.totalTime"></div><strong>${Utils.minutes(route.estimatedDurationMinutes)}</strong></div></div>`
      : `<div class="col-12 text-muted small" data-i18n="route.noCurrentRoute"></div>`;
    $("segments").innerHTML = current ? route.segments.map(s => `<tr><td>${Utils.num(s.sequenceNumber, 0)}</td>
      <td>${Utils.esc(I18n.pick(placeById(s.fromPlaceId), "name"))} <i class="bi bi-arrow-right rtl-flip"></i> ${Utils.esc(I18n.pick(placeById(s.toPlaceId), "name"))}</td>
      <td>${Utils.km(s.distanceKm)}</td><td>${Utils.minutes(s.durationMinutes)}</td></tr>`).join("") : "";
    $("segments-wrap").hidden = !current;

    $("compare-wrap").hidden = !comparison;
    if (comparison) {
      $("compare-body").innerHTML = runRow("route.original", comparison.original) + runRow("route.nn", comparison.nearestNeighbor) + runRow("route.twoopt", comparison.twoOpt);
      $("compare-note").textContent = I18n.t("route.improvement")
        .replace("{nn}", Utils.num(comparison.improvementOverNnPercent, 1)).replace("{orig}", Utils.num(comparison.improvementOverOriginalPercent, 1));
      $("compare-est").hidden = !comparison.isEstimate;
    }
    $("save-order").disabled = sameOrder(order, trip.places.map(tp => tp.placeId));
    I18n.apply();
  }

  async function load(t) {
    trip = t || await Api.getTrip(tripId);
    order = trip.places.map(tp => tp.placeId);
    if (!startId || !order.includes(startId)) startId = order[0] || null;
  }

  function guardEnough() {
    if (order.length >= 2) return true;
    $("planner").hidden = true;
    msg.className = "alert alert-info"; msg.hidden = false;
    msg.innerHTML = `${Utils.esc(I18n.t("route.needTwo"))} <a href="trip-builder.html?id=${tripId}">${Utils.esc(I18n.t("route.backToBuilder"))}</a>`;
    return false;
  }

  async function optimize() {
    const btn = $("optimize-btn"); btn.disabled = true; $("loading").hidden = false;
    try {
      const res = await Api.optimize({ placeIds: order, startPlaceId: startId, tripId: Number(tripId) });
      comparison = res.comparison;
      await load();
      startId = res.placeIds[0];
      render(); await drawMap();
      Utils.toast("route.optimized");
    } catch (err) { Utils.showError(msg, err); }
    btn.disabled = false; $("loading").hidden = true;
  }

  async function compare() {
    $("loading").hidden = false;
    try { comparison = await Api.compare({ placeIds: order, startPlaceId: startId }); render(); }
    catch (err) { Utils.showError(msg, err); }
    $("loading").hidden = true;
  }

  try {
    await load();
    map = MapKit.create("map");
    if (!guardEnough()) return;
    render();
    await drawMap();
    document.addEventListener("languagechange", () => { render(); markerLayer && MapKit && drawMap(); });
    if (Utils.qs("auto") === "1") await optimize();
  } catch (err) { Utils.showError(msg, err); return; }

  $("order-list").addEventListener("click", async e => {
    const up = e.target.closest("[data-up]"), down = e.target.closest("[data-down]");
    if (!up && !down) return;
    const i = Number((up || down).dataset[up ? "up" : "down"]), j = up ? i - 1 : i + 1;
    [order[i], order[j]] = [order[j], order[i]];
    comparison = null;
    render(); await drawMap();
  });
  $("start-select").addEventListener("change", e => { startId = Number(e.target.value); });
  $("optimize-btn").addEventListener("click", optimize);
  $("compare-btn").addEventListener("click", compare);
  $("save-order").addEventListener("click", async () => {
    try {
      const t = await Api.updateTrip(tripId, { name: trip.name, startDate: trip.startDate, numberOfDays: trip.numberOfDays, placeOrder: order });
      await load(t); comparison = null; render(); Utils.toast("builder.saved");
    } catch (err) { Utils.showError(msg, err); }
  });
}
