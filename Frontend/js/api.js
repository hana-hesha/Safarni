// Thin fetch wrapper. Every call goes to the real backend; there is no mock data.
window.Api = {
  async request(path, { method = "GET", body } = {}) {
    const headers = { "Content-Type": "application/json" };
    const token = window.Auth && Auth.token;
    if (token) headers.Authorization = "Bearer " + token;
    let res;
    try {
      res = await fetch(SAFARNI_CONFIG.API_BASE_URL + path, { method, headers, body: body ? JSON.stringify(body) : undefined });
    } catch (e) {
      throw { code: "NETWORK", status: 0 };
    }
    if (res.status === 204) return null;
    let data = null;
    try { data = await res.json(); } catch (e) { /* no body */ }
    if (!res.ok) {
      if (res.status === 401 && token && window.Auth) Auth.clear();
      throw { code: (data && data.code) || "HTTP_" + res.status, status: res.status, errors: data && data.errors };
    }
    return data;
  },
  qs(params) {
    const u = new URLSearchParams();
    Object.entries(params || {}).forEach(([k, v]) => { if (v !== null && v !== undefined && v !== "") u.set(k, v); });
    const s = u.toString();
    return s ? "?" + s : "";
  },
  // catalog
  getCities: () => Api.request("/cities"),
  getCity: id => Api.request("/cities/" + id),
  getCityPlaces: id => Api.request(`/cities/${id}/places`),
  getPlaces: p => Api.request("/places" + Api.qs(p)),
  getPlace: id => Api.request("/places/" + id),
  getNearby: p => Api.request("/places/nearby" + Api.qs(p)),
  getCityRecommendations: (id, limit, lang) => Api.request(`/recommendations/city/${id}` + Api.qs({ limit, lang })),
  // auth
  login: b => Api.request("/auth/login", { method: "POST", body: b }),
  register: b => Api.request("/auth/register", { method: "POST", body: b }),
  profile: () => Api.request("/auth/profile"),
  // trips
  getTrips: () => Api.request("/trips"),
  getTrip: id => Api.request("/trips/" + id),
  createTrip: b => Api.request("/trips", { method: "POST", body: b }),
  updateTrip: (id, b) => Api.request("/trips/" + id, { method: "PUT", body: b }),
  deleteTrip: id => Api.request("/trips/" + id, { method: "DELETE" }),
  addTripPlace: (id, b) => Api.request(`/trips/${id}/places`, { method: "POST", body: b }),
  removeTripPlace: (id, placeId) => Api.request(`/trips/${id}/places/${placeId}`, { method: "DELETE" }),
  // routes + analytics
  optimize: b => Api.request("/routes/optimize", { method: "POST", body: b }),
  compare: b => Api.request("/routes/compare", { method: "POST", body: b }),
  getRoute: id => Api.request("/routes/" + id),
  getPerformance: cityId => Api.request("/analytics/algorithm-performance" + Api.qs({ cityId }))
};
