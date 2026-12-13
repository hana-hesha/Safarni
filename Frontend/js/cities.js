// Explore Cities page: real API data, search by Arabic or English name.
(function () {
  let cities = [];
  const grid = () => document.getElementById("cities-grid");
  const status = () => document.getElementById("cities-status");

  function render() {
    const q = (document.getElementById("city-search").value || "").trim().toLowerCase();
    const list = cities.filter(c => !q || (c.nameAr + " " + c.nameEn).toLowerCase().includes(q));
    status().className = "text-muted";
    status().textContent = list.length ? "" : I18n.t("state.empty");
    grid().innerHTML = list.map(c => `<div class="col-12 col-md-6 col-lg-4"><div class="card city-card h-100">
      <img class="card-img-top" src="${Utils.img(c.imageUrl)}" alt="${Utils.esc(I18n.pick(c, "name"))}" loading="lazy">
      <div class="card-body d-flex flex-column">
        <h2 class="h5">${Utils.esc(I18n.pick(c, "name"))} <small class="text-muted">${Utils.esc(c.nameAr === I18n.pick(c, "name") ? c.nameEn : c.nameAr)}</small></h2>
        <p class="text-muted">${Utils.esc(I18n.pick(c, "description"))}</p>
        <p class="small">${Utils.esc(c.country)} · ${Utils.num(c.placesCount, 0)} ${I18n.t("cities.attractions")}</p>
        <a class="btn btn-safarni mt-auto align-self-start" href="city-details.html?id=${c.id}" data-i18n="cities.explore"></a>
      </div></div></div>`).join("");
    I18n.apply();
  }

  async function load() {
    status().textContent = I18n.t("state.loading");
    try { cities = await Api.getCities(); render(); }
    catch (e) { status().className = "alert alert-danger"; status().textContent = Utils.errorMessage(e); }
  }

  document.addEventListener("DOMContentLoaded", () => {
    if (document.body.dataset.page !== "cities") return;
    const q = Utils.qs("q");
    if (q) document.getElementById("city-search").value = q;
    document.getElementById("city-search").addEventListener("input", render);
    load();
  });
  document.addEventListener("languagechange", () => { if (document.body.dataset.page === "cities") render(); });
})();
