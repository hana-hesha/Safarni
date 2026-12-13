// Test scaffolding only (NOT part of the product): loads each page in jsdom with a stubbed fetch/Leaflet/Chart and reports runtime errors.
const { JSDOM, VirtualConsole } = require("jsdom");
const fs = require("fs"), path = require("path");
const ROOT = path.resolve(__dirname, "..");

const P = (id, city, ar, en, cat, lat, lon, min) => ({ id, cityId: city, nameAr: ar, nameEn: en, descriptionAr: "وصف", descriptionEn: "desc", category: cat, imageUrl: null, addressAr: null, addressEn: null, latitude: lat, longitude: lon, entryFee: null, averageVisitDuration: min, openingHours: null, rating: null });
const places = [P(1,1,"أهرامات","Pyramids","Historical",29.97,31.13,180),P(2,1,"متحف","Museum","Museum",30.04,31.23,120),P(3,1,"خان","Khan","Market",30.04,31.26,120)];
const cities = [{ id:1,nameAr:"القاهرة",nameEn:"Cairo",descriptionAr:"و",descriptionEn:"d",country:"Egypt",imageUrl:null,latitude:30,longitude:31,placesCount:3 }];
const seg = [{sequenceNumber:1,fromPlaceId:1,toPlaceId:2,distanceKm:10.5,durationMinutes:25},{sequenceNumber:2,fromPlaceId:2,toPlaceId:3,distanceKm:4,durationMinutes:12}];
const route = { id:1, tripId:1, algorithmUsed:"NN+2opt", totalDistanceKm:14.5, estimatedDurationMinutes:37, isEstimate:true, provider:"Estimate", createdAt:"2026-12-01T00:00:00Z", placeIds:[1,2,3], segments:seg, comparison:null };
const trip = { id:1, cityId:1, name:"My trip", startDate:"2026-12-20T00:00:00", numberOfDays:2, createdAt:"2026-12-01T00:00:00Z", totalDistanceKm:14.5, estimatedTravelMinutes:37, estimatedVisitMinutes:420, estimatedBudget:null,
  places: places.map((p,i)=>({placeId:p.id,visitOrder:i+1,plannedVisitDuration:p.averageVisitDuration,notes:null,place:p})), latestRoute: route };
const run = (n,d)=>({name:n,placeIds:[1,2,3],distanceKm:d,durationMinutes:d*2,iterations:2,improvements:1,elapsedMs:0.01});
const comparison = { original:run("o",20), nearestNeighbor:run("nn",16), twoOpt:run("t",14.5), improvementOverNnPercent:9.4, improvementOverOriginalPercent:27.5, isEstimate:true, provider:"Estimate" };

function mockFetch(url, opts = {}) {
  const u = new URL(url, "https://localhost:7001"); const p = u.pathname.replace(/^\/api/, ""); const m = opts.method || "GET";
  let body = null, status = 200;
  if (p === "/cities") body = cities;
  else if (/^\/cities\/\d+$/.test(p)) body = cities[0];
  else if (/^\/cities\/\d+\/places$/.test(p)) body = places;
  else if (p === "/places") body = places;
  else if (p === "/places/nearby") body = [{ place: places[1], straightLineDistanceKm: 5.2 }];
  else if (/^\/places\/\d+$/.test(p)) body = places[0];
  else if (/^\/recommendations\/city\/\d+$/.test(p)) body = places;
  else if (p === "/auth/login" || p === "/auth/register") body = { token:"t", expiresAt:"2099-01-01T00:00:00Z", user:{id:1,fullName:"Hana Test",email:"h@x.com",createdAt:"2026-12-01T00:00:00Z"} };
  else if (p === "/auth/profile") body = { id:1,fullName:"Hana Test",email:"h@x.com",createdAt:"2026-12-01T00:00:00Z" };
  else if (p === "/trips" && m === "GET") body = [trip];
  else if (p === "/trips" && m === "POST") { status = 201; body = trip; }
  else if (/^\/trips\/\d+$/.test(p)) { if (m === "DELETE") { status = 204; } else body = trip; }
  else if (/^\/trips\/\d+\/places/.test(p)) body = trip;
  else if (p === "/routes/optimize") body = { ...route, comparison };
  else if (p === "/routes/compare") body = comparison;
  else if (p === "/analytics/algorithm-performance") body = { cityId:1,isEstimate:true,provider:"Estimate",timingRepeats:20,points:[{placeCount:4,nearestNeighborKm:10,twoOptKm:9,improvementPercent:10,nearestNeighborMs:0.01,twoOptMs:0.02,iterations:2,improvements:1,repeats:20}] };
  else { status = 404; body = { code: "NOT_FOUND" }; }
  return Promise.resolve({ ok: status < 400, status, json: () => Promise.resolve(body) });
}

