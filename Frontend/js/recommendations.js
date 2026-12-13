// Home page: featured cities and popular attractions from the real API.
document.addEventListener("DOMContentLoaded", async () => {
  if (document.body.dataset.page !== "home") return;
  const citiesBox = document.getElementById("home-cities"), placesBox = document.getElementById("home-places"), status = document.getElementById("home-status");
  let cities = [], places = [];
  function render() {
    citiesBox.innerHTML = cities.map(c => `<div class="col-12 col-md-6 col-lg-4"><a class="card city-card h-100 text-decoration-none text-reset" href="pages/city-details.html?id=${c.id}">
      <img class="card-img-top" src="${Utils.img(c.imageUrl)}" alt="${Utils.esc(I18n.pick(c, "name"))}" loading="lazy">
      <div class="card-body"><h3 class="h5">${Utils.esc(I18n.pick(c, "name"))}</h3><p class="text-muted mb-0">${Utils.esc(I18n.pick(c, "description"))}</p></div></a></div>`).join("");
    placesBox.innerHTML = places.map(p => `<div class="col-12 col-md-4"><a class="card h-100 text-decoration-none text-reset place-card" href="pages/place-details.html?id=${p.id}">
      <img class="card-img-top" src="${Utils.img(p.imageUrl, p.category)}" data-cat="${Utils.esc(p.category)}" alt="${Utils.esc(I18n.pick(p, "name"))}" loading="lazy">
      <div class="card-body"><span class="badge text-bg-light mb-1">${Utils.esc(PlaceUi.catLabel(p.category))}</span><h3 class="h6 mb-0">${Utils.esc(I18n.pick(p, "name"))}</h3></div></a></div>`).join("");
  }
  async function load() {
    try {
      cities = await Api.getCities();
      places = cities.length ? await Api.getCityRecommendations(cities[0].id, 3, I18n.lang) : [];
      status.hidden = true;
      render();
    } catch (err) { status.hidden = false; status.className = "alert alert-warning"; status.textContent = Utils.errorMessage(err); }
  }
  await load();
  document.addEventListener("languagechange", load);
});
