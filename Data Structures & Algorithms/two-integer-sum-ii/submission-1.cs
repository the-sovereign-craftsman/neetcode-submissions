public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        var cache = new Dictionary<int, int>();
        
        for (var i = 0; i < numbers.Length; i++) {
            var diff = target - numbers[i];
            if (cache.TryGetValue(diff, out int index)) {
                return new int[2] {index+1, i+1};
            }

            cache[numbers[i]] = i;
        }

        return new int[2];
    }
}
