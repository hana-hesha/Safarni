# API Documentation

Base URL (dev): `https://localhost:7001/api`. Swagger UI: `https://localhost:7001/swagger`.
JSON is camelCase. Auth: `Authorization: Bearer <token>`.

## Errors
Business errors: `{ "code": "TRIP_NOT_FOUND", "status": 404 }`. The frontend translates `code` (`err.<CODE>` keys in `i18n-pages.js`).
Validation errors (400): `{ "code": "VALIDATION_ERROR", "errors": { "Email": ["INVALID_EMAIL"] } }`.

## Auth
| Method | Path | Auth | Body → Response |
|---|---|---|---|
| POST | /auth/register | no | `{fullName,email,password(min 8)}` → `{token,expiresAt,user}` (409 `EMAIL_EXISTS`) |
| POST | /auth/login | no | `{email,password}` → same (401 `INVALID_CREDENTIALS`) |
| GET | /auth/profile | yes | → `{id,fullName,email,createdAt}` |

## Cities
| GET | /cities | list with `placesCount` |
|---|---|---|
| GET | /cities/{id} | one city |
| GET | /cities/{id}/places | places of the city |

## Places
| GET | /places | query: `cityId, category, q, minRating, maxFee, sortBy(name\|rating\|fee\|duration), desc, lang(ar\|en)`. Sorted with our Merge Sort; unknown (null) values are last; `minRating`/`maxFee` exclude places with unknown values. |
|---|---|---|
| GET | /places/search | `q` (required), `cityId`, `lang` |
| GET | /places/nearby | `lat, lng, radiusKm=10, limit=20, excludeId` → `[{place, straightLineDistanceKm}]` (straight-line, NOT road) |
| GET | /places/{id} | one place |

## Trips (all require auth; a user only sees their own)
| POST | /trips | `{name,cityId,startDate,numberOfDays(1-30),placeIds[]}` → TripDto |
|---|---|---|
| GET | /trips | list |
| GET | /trips/{id} | one (includes `latestRoute` only if it still matches the trip's places) |
| PUT | /trips/{id} | `{name,startDate,numberOfDays,placeOrder?}` — `placeOrder` must be exactly the trip's place ids (manual reorder); clears stored totals |
| DELETE | /trips/{id} | 204 |
| POST | /trips/{id}/places | `{placeId,plannedVisitDuration?,notes?}` (409 if already added, 400 if other city) |
| DELETE | /trips/{id}/places/{placeId} | removes and renumbers |

TripDto: `id, cityId, name, startDate, numberOfDays, createdAt, totalDistanceKm?, estimatedTravelMinutes?, estimatedVisitMinutes, estimatedBudget?, places[], latestRoute?`.
`estimatedBudget` = sum of KNOWN entry fees only (null if none known). Distance/travel time are null until a route is computed.

## Routes
| POST | /routes/optimize | `{placeIds(2-25), startPlaceId?, tripId?}`. Anonymous allowed; with `tripId` login is required and the route is saved, trip totals and visit order updated. → RouteDto |
|---|---|---|
| POST | /routes/compare | `{placeIds, startPlaceId?}` → `{original, nearestNeighbor, twoOpt, improvementOverNnPercent, improvementOverOriginalPercent, isEstimate, provider}` (the "original" is the order you sent) |
| GET | /routes/{id} | stored route (owner only) |

RouteDto: `id?, tripId?, algorithmUsed, totalDistanceKm, estimatedDurationMinutes, isEstimate, provider, createdAt, placeIds[] (visit order), segments[], comparison?`.
Units: km and minutes. `isEstimate=true` means straight-line distance with an assumed average speed (30 km/h by default), **not** road data.

## Recommendations
| GET | /recommendations/nearby | `lat,lng,radiusKm=5,limit=10` (straight-line) |
|---|---|---|
| GET | /recommendations/city/{cityId} | `limit=6, lang` — highest verified rating first; unrated places follow |

## Analytics
`GET /analytics/algorithm-performance?cityId=1` → for subsets of the city's places (4, 6, 8, … up to 12): distances, improvement %, iterations, improvements, and the average of 20 Stopwatch-measured runs for Nearest Neighbor and 2-opt. Measured live on every call; nothing is stored or hard-coded.
