public class Solution {
    public int MaxTurbulenceSize(int[] arr) {
        var max = 1;
        var curr = 1;
        var prevSign = 0;

        for (var i = 1; i < arr.Length; i++) {
            var sign = Math.Sign(arr[i] - arr[i - 1]);

            if (sign == 0) {
                curr = 1;
            }
            else if (sign == -prevSign) {
                curr++;
            }
            else {
                curr = 2;
            }

            prevSign = sign;
            max = Math.Max(max, curr);
        }

        return max;
    }
}