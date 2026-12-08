public class Solution {
    public int LongestConsecutive(int[] nums) {
        var numSet = new HashSet<int>();

        for (var i = 0; i < nums.Length; i++) {
            numSet.Add(nums[i]);
        }

        var maxSequence = 0;
        
        for (var j = 0; j < nums.Length; j++) {
            var val = nums[j];
            var sequenceLength = 0;
            if (!numSet.Contains(val - 1)) {
                sequenceLength++;
                while (numSet.Contains(val + sequenceLength)) {
                    sequenceLength++;

                }

                maxSequence = Math.Max(maxSequence, sequenceLength);
            }
        }

        return maxSequence;
    }
}
