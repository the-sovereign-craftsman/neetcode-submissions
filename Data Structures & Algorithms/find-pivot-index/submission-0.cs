public class Solution {
    public int PivotIndex(int[] nums) {
        var prefixArr = new int[nums.Length];
        prefixArr[0] = nums[0];

        for (var i = 1; i < nums.Length; i++) {
            prefixArr[i] = prefixArr[i - 1] + nums[i];
        }

        var totalSum = prefixArr[prefixArr.Length - 1];
        Console.WriteLine("totalSum = " + totalSum);
        for (var j = 0; j < prefixArr.Length; j++) {
            var leftSum = j == 0 ? 0 : prefixArr[j - 1];
            Console.WriteLine("leftSum = " + leftSum);

            Console.WriteLine("totalSum - prefixArr[j] = " + (totalSum - prefixArr[j]));
            if ((totalSum - prefixArr[j]) == leftSum) {
                return j;
            }
        }

        return -1;
    }
}