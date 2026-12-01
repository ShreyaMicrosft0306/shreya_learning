/*
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PROBLEM: Battleship
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

DESCRIPTION:
You are given an n x n Battleship board and a way to fire at a cell. Each
shot returns HIT, SUNK, or MISS. A repeated shot is also a MISS and still
counts, so the goal is to sink the whole fleet without firing twice.

The fleet contains two ships, a Cruiser and a Submarine, each three cells
long. The board does not reveal where the ships are.

INPUT:
- Board size n
- A board callback that accepts (row, column) and returns a ShotResult

OUTPUT:
The number of shots fired before both ships are sunk.

EDGE CASES:
✓ A hit can be followed by a sunk result for the same ship
✓ A target cell may already have been fired at
✓ A ship may be vertical or horizontal
✓ A target queue can contain cells that are outside the board

TRICK CASES:
⚡ Do not scan only one color: every length-three ship contains a cell whose
  row + column is even, but that cell is not necessarily the ship's first cell.
⚡ Do not stop after the first HIT; only SUNK confirms that a ship is down.
⚡ Do not fire a cell twice when switching from hunt mode to target mode.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OPTIMAL SOLUTION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

APPROACH:
Use hunt-and-target.

In hunt mode, fire only at checkerboard cells where (row + column) is even.
Every horizontal or vertical ship of length three must occupy at least one of
these cells, so this reduces the search area by about half without risking a
ship being skipped.

When a hunt shot is a HIT, switch to target mode by trying its four orthogonal
neighbors. A ship's cells are connected horizontally or vertically, so one of
those neighbors can continue the search. Every HIT adds its neighbors to the
target queue. SUNK reduces the remaining ship count.

ALGORITHM STEPS:
1. Keep a fired matrix and a queue of cells to target.
2. Fire unvisited checkerboard cells until a ship is found or the hunt ends.
3. For every HIT, enqueue its four neighbors.
4. Drain the target queue, ignoring out-of-bounds and already-fired cells.
5. Return to hunt mode after the target queue is empty.
6. Stop when both ships have returned SUNK.

TIME COMPLEXITY: O(n²)
- Each board cell is fired at most once.

SPACE COMPLEXITY: O(n²)
- The fired matrix and target queue can both contain O(n²) cells.

PATTERN: Grid Traversal, Hunt and Target
DIFFICULTY: Medium
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
*/

using System;
using System.Collections.Generic;

namespace DSA_CSharp.Design
{
    public enum ShotResult
    {
        Miss,
        Hit,
        Sunk
    }

    public interface IBoard
    {
        ShotResult CheckShot(int row, int column);
    }

    public sealed class Board : IBoard
    {
        private readonly int boardSize;
        private readonly List<HashSet<(int row, int column)>> ships;
        private readonly HashSet<(int row, int column)> firedCells =
            new HashSet<(int row, int column)>();
        private readonly HashSet<(int row, int column)> destroyedCells =
            new HashSet<(int row, int column)>();

        public Board(
            int boardSize,
            IEnumerable<IEnumerable<(int row, int column)>> shipLayouts)
        {
            if (boardSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(boardSize));
            if (shipLayouts == null)
                throw new ArgumentNullException(nameof(shipLayouts));

            this.boardSize = boardSize;
            ships = new List<HashSet<(int row, int column)>>();
            HashSet<(int row, int column)> occupiedCells =
                new HashSet<(int row, int column)>();

            foreach (IEnumerable<(int row, int column)> layout in shipLayouts)
            {
                if (layout == null)
                    throw new ArgumentException("A ship layout cannot be null.", nameof(shipLayouts));

                HashSet<(int row, int column)> ship =
                    new HashSet<(int row, int column)>();

                foreach ((int row, int column) cell in layout)
                {
                    if (!IsInBounds(cell.row, cell.column) ||
                        !ship.Add(cell) ||
                        !occupiedCells.Add(cell))
                    {
                        throw new ArgumentException(
                            "Ships must contain unique, non-overlapping in-bounds cells.",
                            nameof(shipLayouts));
                    }
                }

                if (ship.Count == 0)
                    throw new ArgumentException(
                        "A ship must contain at least one cell.",
                        nameof(shipLayouts));

                ships.Add(ship);
            }
        }

