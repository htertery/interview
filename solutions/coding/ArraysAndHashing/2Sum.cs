/*
3Sum

Given an integer array nums, return all the pair [nums[i] + ums[j] = 0
such that i != j and nums[i] + nums[j] == k.
Notice that the solution set must not contain duplicate pair

Examples

Example 1:
• Input: nums = [-1,0,1,2,-1,-4], 0
• Output: [[-1,1]]
*/

using System;
using System.Collections.Generic;
using System.Linq;

namespace Coding.ArraysAndHashing;

public static class TwoSum { 

    public static void RunTest()
    {
        RunTests();
    }

    public static void RunTests()
    {
        Console.WriteLine("=== TwoSum ===");

        ExecuteTest("Standard case", [-1, 0, 1, 2, -1, -4], [[-1, 1]]);
        ExecuteTest("Multiple pairs", [-1, -2, -3, 1, 2, 3], [-1, 1], [-2, 2], [-3, 3]);
        ExecuteTest("Repeated values are unique", [-1, -1, 1, 1], [[-1, 1]]);
        ExecuteTest("Zero pair", [-1, 0, 0, 1], [-1, 1], [0, 0]);
        ExecuteTest("Zero pair once", [0, 0, 0], [[0, 0]]);
        ExecuteTest("No pair", [1, 2, 3, 4], []);
        ExecuteTest("Empty array", [], []);
        ExecuteTest("Single element", [0], []);
    }

    private static void ExecuteTest(string name, int[] input, params int[][] expected)
    {
        int[][] actual = GetZeroSumPair(input).Select(pair => pair.ToArray()).ToArray();

        bool passed = actual.Length == expected.Length &&
            actual.OrderBy(pair => pair[0]).ThenBy(pair => pair[1])
                .SequenceEqual(expected.OrderBy(pair => pair[0]).ThenBy(pair => pair[1]),
                    PairComparer.Instance);

        Console.WriteLine($"[{(passed ? "PASS" : "FAIL")}] {name}");
        if (!passed)
        {
            Console.WriteLine($"  Expected: {FormatPairs(expected)}");
            Console.WriteLine($"  Actual:   {FormatPairs(actual)}");
        }
    }

    private sealed class PairComparer : IEqualityComparer<int[]>
    {
        public static readonly PairComparer Instance = new();

        public bool Equals(int[] left, int[] right) =>
            left != null && right != null && left.SequenceEqual(right);

        public int GetHashCode(int[] pair) =>
            HashCode.Combine(pair.Length > 0 ? pair[0] : 0, pair.Length > 1 ? pair[1] : 0);
    }

    private static string FormatPairs(IEnumerable<int[]> pairs) =>
        "[" + string.Join(", ", pairs.Select(pair => $"[{string.Join(", ", pair)}]")) + "]";

    public static IList<int[]> GetZeroSumPair(int[] num)
    {
        ArgumentNullException.ThrowIfNull(num);

        int left = 0;
        int right = num.Length - 1;
        IList<int[]> pairs = new List<int[]>();

        int[] sorted = (int[])num.Clone();
        Array.Sort(sorted);
        int sum = 0;

        while(left < right)
        {
            sum = sorted[left] + sorted[right];
            if(sum == 0)
            {
                pairs.Add(new int[] {sorted[left], sorted[right]});
                int duplicateValue = sorted[left];
                while (left < right && sorted[left] == duplicateValue) left++;

                duplicateValue = sorted[right];
                while (left < right && sorted[right] == duplicateValue) right--;
            }
            else if(sum < 0)
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return pairs;
    }
}
