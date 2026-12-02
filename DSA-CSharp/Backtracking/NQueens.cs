/*
============================================================
PROBLEM: N-Queens
============================================================

Place n queens on an n x n chessboard so that no two queens share a row,
column, or diagonal. Return every distinct valid board.

APPROACH:
Place exactly one queen in each row. For each row, try every column that is
not already occupied by a queen or either diagonal. If no position is safe,
backtrack to the previous row and try its next available column.

Three boolean arrays track occupied columns and diagonals:
- row - column + n - 1 identifies one diagonal direction.
- row + column identifies the other diagonal direction.

Each candidate position can therefore be checked in O(1) time.

TIME COMPLEXITY: O(n! * n) upper bound, including copying each solution board.
SPACE COMPLEXITY: O(n^2) for the current board and recursion state, excluding
the returned solutions.

PATTERN: Backtracking, Constraint Pruning
DIFFICULTY: Hard
============================================================
*/

using System;
using System.Collections.Generic;

namespace DSA_CSharp.Backtracking
{
    public class NQueens
    {
        /// <summary>
        /// Returns every board arrangement in which no queens attack each other.
        /// </summary>
        /// <param name="n">The board size, from 1 through 9.</param>
        /// <returns>Each solution as n strings of length n.</returns>
        public IList<IList<string>> SolveNQueens(int n)
        {
            if (n < 1 || n > 9)
                throw new ArgumentOutOfRangeException(nameof(n), "n must be between 1 and 9.");

            IList<IList<string>> solutions = new List<IList<string>>();
            char[][] board = new char[n][];

            for (int row = 0; row < n; row++)
            {
                board[row] = new char[n];
                Array.Fill(board[row], '.');
            }

            bool[] usedColumns = new bool[n];
            bool[] usedDescendingDiagonals = new bool[2 * n - 1];
            bool[] usedAscendingDiagonals = new bool[2 * n - 1];

            Backtrack(
                0,
                n,
                board,
                usedColumns,
                usedDescendingDiagonals,
                usedAscendingDiagonals,
                solutions);

            return solutions;
        }

        private void Backtrack(
            int row,
            int n,
            char[][] board,
            bool[] usedColumns,
            bool[] usedDescendingDiagonals,
            bool[] usedAscendingDiagonals,
            IList<IList<string>> solutions)
        {
            if (row == n)
            {
                List<string> solution = new List<string>(n);
                for (int currentRow = 0; currentRow < n; currentRow++)
                    solution.Add(new string(board[currentRow]));

                solutions.Add(solution);
                return;
            }

            for (int column = 0; column < n; column++)
            {
                int descendingDiagonal = row - column + n - 1;
                int ascendingDiagonal = row + column;

                if (usedColumns[column] ||
                    usedDescendingDiagonals[descendingDiagonal] ||
                    usedAscendingDiagonals[ascendingDiagonal])
                {
                    continue;
                }

                board[row][column] = 'Q';
                usedColumns[column] = true;
                usedDescendingDiagonals[descendingDiagonal] = true;
                usedAscendingDiagonals[ascendingDiagonal] = true;

                Backtrack(
                    row + 1,
                    n,
                    board,
                    usedColumns,
                    usedDescendingDiagonals,
                    usedAscendingDiagonals,
                    solutions);

                board[row][column] = '.';
                usedColumns[column] = false;
                usedDescendingDiagonals[descendingDiagonal] = false;
                usedAscendingDiagonals[ascendingDiagonal] = false;
            }
        }
    }
}
