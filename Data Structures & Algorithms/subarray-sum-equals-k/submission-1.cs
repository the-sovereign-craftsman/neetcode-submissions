public class Solution {
    public int SubarraySum(int[] nums, int k) {
        var cache = new Dictionary<int, int> ();
        cache.Add(0, 1);

        var runningTotal = 0;
        var count = 0;
        for (var i = 0; i < nums.Length; i++) {
            runningTotal += nums[i];
            var target = runningTotal - k;
            if (cache.TryGetValue(target, out int occurrences)) {
                count += occurrences; 
            }
            
            cache[runningTotal] = cache.GetValueOrDefault(runningTotal) + 1;
        }

        return count;
    }
}

//prefix sum
//we need a dictionary of sum -> occurrences of that sum