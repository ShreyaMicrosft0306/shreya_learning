/*
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PROBLEM: Friend Recommendations
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

DESCRIPTION:
Given a social network of users and bidirectional friendships, recommend up
to a requested number of people for a user. A recommendation must not be the
user, must not already be a friend, and must share at least one mutual friend.

OUTPUT:
Recommendations are ranked by:
1. Number of mutual friends, highest first
2. User name alphabetically for equal mutual-friend counts

EXAMPLE:
If Alice's friends are Bob, Carol, and Dan:
- Eve is connected to Bob and Carol: 2 mutual friends
- Frank is connected to Bob: 1 mutual friend
- Grace is connected to Dan: 1 mutual friend

The order is Eve, Frank, Grace.

EDGE CASES:
✓ Unknown users return no recommendations
✓ A user with no friends returns no recommendations
✓ Existing friends are never recommended
✓ Candidates with no mutual friends are excluded
✓ maxResults = 0 returns an empty list

TRICK CASES:
⚡ Friendships are bidirectional, so every edge must be stored both ways.
⚡ A candidate connected to multiple of the user's friends is counted once per
  mutual friend, not once per friendship edge.
⚡ Alphabetical order is used only after comparing mutual-friend counts.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OPTIMAL SOLUTION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

APPROACH:
Start with the user's direct friends. For every direct friend, inspect that
friend's friends and count how often each person appears. Then filter out the
user, existing friends, and candidates with zero mutual friends.

Finally, sort the remaining candidates by mutual count descending and name
ascending, then return the requested number.

ALGORITHM STEPS:
1. Get the user's direct friends.
2. For every direct friend, count each of their friends as a mutual connection.
3. Use SocialNetwork.IsValidRecommendation to filter candidates.
4. Sort by mutual count descending and name ascending.
5. Return at most maxResults names.

TIME COMPLEXITY: O(F × A + C log C)
- F is the number of the user's friends.
- A is the average number of friends per direct friend.
- C is the number of candidate users.

SPACE COMPLEXITY: O(C)
- Stores mutual-friend counts and the recommendation list.

PATTERN: Graph Traversal, Hash Map Counting
DIFFICULTY: Easy
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
*/

using System;
using System.Collections.Generic;

namespace DSA_CSharp.Design
{
    public sealed class SocialNetwork
    {
        private readonly Dictionary<string, HashSet<string>> friendsByUser =
            new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

        public SocialNetwork(IEnumerable<string> users)
        {
            if (users == null)
                throw new ArgumentNullException(nameof(users));

            foreach (string user in users)
            {
                if (string.IsNullOrWhiteSpace(user))
                    throw new ArgumentException(
                        "User names are required.",
                        nameof(users));
                if (!friendsByUser.ContainsKey(user))
                    friendsByUser[user] = new HashSet<string>(StringComparer.Ordinal);
            }
        }

        public void AddFriendship(string firstUser, string secondUser)
        {
            EnsureUserExists(firstUser);
            EnsureUserExists(secondUser);

            if (StringComparer.Ordinal.Equals(firstUser, secondUser))
                throw new ArgumentException("A user cannot be friends with themselves.");

            friendsByUser[firstUser].Add(secondUser);
            friendsByUser[secondUser].Add(firstUser);
        }

        /// <summary>
        /// Returns the direct friends of a user.
        /// </summary>
        public IReadOnlyCollection<string> GetFriends(string user)
        {
            EnsureUserExists(user);
            return friendsByUser[user];
        }

        /// <summary>
        /// Counts the users who are friends with both supplied users.
        /// </summary>
        public int CountMutualFriends(string firstUser, string secondUser)
        {
            EnsureUserExists(firstUser);
            EnsureUserExists(secondUser);

            HashSet<string> firstFriends = friendsByUser[firstUser];
            HashSet<string> secondFriends = friendsByUser[secondUser];
            HashSet<string> smallerSet = firstFriends.Count <= secondFriends.Count
                ? firstFriends
                : secondFriends;
            HashSet<string> largerSet = ReferenceEquals(smallerSet, firstFriends)
                ? secondFriends
                : firstFriends;

            int mutualCount = 0;
            foreach (string friend in smallerSet)
            {
                if (largerSet.Contains(friend))
                    mutualCount++;
            }

            return mutualCount;
        }

        /// <summary>
        /// Checks whether a user can be recommended to another user.
        /// </summary>
        public bool IsValidRecommendation(string user, string candidate)
        {
            EnsureUserExists(user);
            EnsureUserExists(candidate);

            return !StringComparer.Ordinal.Equals(user, candidate) &&
                   !friendsByUser[user].Contains(candidate) &&
                   CountMutualFriends(user, candidate) > 0;
        }

        internal IReadOnlyCollection<string> GetUsers()
        {
            return friendsByUser.Keys;
        }

        private void EnsureUserExists(string user)
        {
            if (user == null || !friendsByUser.ContainsKey(user))
                throw new ArgumentException("User does not exist.", nameof(user));
        }
    }

    public sealed class Recommender
    {
        private sealed class Candidate
        {
            public Candidate(string user, int mutualFriends)
            {
                User = user;
                MutualFriends = mutualFriends;
            }

            public string User { get; }
            public int MutualFriends { get; }
        }

        private readonly SocialNetwork network;

        public Recommender(SocialNetwork network)
        {
            this.network = network ?? throw new ArgumentNullException(nameof(network));
        }

        /// <summary>
        /// Recommends users ranked by mutual friends, then alphabetically.
        /// </summary>
        public List<string> Recommend(string user, int maxResults = 5)
        {
            if (maxResults < 0)
                throw new ArgumentOutOfRangeException(nameof(maxResults));
            if (maxResults == 0)
                return new List<string>();

            List<Candidate> candidates = new List<Candidate>();
            foreach (string candidate in network.GetUsers())
            {
                if (!network.IsValidRecommendation(user, candidate))
                    continue;

                candidates.Add(new Candidate(
                    candidate,
                    network.CountMutualFriends(user, candidate)));
            }

            candidates.Sort((left, right) =>
            {
                int mutualComparison =
                    right.MutualFriends.CompareTo(left.MutualFriends);
                if (mutualComparison != 0)
                    return mutualComparison;

                return StringComparer.Ordinal.Compare(left.User, right.User);
            });

            int resultCount = Math.Min(maxResults, candidates.Count);
            List<string> recommendations = new List<string>(resultCount);
            for (int index = 0; index < resultCount; index++)
                recommendations.Add(candidates[index].User);

            return recommendations;
        }
    }
}
