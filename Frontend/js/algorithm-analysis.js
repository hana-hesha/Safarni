// Academic analysis page: real Stopwatch measurements from the backend, drawn with Chart.js.
document.addEventListener("DOMContentLoaded", () => {
  if (document.body.dataset.page !== "analysis") return;
  const $ = id => document.getElementById(id), msg = $("status");
  let data = null, charts = [];

  function destroyCharts() { charts.forEach(c => c.destroy()); charts = []; }

  function render() {
    if (!data) return;
    destroyCharts();
    const labels = data.points.map(p => Utils.num(p.placeCount, 0));
    const nf = Utils.locale();
    const common = { responsive: true, plugins: { legend: { position: "bottom" } } };
    charts.push(new Chart($("chart-dist"), { type: "bar", data: { labels, datasets: [
      { label: I18n.t("route.nn"), data: data.points.map(p => p.nearestNeighborKm), backgroundColor: "#e9e9f0", borderColor: "#00004d", borderWidth: 1 },
      { label: I18n.t("route.twoopt"), data: data.points.map(p => p.twoOptKm), backgroundColor: "#eb5436" }] },
      options: { ...common, scales: { x: { title: { display: true, text: I18n.t("analysis.placeCount") } }, y: { title: { display: true, text: I18n.t("unit.km") }, beginAtZero: true } } } }));
    charts.push(new Chart($("chart-time"), { type: "line", data: { labels, datasets: [
      { label: I18n.t("route.nn"), data: data.points.map(p => p.nearestNeighborMs), borderColor: "#00004d", tension: 0.2 },
      { label: I18n.t("route.twoopt"), data: data.points.map(p => p.twoOptMs), borderColor: "#eb5436", tension: 0.2 }] },
      options: { ...common, scales: { x: { title: { display: true, text: I18n.t("analysis.placeCount") } }, y: { title: { display: true, text: I18n.t("unit.ms") }, beginAtZero: true } } } }));

    $("table-body").innerHTML = data.points.map(p => `<tr><td>${Utils.num(p.placeCount, 0)}</td><td>${Utils.km(p.nearestNeighborKm)}</td><td>${Utils.km(p.twoOptKm)}</td>
      <td>${Utils.num(p.improvementPercent, 2)}%</td><td>${Utils.num(p.nearestNeighborMs, 4)}</td><td>${Utils.num(p.twoOptMs, 4)}</td>
      <td>${Utils.num(p.iterations, 0)}</td><td>${Utils.num(p.improvements, 0)}</td></tr>`).join("");
    const banner = $("provider-banner");
    banner.hidden = false;
    banner.className = "alert " + (data.isEstimate ? "alert-warning" : "alert-info");
    banner.textContent = (data.isEstimate ? I18n.t("route.estimateWarning") : I18n.t("route.providerInfo").replace("{provider}", data.provider))
      + " " + I18n.t("analysis.timingNote").replace("{n}", Utils.num(data.timingRepeats, 0));
    $("results").hidden = false;
    I18n.apply();
  }

  async function run() {
    msg.hidden = true; $("results").hidden = true; $("loading").hidden = false;
    try { data = await Api.getPerformance($("city-select").value); render(); }
    catch (err) { Utils.showError(msg, err); }
    $("loading").hidden = true;
  }

  (async () => {
    try {
      const cities = await Api.getCities();
      const fill = () => { const cur = $("city-select").value; $("city-select").innerHTML = cities.map(c => `<option value="${c.id}" ${String(c.id) === cur ? "selected" : ""}>${Utils.esc(I18n.pick(c, "name"))}</option>`).join(""); };
      fill();
      document.addEventListener("languagechange", () => { fill(); render(); });
      $("run-btn").addEventListener("click", run);
      await run();
    } catch (err) { Utils.showError(msg, err); }
  })();
});
