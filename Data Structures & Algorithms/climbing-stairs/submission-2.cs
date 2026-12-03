public class Solution {
    private Dictionary<int, int> _cache = new Dictionary<int, int>();
    public int ClimbStairs(int n) {     
        if (n <= 2) {
            return n;
        }

        if (!_cache.ContainsKey(n)) {
            _cache[n] = ClimbStairs(n-1) + ClimbStairs(n-2);
        }

        return _cache[n];
    }
}
