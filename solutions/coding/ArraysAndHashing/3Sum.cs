/*
Given an integer array nums, you need to find all elements nums[i], nums[j], and nums[k] such that:
• i != j, i != k, and j != k (the indices must be distinct)
• nums[i] + nums[j] + nums[k] == 0
• The solution set must not contain duplicate triplets (e.g., if [-1, 0, 1] is in your result, 
you cannot also include [0, -1, 1] or another [-1, 0, 1]).

*/

using System;
using System.Collections.Generic;

namespace Coding;

public static class ThreeSum
{
    public static void RunTest()
    {
        
    }

    public static IList<int[]> GetThreeSumTriplets(int[] nums)
    {
        Array.Sort(nums);

        IList<IList<int>> result = [];
        int left = 0;
        int right = nums.Length-1;
        IList<int> kResult;

        for(int i = 0; i < nums.Length; i++){
            kResult = [];

            while(left < right){
                // slide over duplicates
                while(nums[left] == nums[left+1] && left < right){
                    left++;
                }
                while(nums[right] == nums[right-1] && left < right){
                    right--;
                }
                if(nums[left]+nums[right] == nums[i]){
                    kResult.Add(nums[left]);
                    kResult.Add(nums[right]);
                    kResult.Add(nums[i]);
                }
                else if(nums[left]+nums[right] < nums[i]){
                    left++;
                }
                else{
                    right--;
                }
            }

            if(kResult.Any()){
                result.Add(kResult);
            }

            left = 0;
            right = nums.Length-1;
        }
        return result;
    }
}