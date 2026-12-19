public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        var l = 0;
        var r = numbers.Length - 1;

        while (l < r) {
            if (numbers[l] + numbers[r] < target) {
                l++;
            }
            else if (numbers[l] + numbers[r] > target) {
                r--;
            }
            else {
                return new int[2] { l + 1, r + 1 };
            }
        }

        return new int[2];
    }
}
