public class Solution {
    public int LengthOfLongestSubstring(string s) {
        if (s.Length == 0) {
            return 0;
        }
        
        var cache = new Dictionary<char, int>();
        var maxSubstring = 0;
        var count = 0;
        var l = 0;
        for (var r = 0; r < s.Length; r++) {
            if (cache.ContainsKey(s[r])) {
                
                l = Math.Max(l, cache[s[r]] + 1);
                cache[s[r]] = r;
            }
            else {
                cache.Add(s[r], r);
            }

            maxSubstring = Math.Max(maxSubstring, r - l + 1);
        }

        return maxSubstring;
    }
}
