public class Solution {
    public int RemoveDuplicates(int[] nums) {
        var l = 0;
        var count = 0;
        for (var r = 0; r < nums.Length; r++) {
            if (r > 0 && nums[r] == nums[r - 1]) {
                count++;
            }
            else {
                count = 1;
            }

            if (count <= 2) {
                nums[l] = nums[r];
                l++;
            }
        }

        return l;
    }
}