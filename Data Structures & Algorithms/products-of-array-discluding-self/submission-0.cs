public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var pre = new int[nums.Length];
        var post = new int[nums.Length];
        var ans = new int[nums.Length];

        var product = 1;
        for (var i = 0; i < nums.Length; i++) {
            product = nums[i] * product;
            pre[i] = product;
        }

        product = 1;
        for (var j = nums.Length - 1; j >= 0; j--) {
            product = nums[j] * product;
            post[j] = product;
        }

        for (var k = 0; k < ans.Length; k++) {
            var left = k == 0 ? 1 : pre[k-1];
            var right = k == ans.Length - 1 ? 1 : post[k + 1];

            var prod = left * right;
            ans[k] = prod;
        }

        return ans;
    }
}
