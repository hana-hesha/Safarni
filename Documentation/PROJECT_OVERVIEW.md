# Project Overview

Safarni (سفرني) is a bilingual trip planner: browse cities and attractions, build a trip, and order the visits with Nearest Neighbor + 2-opt on a road-cost matrix (OSRM) with a clearly labelled straight-line fallback.

## Architecture
- `Safarni.Core` — entities, DTOs, interfaces, data structures, algorithms, route optimization service (no dependency on EF or ASP.NET).
- `Safarni.Infrastructure` — EF Core `SafarniDbContext`, seed data, OSRM/estimate routing providers, PBKDF2 hasher, `RoutePlanner` (loads places, calls the provider, runs the optimizer, saves routes).
- `Safarni.API` — controllers, JWT, Swagger, CORS, error middleware.
- `Safarni.Tests` — xUnit tests for Core.
- `Frontend` — static site calling the API.

Simplification to mention to your instructor: controllers use `SafarniDbContext` directly for simple CRUD (no repository layer). The routing provider and the optimizer are behind interfaces (`IRoutingProvider`, `IRouteOptimizationService`) and can be swapped.

## Honest limitations
- OSRM public demo server: light use only, rate-limited, no uptime guarantee. When it fails, results are flagged as estimates.
- Seeded places have no ratings/fees/hours/images (unverified).
- Heuristics are not guaranteed optimal.
- API integration tests and EF migrations are not included (see README status).
