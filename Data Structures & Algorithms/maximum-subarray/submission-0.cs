public class Solution {
    public int MaxSubArray(int[] nums) {
        var maxSum = nums[0];
        var currSum = 0;

        foreach (var num in nums) {
            currSum = Math.Max(currSum, 0) + num;

            maxSum = Math.Max(maxSum, currSum);
        }

        return maxSum;
    }
}
