public class Solution {
    public int[] CountBits(int n) {
        var ans = new int[n+1];

        for (var i = 0; i <= n; i++) {
            var count = 0;
            var j = i;
            while (j > 0) {
                if ((j & 1) == 1) {
                    count++;
                }
                j >>= 1;
            }
            ans[i] = count;
        }

        return ans;
    }
}
