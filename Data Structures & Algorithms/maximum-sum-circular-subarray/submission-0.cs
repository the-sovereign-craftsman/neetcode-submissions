public class Solution {
    public int MaxSubarraySumCircular(int[] nums) {
        var maxSum = nums[0];
        var minSum = nums[0];
        var totalSum = 0;

        var currMax = 0;
        var currMin = 0;

        foreach (var num in nums) {
            currMax = Math.Max(currMax, 0) + num;
            currMin = Math.Min(currMin, 0) + num;

            maxSum = Math.Max(maxSum, currMax);
            minSum = Math.Min(minSum, currMin);

            totalSum += num;
        }

        var wrappedSum = totalSum - minSum;

        if (maxSum < 0) {
            return maxSum;
        }

        return Math.Max(maxSum, wrappedSum);
    }
}