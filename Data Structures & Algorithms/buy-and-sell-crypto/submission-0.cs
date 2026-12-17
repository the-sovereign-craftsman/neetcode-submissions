public class Solution {
    public int MaxProfit(int[] prices) {
        var dp = new int[2];
        dp[0] = prices[0];

        for (var i = 1; i < prices.Length; i++) {
            var profitToday = prices[i] - dp[0];
            dp[1] = Math.Max(dp[1], profitToday);

            if (prices[i] < dp[0]) {
                dp[0] = prices[i];
            }
        }

        return dp[1];
    }
}
