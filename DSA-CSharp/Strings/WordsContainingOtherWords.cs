/*
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PROBLEM: Words Containing Other Words
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

DESCRIPTION:
Given a list of words, return every word that contains at least one other
word from the list as a proper substring. A proper substring must be strictly
shorter than the word containing it.

The result must preserve the order of the input list.

EXAMPLES:
["apple", "app", "banana", "nana"] -> ["apple", "banana"]
["work", "worker", "rework"]       -> ["worker", "rework"]
["cat", "dog", "bird"]              -> []

EDGE CASES:
✓ A word does not match itself
✓ Duplicate input words are handled independently
✓ A word with no shorter dictionary word inside it is excluded
✓ Empty input returns an empty result

TRICK CASES:
⚡ The matching word can begin at any position, not only position zero.
⚡ "app" is not a proper substring of "app"; it must be strictly shorter.
⚡ The output is filtered in input order, not sorted by length or alphabetically.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OPTIMAL SOLUTION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

APPROACH:
Store all unique words in a trie. For each input word, start a trie search at
every character position and walk forward while trie edges exist. If a trie
node marks the end of a word before the entire current word is consumed, the
current word contains a proper substring.

The trie avoids comparing every pair of words and naturally finds a matching
word at any starting position.

ALGORITHM STEPS:
1. Insert every non-empty input word into a trie.
2. Scan each input word from left to right.
3. Start a trie walk at every character position.
4. If a complete trie word is found before the current word ends, keep it.
5. Return kept words in their original order.

TIME COMPLEXITY: O(n × L²)
- n is the number of input words.
- L is the maximum word length.
- Each word is scanned from each possible starting position.

SPACE COMPLEXITY: O(n × L)
- Stores the unique input words in the trie.

PATTERN: Trie, String Matching
DIFFICULTY: Medium
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
*/

using System;
using System.Collections.Generic;

namespace DSA_CSharp.Strings
{
    public class WordsContainingOtherWords
    {
        private sealed class TrieNode
        {
            public Dictionary<char, TrieNode> Children { get; } =
                new Dictionary<char, TrieNode>();

            public bool IsWord { get; set; }
        }

        /// <summary>
        /// Returns input words containing another word as a proper substring.
        /// </summary>
        public List<string> FindWords(string[] words)
        {
            if (words == null)
                throw new ArgumentNullException(nameof(words));

            TrieNode root = new TrieNode();
            foreach (string word in words)
            {
                if (word == null)
                    throw new ArgumentException(
                        "Words cannot contain null values.",
                        nameof(words));
                if (word.Length > 0)
                    Insert(root, word);
            }

            List<string> result = new List<string>();
            foreach (string word in words)
            {
                if (ContainsProperWord(root, word))
                    result.Add(word);
            }

            return result;
        }

        private static void Insert(TrieNode root, string word)
        {
            TrieNode current = root;
            foreach (char character in word)
            {
                if (!current.Children.TryGetValue(
                        character,
                        out TrieNode? next))
                {
                    next = new TrieNode();
                    current.Children[character] = next;
                }

                current = next;
            }

            current.IsWord = true;
        }

        private static bool ContainsProperWord(TrieNode root, string word)
        {
            if (word.Length == 0)
                return false;

            for (int start = 0; start < word.Length; start++)
            {
                TrieNode current = root;

                for (int index = start; index < word.Length; index++)
                {
                    if (!current.Children.TryGetValue(
                            word[index],
                            out TrieNode? next))
                        break;

                    current = next;
                    int matchedLength = index - start + 1;
                    if (current.IsWord && matchedLength < word.Length)
                        return true;
                }
            }

            return false;
        }
    }
}
