public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);

        var results = new List<List<int>>();

        for (var i = 0; i < nums.Length; i++) {
            if (i > 0 && nums[i] == nums[i - 1]) {
                continue;
            }

            var target = nums[i] * -1;
            var l = i + 1;
            var r = nums.Length - 1;

            while (l < r) {
                if (nums[l] + nums[r] < target) {
                    l++;
                }
                else if (nums[l] + nums[r] > target) {
                    r--;
                }
                else {
                    results.Add(new List<int> { nums[i], nums[l], nums[r] });
                    l++;
                    r--;
                    while (l < r && nums[l] == nums[l - 1]) {
                        l++;
                    }
                }
            }
            
        }

        return results;
    }
}
