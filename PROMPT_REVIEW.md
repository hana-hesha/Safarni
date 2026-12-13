# Review of the Safarni Master Prompt

## Strengths
Clear phases, concrete DSA requirements, strict honesty rules (no fabricated data, no straight-line distance presented as road distance), and a clean layered architecture.

## Suggested improvements
1. **Split it into several sessions/prompts.** One prompt for the whole product is too large for one run. Recommended order:
   1. Core + Tests (done in this package, needs a first compile on your machine)
   2. Infrastructure: EF Core entities, migrations, seed data
   3. API: auth (JWT), cities/places/trips/routes controllers, Swagger
   4. Frontend pages connected to the API
   5. Maps + route planner (Leaflet + OSRM)
   6. Analytics page (Chart.js) with real `Stopwatch` data
2. **Check the .NET version first.** Add: "Run `dotnet --list-sdks`; use .NET 10 only if installed, otherwise .NET 8 LTS, and document it."
3. **Seed data policy.** Say exactly which fields may be filled (names, coordinates, category) and which stay null until verified (ratings, fees, opening hours). Otherwise the agent may invent them.
4. **Define the cost matrix source.** State that OSRM is the default, straight-line is a labelled fallback, and the API response must include a field like `isEstimate`.
5. **Define 2-opt scope.** Open path vs. round trip, and fixed start. (Implemented here as open path, fixed start.)
6. **Pick one translation strategy for the database** (`NameAr`/`NameEn` columns, as in your entity list) and tell the agent not to mix approaches.
7. **API contract first.** Ask for the DTO list (or an OpenAPI file) before the frontend is built, so both sides match.
8. **Use Claude Code (or similar) on your PC** for the full build: it can run `dotnet build`, `dotnet test`, and migrations, which this chat environment cannot.
9. Remove duplicated rules (the "do not fabricate" rule appears several times) to save space.

## Items to confirm with your instructor
- Is a frontend required, or only the backend and algorithms?
- Must 2-opt be a round trip?
- Are Merge Sort and Dijkstra expected to be used inside the API, or only tested?
