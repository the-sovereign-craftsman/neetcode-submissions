public class Solution {
    public int MinSubArrayLen(int target, int[] nums) {
        var l = 0;
        var sum = 0;
        var minLength = int.MaxValue;
        for (var r = 0; r < nums.Length; r++) {
            sum += nums[r];

            while (sum >= target) {
                minLength = Math.Min((r - l + 1), minLength);
                sum -= nums[l];
                l++;
            }
        }

        return minLength == int.MaxValue ? 0 : minLength;
    }
}