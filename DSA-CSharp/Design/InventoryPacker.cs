/*
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PROBLEM: Inventory Packer
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

DESCRIPTION:
Given items with a weight and a size, assign every item to a warehouse bin.
Every bin has the same weight and size limits. An item cannot be split, and
both limits must be respected. Minimize the number of bins opened.

INPUT:
- Items identified by a unique name
- Each item's weight and size
- Maximum weight and size for every bin
- A warehouse that lists opened bins and can open a new bin

OUTPUT:
A map from each item name to the id of the bin holding it.

EXAMPLE:
Items: Monitor (8, 6), Keyboard (2, 3), Mouse (1, 1)
Limits: weight = 10, size = 10
Output: Monitor -> 0, Keyboard -> 0, Mouse -> 1

CONSTRAINTS:
- Every item must fit in an empty bin
- Item names must be unique
- An item cannot be split between bins
- Both weight and size limits apply simultaneously

EDGE CASES:
✓ Empty item list returns an empty assignment
✓ An item exactly filling either limit is valid
✓ An item exceeding either limit cannot be packed
✓ Existing bins are considered before opening new bins

TRICK CASES:
⚡ The item that is first in the input is not always the best item to pack first.
⚡ Checking only weight or only size can create an invalid assignment.
⚡ A bin can have room in one dimension but not the other.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OPTIMAL SOLUTION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

APPROACH:
Use First-Fit Decreasing. Sort items by the larger of their normalized weight
and normalized size, then place each item into the first bin where both caps
remain available. If no existing bin fits, open a new one.

Bin packing is NP-hard, so no known polynomial-time algorithm always finds the
absolute minimum for every input. First-Fit Decreasing is a fast greedy
heuristic that performs well for this problem.

ALGORITHM STEPS:
1. Validate the item and bin-limit inputs.
2. Sort items from most capacity-intensive to least capacity-intensive.
3. Load the warehouse's existing bins in creation order.
4. For each item, place it in the first bin that satisfies both limits.
5. If no bin fits, open a new bin and place the item there.
6. Return the item-to-bin assignment map.

TIME COMPLEXITY: O(n log n + n × b)
- n is the number of items and b is the number of bins.
- Sorting costs O(n log n); placement checks at most every bin per item.

SPACE COMPLEXITY: O(n + b)
- Stores the sorted items, assignment map, and current bin loads.

PATTERN: Greedy, First-Fit Decreasing, Bin Packing
DIFFICULTY: Medium
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
*/

using System;
using System.Collections.Generic;

namespace DSA_CSharp.Design
{
    public sealed class InventoryItem
    {
        public InventoryItem(string name, int weight, int size)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Item name is required.", nameof(name));
            if (weight < 0)
                throw new ArgumentOutOfRangeException(nameof(weight));
            if (size < 0)
                throw new ArgumentOutOfRangeException(nameof(size));

            Name = name;
            Weight = weight;
            Size = size;
        }

        public string Name { get; }
        public int Weight { get; }
        public int Size { get; }
    }

    public interface IWarehouse
    {
        IReadOnlyList<int> GetBins();
        int OpenBin();
    }

    public sealed class Warehouse : IWarehouse
    {
        private readonly List<int> bins = new List<int>();
        private int nextBinId;

        public IReadOnlyList<int> GetBins()
        {
            return bins.AsReadOnly();
        }

        public int OpenBin()
        {
            int binId = nextBinId++;
            bins.Add(binId);
            return binId;
        }
    }

    public sealed class InventoryPacker
    {
        private sealed class BinLoad
        {
            public BinLoad(int id)
            {
                Id = id;
            }

            public int Id { get; }
            public int Weight { get; set; }
            public int Size { get; set; }
        }

        /// <summary>
        /// Assigns every item to a bin using First-Fit Decreasing.
        /// </summary>
        public Dictionary<string, int> Pack(
            IEnumerable<InventoryItem> items,
            IWarehouse warehouse,
            int weightLimit,
            int sizeLimit)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            if (warehouse == null)
                throw new ArgumentNullException(nameof(warehouse));
            if (weightLimit <= 0)
                throw new ArgumentOutOfRangeException(nameof(weightLimit));
            if (sizeLimit <= 0)
                throw new ArgumentOutOfRangeException(nameof(sizeLimit));

            List<InventoryItem> sortedItems = new List<InventoryItem>();
            HashSet<string> itemNames = new HashSet<string>();

            foreach (InventoryItem item in items)
            {
                if (item == null)
                    throw new ArgumentException("Items cannot contain null values.", nameof(items));
                if (!itemNames.Add(item.Name))
                    throw new ArgumentException(
                        "Item names must be unique.",
                        nameof(items));
                if (item.Weight > weightLimit || item.Size > sizeLimit)
                    throw new ArgumentException(
                        $"Item '{item.Name}' does not fit in an empty bin.",
                        nameof(items));

                sortedItems.Add(item);
            }

            sortedItems.Sort((left, right) =>
            {
                double leftIntensity = CapacityIntensity(left, weightLimit, sizeLimit);
                double rightIntensity = CapacityIntensity(right, weightLimit, sizeLimit);
                return rightIntensity.CompareTo(leftIntensity);
            });

            List<BinLoad> binLoads = new List<BinLoad>();
            foreach (int binId in warehouse.GetBins())
                binLoads.Add(new BinLoad(binId));

            Dictionary<string, int> assignment = new Dictionary<string, int>();

            foreach (InventoryItem item in sortedItems)
            {
                BinLoad? selectedBin = null;
                foreach (BinLoad bin in binLoads)
                {
                    if (Fits(bin, item, weightLimit, sizeLimit))
                    {
                        selectedBin = bin;
                        break;
                    }
                }

                if (selectedBin == null)
                {
                    selectedBin = new BinLoad(warehouse.OpenBin());
                    binLoads.Add(selectedBin);
                }

                selectedBin.Weight += item.Weight;
                selectedBin.Size += item.Size;

                // Remember which bin was chosen so the caller receives the
                // required item-name to bin-id assignment.
                assignment[item.Name] = selectedBin.Id;
            }

            return assignment;
        }

        private static bool Fits(
            BinLoad bin,
            InventoryItem item,
            int weightLimit,
            int sizeLimit)
        {
            return bin.Weight + item.Weight <= weightLimit &&
                   bin.Size + item.Size <= sizeLimit;
        }

        /// <summary>
        /// Measures the larger share of either bin limit used by an item.
        /// Sorting by this value places the most restrictive items first.
        /// </summary>
        private static double CapacityIntensity(
            InventoryItem item,
            int weightLimit,
            int sizeLimit)
        {
            return Math.Max(
                (double)item.Weight / weightLimit,
                (double)item.Size / sizeLimit);
        }
    }
}
