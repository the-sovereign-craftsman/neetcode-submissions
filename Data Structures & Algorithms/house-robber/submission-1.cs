public class Solution {
    private Dictionary<int, int> _cache = new Dictionary<int, int>();
    public int Rob(int[] nums) {
        return Skip(nums, 0);
    }

    private int Skip(int[] nums, int i) {
        if (i >= nums.Length) {
            return 0;
        }

        if (_cache.ContainsKey(i)) {
            return _cache[i];
        }

        var take = nums[i] + Skip(nums, i + 2);
        var skip = Skip(nums, i + 1);

        _cache[i] = Math.Max(take, skip);
        return _cache[i];
    }
}
