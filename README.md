# سفرني | Safarni

**العربية:** سفرني منصة ذكية لتخطيط الرحلات: اكتشف المدن والأماكن السياحية، اختر ما تريد زيارته، ودع الخوارزميات ترتّب مسارك. هذه الحزمة تحتوي على الخوارزميات وهياكل البيانات مع الاختبارات، وواجهة ثنائية اللغة مبدئية، والتوثيق.

**English:** Safarni is a smart trip-planning platform: discover cities and attractions, pick what to visit, and let algorithms order your route. This package contains the data structures and algorithms with unit tests, a first bilingual frontend, and documentation.

## Status (honest)
| Part | Status |
|---|---|
| Core: Graph, MinHeap, Dijkstra, BFS, DFS, Nearest Neighbor, 2-opt, Merge Sort, route optimization service | Written. **Not compiled or run** (no .NET SDK in the environment that created it). |
| xUnit tests (algorithms, optimization service, geo math) | Written, expected values checked by hand. **Not run.** |
| Infrastructure: EF Core model, seed data, OSRM + estimate providers, hasher, RoutePlanner | Written, **not compiled**. |
| API: auth (JWT), cities, places, trips, routes, recommendations, analytics, Swagger | Written, **not compiled or run**. All endpoints from the spec are implemented. |
| Frontend: 13 pages, AR/EN with RTL/LTR, Leaflet maps, Chart.js analysis | Written. All pages were loaded in a simulated browser (jsdom) with a stubbed API, in both languages, with no script errors. **Not tested in a real browser or against the real API**; visual quality unchecked. |
| EF migrations | **Not included** (need the SDK); `EnsureCreated()` fallback provided. |
| API integration tests | **Not included.** |
| Images, ratings, fees, opening hours | **Empty on purpose** (not verified). |

First step on your PC: open `Safarni.sln`, build, run the tests, then follow `Documentation/SETUP_GUIDE.md`.
