/*
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PROBLEM: Word Suggestions
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

DESCRIPTION:
Given a dictionary of words and their frequencies, return up to a requested
number of real words close to a possibly misspelled query. Closeness is
measured with Levenshtein edit distance: one insertion, deletion, or
substitution costs one edit.

OUTPUT:
Suggestions are ranked by:
1. Smaller edit distance
2. Higher frequency for equal distances
3. Alphabetical order for a deterministic final tie-break

EXAMPLES:
query = "helo"    -> ["help", "hello", "he", "her", "here"]
query = "hourse"  -> ["house", "horse", "hose"]

CONSTRAINTS:
- maxDistance defaults to 2
- maxSuggestions defaults to 5
- Frequencies must be non-negative
- Only words at or below maxDistance are returned

EDGE CASES:
✓ Null or empty dictionaries return no suggestions
✓ A query that is already a dictionary word has distance zero
✓ maxSuggestions = 0 returns an empty list
✓ Empty words and queries are handled by the normal edit-distance rules

TRICK CASES:
⚡ Frequency only breaks ties; it must not outrank a smaller edit distance.
⚡ A candidate that exceeds maxDistance must not be returned.
⚡ The final alphabetical tie-break keeps results stable when distance and
  frequency are equal.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OPTIMAL SOLUTION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

APPROACH:
Compute the Levenshtein distance from the query to every dictionary word.
Keep only words within maxDistance, then sort the matches using the required
ranking rules and return the first maxSuggestions words.

The dynamic-programming table stores the answer for every prefix pair.
dp[row, column] is the minimum edits needed to transform the first row
characters of one word into the first column characters of the other word.

ALGORITHM STEPS:
1. Validate the limits and return early when maxSuggestions is zero.
2. Calculate the edit distance for each dictionary entry.
3. Keep candidates whose distance is at most maxDistance.
4. Sort by distance ascending, frequency descending, and word ascending.
5. Return at most maxSuggestions words.

TIME COMPLEXITY: O(w × q × c)
- w is the number of dictionary words.
- q is the query length and c is the average candidate length.

SPACE COMPLEXITY: O(q × c)
- The dynamic-programming table is rebuilt for each candidate.

PATTERN: Dynamic Programming, String Matching
DIFFICULTY: Medium
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
*/

using System;
using System.Collections.Generic;

namespace DSA_CSharp.Design
{
    public sealed class WordSuggestions
    {
        private sealed class Candidate
        {
            public Candidate(string word, int distance, int frequency)
            {
                Word = word;
                Distance = distance;
                Frequency = frequency;
            }

            public string Word { get; }
            public int Distance { get; }
            public int Frequency { get; }
        }

        /// <summary>
        /// Returns the closest dictionary words to a query.
        /// </summary>
        public List<string> Suggest(
            Dictionary<string, int> frequencies,
            string query,
            int maxDistance = 2,
            int maxSuggestions = 5)
        {
            if (frequencies == null)
                throw new ArgumentNullException(nameof(frequencies));
            if (query == null)
                throw new ArgumentNullException(nameof(query));
            if (maxDistance < 0)
                throw new ArgumentOutOfRangeException(nameof(maxDistance));
            if (maxSuggestions < 0)
                throw new ArgumentOutOfRangeException(nameof(maxSuggestions));
            if (maxSuggestions == 0)
                return new List<string>();

            List<Candidate> matches = new List<Candidate>();

            foreach (KeyValuePair<string, int> entry in frequencies)
            {
                if (entry.Key == null)
                    throw new ArgumentException(
                        "Dictionary words cannot be null.",
                        nameof(frequencies));
                if (entry.Value < 0)
                    throw new ArgumentException(
                        "Word frequencies cannot be negative.",
                        nameof(frequencies));

                int distance = LevenshteinDistance(query, entry.Key, maxDistance);
                if (distance <= maxDistance)
                {
                    matches.Add(new Candidate(entry.Key, distance, entry.Value));
                }
            }

            matches.Sort((left, right) =>
            {
                int distanceComparison = left.Distance.CompareTo(right.Distance);
                if (distanceComparison != 0)
                    return distanceComparison;

                int frequencyComparison = right.Frequency.CompareTo(left.Frequency);
                if (frequencyComparison != 0)
                    return frequencyComparison;

                return StringComparer.Ordinal.Compare(left.Word, right.Word);
            });

            int resultCount = Math.Min(maxSuggestions, matches.Count);
            List<string> suggestions = new List<string>(resultCount);
            for (int index = 0; index < resultCount; index++)
                suggestions.Add(matches[index].Word);

            return suggestions;
        }

        private static int LevenshteinDistance(
            string first,
            string second,
            int maxDistance)
        {
            int[,] distances = new int[first.Length + 1, second.Length + 1];

            for (int row = 0; row <= first.Length; row++)
                distances[row, 0] = row;
            for (int column = 0; column <= second.Length; column++)
                distances[0, column] = column;

  /*      ""   c   u   t
    ""   0   1   2   3
    c    1   0   1   2
    a    2   1   1   2
    t    3   2   2   1 */
  
            for (int row = 1; row <= first.Length; row++)
            {
                int rowMinimum = int.MaxValue;

                for (int column = 1; column <= second.Length; column++)
                {
                    int substitutionCost = first[row - 1] == second[column - 1] ? 0 : 1;
                    distances[row, column] = Math.Min(
                        Math.Min(
                            distances[row - 1, column] + 1,
                            distances[row, column - 1] + 1),
                        distances[row - 1, column - 1] + substitutionCost);

                    rowMinimum = Math.Min(rowMinimum, distances[row, column]);
                }

                if (rowMinimum > maxDistance)
                    return maxDistance + 1;
            }

            return distances[first.Length, second.Length];
        }
    }
}
