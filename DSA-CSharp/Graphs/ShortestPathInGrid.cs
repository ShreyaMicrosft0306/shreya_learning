/*
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PROBLEM: Shortest Path in a Grid
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

DESCRIPTION:
Given a grid containing walls (#), open cells (.), a start (S), an end (E),
and one-way passages (> or <), return the shortest path from S to E as an
ordered list of positions. Return null when E cannot be reached.

Open cells can be left in any of the four directions. A > passage can only be
left by moving right, and a < passage can only be left by moving left.

OUTPUT:
The returned path includes both S and E. Every consecutive pair of positions
is one legal move.

EXAMPLE:
Input:
#####
#S..#
#.#.#
#..E#
#####

Output:
[(1,1), (1,2), (1,3), (2,3), (3,3)]

EDGE CASES:
✓ S and E are adjacent
✓ S cannot reach E
✓ The shortest path must pass through a one-way passage
✓ A cell is reachable by multiple routes

TRICK CASES:
⚡ BFS is required because the first route found by DFS is not always shortest.
⚡ A one-way passage restricts movement when leaving that cell.
⚡ Mark cells visited when enqueuing them to avoid repeated work and cycles.
⚡ Parent pointers are needed to return the route, not just its length.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OPTIMAL SOLUTION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

APPROACH:
Treat every walkable cell as a graph node and every legal move as an edge.
Use breadth-first search starting at S. BFS explores all paths of length one,
then all paths of length two, and so on, so the first time E is reached the
route is guaranteed to be shortest.

For each visited cell, store the cell from which it was reached. Once E is
found, follow those parent pointers backward to S and reverse the result.

ALGORITHM STEPS:
1. Validate the rectangular grid and find S and E.
2. Enqueue S and mark it visited.
3. Remove a cell from the queue and generate its legal neighbors.
4. Enqueue each unvisited, non-wall neighbor and record its parent.
5. Stop when E is reached or the queue becomes empty.
6. Reconstruct the path from E back to S.

TIME COMPLEXITY: O(rows × columns)
- Every cell is visited at most once.

SPACE COMPLEXITY: O(rows × columns)
- The queue, visited matrix, and parent matrix store at most every cell.

PATTERN: Breadth-First Search, Grid Traversal
DIFFICULTY: Medium
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
*/

using System;
using System.Collections.Generic;

namespace DSA_CSharp.Graphs
{
    public class ShortestPathInGrid
    {
        private static readonly int[][] FourDirections =
        {
            new[] { -1, 0 },
            new[] { 0, 1 },
            new[] { 1, 0 },
            new[] { 0, -1 }
        };

        /// <summary>
        /// Returns the shortest legal path from S to E, or null if unreachable.
        /// </summary>
        public List<(int row, int column)>? FindShortestPath(char[][] grid)
        {
            ValidateGrid(grid, out int rows, out int columns, out (int row, int column) start, out (int row, int column) end);

            bool[,] visited = new bool[rows, columns];
            (int row, int column)[,] parent = new (int, int)[rows, columns];
            Queue<(int row, int column)> queue = new Queue<(int, int)>();

            queue.Enqueue(start);
            visited[start.row, start.column] = true;
            parent[start.row, start.column] = start;

            while (queue.Count > 0)
            {
                (int row, int column) current = queue.Dequeue();
                if (current == end)
                    return BuildPath(parent, start, end);

                foreach ((int row, int column) neighbor in GetNeighbors(
                    grid,
                    current.row,
                    current.column,
                    rows,
                    columns))
                {
                    if (visited[neighbor.row, neighbor.column] ||
                        grid[neighbor.row][neighbor.column] == '#')
                        continue;

                    visited[neighbor.row, neighbor.column] = true;
                    parent[neighbor.row, neighbor.column] = current;
                    queue.Enqueue(neighbor);
                }
            }

            return null;
        }

        private static IEnumerable<(int row, int column)> GetNeighbors(
            char[][] grid,
            int row,
            int column,
            int rows,
            int columns)
        {
            if (grid[row][column] == '>')
            {
                if (column + 1 < columns)
                    yield return (row, column + 1);
                yield break;
            }

            if (grid[row][column] == '<')
            {
                if (column - 1 >= 0)
                    yield return (row, column - 1);
                yield break;
            }

            foreach (int[] direction in FourDirections)
            {
                int nextRow = row + direction[0];
                int nextColumn = column + direction[1];

                if (nextRow >= 0 && nextRow < rows &&
                    nextColumn >= 0 && nextColumn < columns)
                {
                    yield return (nextRow, nextColumn);
                }
            }
        }

        private static List<(int row, int column)> BuildPath(
            (int row, int column)[,] parent,
            (int row, int column) start,
            (int row, int column) end)
        {
            List<(int row, int column)> path = new List<(int, int)>();
            (int row, int column) current = end;

            while (true)
            {
                path.Add(current);
                if (current == start)
                    break;

                current = parent[current.row, current.column];
            }

            path.Reverse();
            return path;
        }

        private static void ValidateGrid(
            char[][] grid,
            out int rows,
            out int columns,
            out (int row, int column) start,
            out (int row, int column) end)
        {
            if (grid == null || grid.Length == 0 || grid[0] == null ||
                grid[0].Length == 0)
            {
                throw new ArgumentException("Grid must not be empty.", nameof(grid));
            }

            rows = grid.Length;
            columns = grid[0].Length;
            start = (-1, -1);
            end = (-1, -1);

            for (int row = 0; row < rows; row++)
            {
                if (grid[row] == null || grid[row].Length != columns)
                    throw new ArgumentException(
                        "Grid must be rectangular.",
                        nameof(grid));

                for (int column = 0; column < columns; column++)
                {
                    char cell = grid[row][column];
                    if (cell == 'S')
                        start = (row, column);
                    else if (cell == 'E')
                        end = (row, column);
                    else if (cell != '#' && cell != '.' &&
                             cell != '>' && cell != '<')
                    {
                        throw new ArgumentException(
                            "Grid contains an invalid cell.",
                            nameof(grid));
                    }
                }
            }

            if (start.row == -1 || end.row == -1)
                throw new ArgumentException(
                    "Grid must contain one S and one E.",
                    nameof(grid));
        }
    }
}