        public ShotResult CheckShot(int row, int column)
        {
            if (!IsInBounds(row, column))
                throw new ArgumentOutOfRangeException(
                    $"Shot ({row}, {column}) is outside the board.");

            if (!firedCells.Add((row, column)))
                return ShotResult.Miss;

            foreach (HashSet<(int row, int column)> ship in ships)
            {
                if (!ship.Contains((row, column)))
                    continue;

                destroyedCells.Add((row, column));
                return IsSunk(ship) ? ShotResult.Sunk : ShotResult.Hit;
            }

            return ShotResult.Miss;
        }

        private bool IsSunk(HashSet<(int row, int column)> ship)
        {
            foreach ((int row, int column) cell in ship)
            {
                if (!destroyedCells.Contains(cell))
                    return false;
            }

            return true;
        }

        private bool IsInBounds(int row, int column)
        {
            return row >= 0 && row < boardSize &&
                   column >= 0 && column < boardSize;
        }
    }

    public class Battleship
    {
        private static readonly int[][] Directions =
        {
            new[] { -1, 0 },
            new[] { 0, 1 },
            new[] { 1, 0 },
            new[] { 0, -1 }
        };

        private const int FleetSize = 2;

        /// <summary>
        /// Sinks the two three-cell ships using the supplied board.
        /// </summary>
        public int SinkAllShips(IBoard board, int boardSize)
        {
            if (board == null)
                throw new ArgumentNullException(nameof(board));

            return SinkAllShips(boardSize, board.CheckShot);
        }

        /// <summary>
        /// Delegate-based overload that is convenient for tests and adapters.
        /// </summary>
        public int SinkAllShips(int boardSize, Func<int, int, ShotResult> checkShot)
        {
            if (boardSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(boardSize));
            if (checkShot == null)
                throw new ArgumentNullException(nameof(checkShot));

            bool[,] fired = new bool[boardSize, boardSize];
            Queue<(int row, int column)> targets = new Queue<(int, int)>();
            int shipsRemaining = FleetSize;
            int shots = 0;

            for (int row = 0; row < boardSize && shipsRemaining > 0; row++)
            {
                for (int column = 0; column < boardSize && shipsRemaining > 0; column++)
                {
                    if ((row + column) % 2 != 0)
                        continue;

                    Fire(row, column, checkShot, fired, targets, ref shipsRemaining, ref shots);

                    while (targets.Count > 0 && shipsRemaining > 0)
                    {
                        (int targetRow, int targetColumn) = targets.Dequeue();
                        if (!IsInBounds(targetRow, targetColumn, boardSize) ||
                            fired[targetRow, targetColumn])
                            continue;

                        Fire(
                            targetRow,
                            targetColumn,
                            checkShot,
                            fired,
                            targets,
                            ref shipsRemaining,
                            ref shots);
                    }
                }
            }

            return shots;
        }

        private static void Fire(
            int row,
            int column,
            Func<int, int, ShotResult> checkShot,
            bool[,] fired,
            Queue<(int row, int column)> targets,
            ref int shipsRemaining,
            ref int shots)
        {
            if (fired[row, column])
                return;

            fired[row, column] = true;
            shots++;
            ShotResult result = checkShot(row, column);

            if (result == ShotResult.Sunk)
                shipsRemaining--;

            if (result == ShotResult.Hit)
                EnqueueNeighbors(row, column, targets);
        }

        private static void EnqueueNeighbors(
            int row,
            int column,
            Queue<(int row, int column)> targets)
        {
            foreach (int[] direction in Directions)
                targets.Enqueue((row + direction[0], column + direction[1]));
        }

        private static bool IsInBounds(int row, int column, int boardSize)
        {
            return row >= 0 && row < boardSize && column >= 0 && column < boardSize;
        }
    }
}