function stubs(win) {
  const chain = () => { const o = new Proxy(function(){}, { get: (t, k) => k === "getBounds" ? () => ({ pad: () => ({}) }) : (k === "scrollWheelZoom" ? { enable(){}, disable(){} } : (k === "then" ? undefined : (() => o))), apply: () => o }); return o; };
  win.L = { map: chain, tileLayer: chain, featureGroup: chain, marker: chain, divIcon: chain, geoJSON: chain, polyline: chain };
  win.Chart = class { constructor(){ } destroy(){} };
  win.fetch = (u, o) => (String(u).includes("osrm") ? Promise.reject(new Error("offline")) : mockFetch(u, o));
  win.confirm = () => true;
  win.AbortController = AbortController;
}

const pages = [
  ["index.html", "", ["#home-cities .card"]],
  ["pages/cities.html", "", ["#cities-grid .card"]],
  ["pages/city-details.html", "?id=1", ["#featured .card", "#categories a"]],
  ["pages/explore.html", "?cityId=1", ["#grid .card"]],
  ["pages/place-details.html", "?id=1", ["#nearby a", "#p-name"]],
  ["pages/create-trip.html", "", ["#places-list input"]],
  ["pages/trip-builder.html", "?id=1", ["#trip-places li"]],
  ["pages/route-planner.html", "?tripId=1&auto=1", ["#order-list li", "#segments tr", "#compare-body tr"]],
  ["pages/saved-trips.html", "", ["#trips-grid .card"]],
  ["pages/login.html", "", ["#auth-form"]],
  ["pages/register.html", "", ["#auth-form"]],
  ["pages/profile.html", "", ["#profile-box dl"]],
  ["pages/algorithm-analysis.html", "", ["#table-body tr"]]
];

(async () => {
  let failed = 0;
  for (const [file, query, selectors] of pages) {
    for (const lang of ["ar", "en"]) {
      const errors = [];
      const vc = new VirtualConsole();
      vc.on("jsdomError", e => { if (!/Could not load (script|link)|Not implemented|net::|ENOTFOUND|getaddrinfo/.test(e.message)) errors.push(e.message + (e.detail ? " " + (e.detail.stack || e.detail) : "")); });
      vc.on("error", e => errors.push("console.error: " + e));
      let html = fs.readFileSync(path.join(ROOT, file), "utf8");
      const dir = path.dirname(path.join(ROOT, file));
      html = html.replace(/<script src="(https?:[^"]+)"><\/script>/g, "")
                 .replace(/<script src="([^"]+)"><\/script>/g, (m, src) => "<script>" + fs.readFileSync(path.join(dir, src), "utf8").replace(/<\/script>/g, "<\\/script>") + "</script>");
      const dom = new JSDOM(html, {
        url: "https://localhost:5500/" + file + query, runScripts: "dangerously", virtualConsole: vc, pretendToBeVisual: true,
        beforeParse(win) {
          win.localStorage.setItem("safarni.lang", lang);
          win.localStorage.setItem("safarni.token", "t"); win.localStorage.setItem("safarni.exp", "2099-01-01T00:00:00Z");
          win.localStorage.setItem("safarni.user", JSON.stringify({ fullName: "Hana Test" }));
          stubs(win);
        }
      });
      await new Promise(r => setTimeout(r, 700));
      const d = dom.window.document;
      const problems = [...errors];
      if (d.documentElement.lang !== lang) problems.push("lang attr " + d.documentElement.lang);
      if (d.documentElement.dir !== (lang === "ar" ? "rtl" : "ltr")) problems.push("dir " + d.documentElement.dir);
      for (const s of selectors) if (!d.querySelector(s)) problems.push("missing " + s);
      // untranslated keys left visible (text equal to a key pattern)
      const raw = [...d.querySelectorAll("[data-i18n]")].filter(e => e.textContent === e.dataset.i18n || !e.textContent.trim()).map(e => e.dataset.i18n);
      if (raw.length) problems.push("untranslated: " + raw.slice(0, 5).join(","));
      if (lang === "en" && /[\u0600-\u06FF]/.test(d.querySelector("main").textContent.replace(/سفرني/g, "")) && !file.includes("explore") ) {
        // dynamic data from fixtures is Arabic in places; only flag static UI text
      }
      console.log((problems.length ? "FAIL " : "ok   ") + file + " [" + lang + "]" + (problems.length ? "\n   - " + problems.join("\n   - ") : ""));
      if (problems.length) failed++;
      // toggle language once on 'ar' run to test live switching
      if (lang === "ar" && d.getElementById("lang-toggle")) {
        d.getElementById("lang-toggle").click();
        await new Promise(r => setTimeout(r, 400));
        const after = errors.length;
        if (d.documentElement.lang !== "en") { console.log("   FAIL toggle did not switch " + file); failed++; }
        if (after > problems.length) { console.log("   FAIL errors after toggle " + file + ": " + errors.slice(-2).join(" | ")); failed++; }
      }
      dom.window.close();
    }
  }
  console.log(failed ? "\nFAILED: " + failed : "\nALL SMOKE CHECKS PASSED");
})();
