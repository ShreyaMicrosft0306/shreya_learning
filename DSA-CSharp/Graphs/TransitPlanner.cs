/*
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PROBLEM: Transit Planner with Transfer Costs
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

DESCRIPTION:
Given stations connected by directed or bidirectional routes, find the route
with the smallest total travel time. Every route has a travel time and a line
name. Switching from one line to another adds five minutes.

The planner also supports a maximum-transfer limit.

OUTPUT:
A TransitRoute containing the station sequence, line sequence, total minutes,
and number of transfers. Return null if no route satisfies the request.

EXAMPLE:
Central to Airport:
- Green: Central -> Park -> Airport = 10 minutes
- Red: Central -> Harbor -> Airport = 8 minutes
- Blue: Central -> Mall -> Stadium -> Airport = 7 minutes

The Blue route is fastest even though it has more stops.

TRICK CASES:
⚡ The current line must be part of the shortest-path state.
⚡ The transfer penalty is paid only when the next edge uses a different line.
⚡ For a transfer cap, two routes to the same station can both matter if they
  use different numbers of transfers.
⚡ One-way routes must not be added in the reverse direction.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OPTIMAL SOLUTION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

APPROACH:
Use Dijkstra's algorithm. A normal shortest-path state would be only the
current station, but that is not enough here because the cost of the next
edge depends on the line used to arrive.

Therefore each state contains:
- Current station
- Current line
- Number of transfers used

The number of transfers is part of the state for the capped search so that a
slower route with fewer transfers is not incorrectly discarded.

ALGORITHM STEPS:
1. Put the start station in a min-priority queue with cost zero.
2. For each outgoing route, add its travel time and a five-minute transfer
   penalty when its line differs from the current line.
3. Ignore states that exceed the transfer cap.
4. Relax a state when a cheaper cost is found.
5. Stop when the destination is removed from the priority queue.
6. Follow parent states backward to reconstruct the route.

TIME COMPLEXITY: O((V × L × T + E × T) log(V × L × T))
- V is the number of stations, L the number of lines, T the transfer cap,
  and E the number of directed edges.

SPACE COMPLEXITY: O(V × L × T)
- Stores distances, parents, and queued search states.

PATTERN: Dijkstra, Stateful Shortest Path
DIFFICULTY: Hard
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
*/

using System;
using System.Collections.Generic;

namespace DSA_CSharp.Graphs
{
    public sealed class TransitEdge
    {
        public TransitEdge(string destination, int travelMinutes, string lineName)
        {
            if (string.IsNullOrWhiteSpace(destination))
                throw new ArgumentException("Destination is required.", nameof(destination));
            if (travelMinutes < 0)
                throw new ArgumentOutOfRangeException(nameof(travelMinutes));
            if (string.IsNullOrWhiteSpace(lineName))
                throw new ArgumentException("Line name is required.", nameof(lineName));

            Destination = destination;
            TravelMinutes = travelMinutes;
            LineName = lineName;
        }

        public string Destination { get; }
        public int TravelMinutes { get; }
        public string LineName { get; }
    }

    public sealed class TransitNetwork
    {
        private readonly Dictionary<string, List<TransitEdge>> edgesByStation =
            new Dictionary<string, List<TransitEdge>>(StringComparer.Ordinal);

        public void AddOneWayRoute(
            string from,
            string to,
            int travelMinutes,
            string lineName)
        {
            EnsureStation(from);
            EnsureStation(to);
            edgesByStation[from].Add(new TransitEdge(to, travelMinutes, lineName));
        }

        public void AddBidirectionalRoute(
            string firstStation,
            string secondStation,
            int travelMinutes,
            string lineName)
        {
            AddOneWayRoute(firstStation, secondStation, travelMinutes, lineName);
            AddOneWayRoute(secondStation, firstStation, travelMinutes, lineName);
        }

        internal IReadOnlyList<TransitEdge> GetRoutes(string station)
        {
            return edgesByStation.TryGetValue(station, out List<TransitEdge>? routes)
                ? routes
                : Array.Empty<TransitEdge>();
        }

        internal IReadOnlyCollection<string> GetStations()
        {
            return edgesByStation.Keys;
        }

        private void EnsureStation(string station)
        {
            if (string.IsNullOrWhiteSpace(station))
                throw new ArgumentException("Station name is required.", nameof(station));

            if (!edgesByStation.ContainsKey(station))
                edgesByStation[station] = new List<TransitEdge>();
        }
    }

    public sealed class TransitRoute
    {
        public TransitRoute(
            IReadOnlyList<string> stations,
            IReadOnlyList<string> lines,
            int totalMinutes,
            int transfers)
        {
            Stations = stations;
            Lines = lines;
            TotalMinutes = totalMinutes;
            Transfers = transfers;
        }

