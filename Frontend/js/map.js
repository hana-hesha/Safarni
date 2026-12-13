// Leaflet helpers (OpenStreetMap tiles). Leaflet must be loaded before this file.
window.MapKit = {
  create(elId, center = [30.0444, 31.2357], zoom = 11) {
    const map = L.map(elId, { scrollWheelZoom: false });
    L.tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png", {
      maxZoom: 19, attribution: "&copy; OpenStreetMap contributors"
    }).addTo(map);
    map.setView(center, zoom);
    map.on("focus", () => map.scrollWheelZoom.enable());
    map.on("blur", () => map.scrollWheelZoom.disable());
    return map;
  },
  numberedIcon(n) {
    return L.divIcon({ className: "num-marker", html: `<span>${n}</span>`, iconSize: [30, 30], iconAnchor: [15, 15], popupAnchor: [0, -14] });
  },
  // places: [{id, latitude, longitude, nameAr, nameEn}]. numbered=true shows visit order.
  addMarkers(map, places, numbered = false, linkBase = "") {
    const group = L.featureGroup().addTo(map);
    places.forEach((p, i) => {
      const m = L.marker([p.latitude, p.longitude], numbered ? { icon: this.numberedIcon(i + 1) } : {});
      const name = Utils.esc(I18n.pick(p, "name"));
      m.bindPopup(linkBase ? `<a href="${linkBase}place-details.html?id=${p.id}">${name}</a>` : name);
      m.addTo(group);
    });
    if (places.length > 1) map.fitBounds(group.getBounds().pad(0.15));
    else if (places.length === 1) map.setView([places[0].latitude, places[0].longitude], 14);
    return group;
  },
  // Draws the road geometry from OSRM in the browser. Falls back to a dashed straight line (approximate).
  async drawRoute(map, places) {
    if (places.length < 2) return { approximate: false, layer: null };
    const coords = places.map(p => `${p.longitude},${p.latitude}`).join(";");
    try {
      const ctl = new AbortController();
      const timer = setTimeout(() => ctl.abort(), 8000);
      const res = await fetch(`${SAFARNI_CONFIG.OSRM_URL}/route/v1/driving/${coords}?overview=full&geometries=geojson`, { signal: ctl.signal });
      clearTimeout(timer);
      const data = await res.json();
      if (data.code !== "Ok") throw new Error("osrm");
      const layer = L.geoJSON(data.routes[0].geometry, { style: { color: "#eb5436", weight: 5, opacity: 0.9 } }).addTo(map);
      return { approximate: false, layer };
    } catch (e) {
      const layer = L.polyline(places.map(p => [p.latitude, p.longitude]), { color: "#00004d", weight: 3, dashArray: "8 8" }).addTo(map);
      return { approximate: true, layer };
    }
  }
};
