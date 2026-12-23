public class Solution {
    public int CharacterReplacement(string s, int k) {
        var cache = new Dictionary<char, int>();

        var maxLength = 0;
        var l = 0;
        for (var r = 0; r < s.Length; r++) {
            cache[s[r]] = cache.GetValueOrDefault(s[r]) + 1;

            var max = cache.Values.Max();

            if ((r - l + 1) - max <= k) {
                maxLength = Math.Max(maxLength, (r - l + 1));
            }
            else {
                cache[s[l]]--;
                l++;
            }
        }

        return maxLength;
    }
}
