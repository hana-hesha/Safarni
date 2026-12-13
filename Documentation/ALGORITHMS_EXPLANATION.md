# Algorithms & Data Structures — Safarni

All code is in `Backend/Safarni.Core`. Everything is hand-written; no built-in sort or priority queue is used.

| Item | File | Time | Space | Notes |
|---|---|---|---|---|
| Graph (adjacency list) | `DataStructures/Graph.cs` | AddEdge O(1), neighbors O(1) | O(V + E) | Vertices = place ids, edges = weighted (distance or time). Rejects negative weights. |
| Min Heap | `DataStructures/MinHeap.cs` | Insert/ExtractMin O(log n), Peek O(1) | O(n) | Array-backed binary heap, comparison delegate. |
| Dijkstra | `Algorithms/Dijkstra.cs` | O((V+E) log V) | O(V) | Uses the custom heap with lazy deletion. Returns `Found=false` for unreachable targets. |
| BFS | `Graph.Bfs` | O(V+E) | O(V) | Queue. |
| DFS | `Graph.Dfs` | O(V+E) | O(V) | Explicit Stack. |
| Nearest Neighbor | `Algorithms/RouteOptimizer.cs` | O(n²) | O(n) | Greedy: always go to the closest unvisited stop. |
| 2-opt | `Algorithms/RouteOptimizer.cs` | up to O(iterations · n³) as written | O(n) | Reverses a segment; keeps it only if the total cost drops. |
| Merge Sort | `Algorithms/MergeSort.cs` | O(n log n) | O(n) | Stable. Use with comparers for rating, fee, duration, name. |

## Where Dijkstra is used
`RouteOptimizationService` builds a directed `Graph` from the provider's distance matrix (and another from durations), then runs Dijkstra between every pair to get shortest-path cost matrices. With road data this rarely changes a value, but it makes the graph model real and fixes any pair where going via another stop is cheaper. Cost: n² Dijkstra runs, fine for the 25-stop limit.

## How a route is produced
1. Take the selected places and their coordinates.
2. Ask a routing provider (e.g. OSRM) for pairwise travel cost → cost matrix. If unavailable, fall back to straight-line distance and **label the result as an estimate**, never as road distance.
3. Nearest Neighbor builds an initial order from the chosen start.
4. 2-opt improves it until no reversal helps or the iteration limit is reached.
5. Report total cost, iterations, improvements, and measured time (`Stopwatch`).

## Important honesty notes
- Dijkstra finds the shortest path between **two** vertices. It does **not** solve the multi-stop ordering problem (a Traveling Salesperson variant, NP-hard).
- Nearest Neighbor + 2-opt is a **heuristic**: it usually gives a good route but does **not** guarantee the optimal one.
- The route here is an **open path** (it does not return to the start) with a fixed first stop.
- The 2-opt implementation recomputes the full path cost for each candidate. This is simple and correct (also for asymmetric costs) but slower than the delta-based version; it is fine for trip-sized inputs. A delta-based version is a good optimization to mention in your report.
- Execution times for the analysis page must come from real `Stopwatch` measurements on the backend. Do not type in numbers.