        public IReadOnlyList<string> Stations { get; }
        public IReadOnlyList<string> Lines { get; }
        public int TotalMinutes { get; }
        public int Transfers { get; }
    }

    public sealed class TransitPlanner
    {
        private const int TransferPenalty = 5;
        private const string NoLine = "";

        private sealed class SearchState : IEquatable<SearchState>
        {
            public SearchState(string station, string line, int transfers)
            {
                Station = station;
                Line = line;
                Transfers = transfers;
            }

            public string Station { get; }
            public string Line { get; }
            public int Transfers { get; }

            public bool Equals(SearchState? other)
            {
                return other != null &&
                       Transfers == other.Transfers &&
                       StringComparer.Ordinal.Equals(Station, other.Station) &&
                       StringComparer.Ordinal.Equals(Line, other.Line);
            }

            public override bool Equals(object? obj)
            {
                return Equals(obj as SearchState);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(Station, Line, Transfers);
            }
        }

        private readonly TransitNetwork network;

        public TransitPlanner(TransitNetwork network)
        {
            this.network = network ?? throw new ArgumentNullException(nameof(network));
        }

        /// <summary>
        /// Finds the fastest route without a caller-specified transfer cap.
        /// </summary>
        public TransitRoute? FindFastestRoute(string start, string end)
        {
            return FindRoute(start, end, GetUnlimitedTransferLimit());
        }

        /// <summary>
        /// Finds the fastest route that uses at most maxTransfers transfers.
        /// </summary>
        public TransitRoute? FindFastestRoute(
            string start,
            string end,
            int maxTransfers)
        {
            if (maxTransfers < 0)
                throw new ArgumentOutOfRangeException(nameof(maxTransfers));

            return FindRoute(start, end, maxTransfers);
        }

        private TransitRoute? FindRoute(string start, string end, int maxTransfers)
        {
            if (string.IsNullOrWhiteSpace(start))
                throw new ArgumentException("Start station is required.", nameof(start));
            if (string.IsNullOrWhiteSpace(end))
                throw new ArgumentException("End station is required.", nameof(end));
            if (!network.GetStations().Contains(start) ||
                !network.GetStations().Contains(end))
                return null;

            SearchState initialState = new SearchState(start, NoLine, 0);
            Dictionary<SearchState, int> distances =
                new Dictionary<SearchState, int>();
            Dictionary<SearchState, SearchState> parents =
                new Dictionary<SearchState, SearchState>();
            PriorityQueue<SearchState, int> queue =
                new PriorityQueue<SearchState, int>();

            distances[initialState] = 0;
            queue.Enqueue(initialState, 0);

            while (queue.Count > 0)
            {
                SearchState current = queue.Dequeue();
                int currentTime = distances[current];

                if (StringComparer.Ordinal.Equals(current.Station, end))
                    return BuildRoute(current, currentTime, parents);

                foreach (TransitEdge edge in network.GetRoutes(current.Station))
                {
                    int transfer = current.Line == NoLine ||
                                   StringComparer.Ordinal.Equals(current.Line, edge.LineName)
                        ? 0
                        : 1;
                    int totalTransfers = current.Transfers + transfer;
                    if (totalTransfers > maxTransfers)
                        continue;

                    SearchState next = new SearchState(
                        edge.Destination,
                        edge.LineName,
                        totalTransfers);
                    int nextTime = currentTime +
                                   edge.TravelMinutes +
                                   transfer * TransferPenalty;

                    if (distances.TryGetValue(next, out int knownTime) &&
                        knownTime <= nextTime)
                        continue;

                    distances[next] = nextTime;
                    parents[next] = current;
                    queue.Enqueue(next, nextTime);
                }
            }

            return null;
        }

        private TransitRoute BuildRoute(
            SearchState endState,
            int totalMinutes,
            Dictionary<SearchState, SearchState> parents)
        {
            List<string> stations = new List<string>();
            List<string> lines = new List<string>();
            SearchState current = endState;

            stations.Add(current.Station);
            while (parents.TryGetValue(current, out SearchState? parent))
            {
                lines.Add(current.Line);
                stations.Add(parent.Station);
                current = parent;
            }

            stations.Reverse();
            lines.Reverse();

            return new TransitRoute(
                stations,
                lines,
                totalMinutes,
                endState.Transfers);
        }

        private int GetUnlimitedTransferLimit()
        {
            int stationCount = 0;
            foreach (string station in network.GetStations())
                stationCount++;

            return Math.Max(0, stationCount * stationCount);
        }
    }
}
