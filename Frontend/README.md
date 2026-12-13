# Safarni Frontend

Vanilla HTML/CSS/JS + Bootstrap 5.3 (RTL build loaded automatically in Arabic) + Leaflet + Chart.js. No framework.

Run: edit `js/config.js` (`API_BASE_URL`), then serve this folder, e.g. `python -m http.server 5500` (port 5500 is allowed by the API's CORS list in `appsettings.json`).

## Structure
- `index.html`, `pages/*.html` — pages (each has `data-page` on `<body>`; controllers run only on their page).
- `js/i18n.js` + `js/i18n-pages.js` — ALL UI text (ar/en). Add keys to both languages.
- `js/api.js` — every backend call. `js/auth.js` — JWT state + login/register/profile.
- `js/places.js`, `js/trips.js`, `js/route-planner.js`, `js/algorithm-analysis.js`, `js/map.js`, `js/recommendations.js`, `js/cities.js`, `js/utils.js`, `js/navigation.js` (navbar, footer, logo).
- `css/main.css` — uses logical properties (`margin-inline-*`, `border-inline-*`); Bootstrap RTL handles the rest.

## Logo
Replace the string in `Layout.logoHtml()` (`js/navigation.js`) and put the file in `assets/logo/`.

## Smoke test (optional)
`cd tests && npm install && npm test` loads every page in jsdom with a stubbed API/Leaflet/Chart, in Arabic and English, and reports script errors. It checks wiring only, not visual quality.
