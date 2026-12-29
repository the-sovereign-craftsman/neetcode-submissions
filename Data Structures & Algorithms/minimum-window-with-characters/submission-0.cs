public class Solution {
    public string MinWindow(string s, string t) {
        var tFreq = new Dictionary<char, int>();
        var windowFreq = new Dictionary<char, int>();

        foreach (var c in t) {
            tFreq[c] = tFreq.GetValueOrDefault(c) + 1;
        }

        var bestLength = int.MaxValue;
        var bestStart = 0;
        var required = tFreq.Count;
        var matches = 0;
        var l = 0;
        for (var r = 0; r < s.Length; r++) {
            windowFreq[s[r]] = windowFreq.GetValueOrDefault(s[r]) + 1;

            if (tFreq.ContainsKey(s[r]) && windowFreq[s[r]] == tFreq[s[r]]) {
                matches++;
            }

            while (matches == required) {
                if (r - l + 1 < bestLength) {
                    bestLength = r - l + 1;
                    bestStart = l;
                }
                windowFreq[s[l]]--;
                if (tFreq.ContainsKey(s[l]) && windowFreq[s[l]] < tFreq[s[l]]) {
                    matches--;
                }
                l++;
            }
        }

        return bestLength == int.MaxValue ? "" : s.Substring(bestStart, bestLength);
    }
}
