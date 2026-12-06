public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var cache = new Dictionary<string, List<string>>();
        
        foreach (var s in strs) {
            var counts = new int[26];
            for (var i = 0; i < s.Length; i++) {
                counts[s[i] - 'a']++;
            }

            var key = string.Join(",", counts);
            
            if (cache.ContainsKey(key)) {
                cache[key].Add(s);
            }
            else {
                cache.Add(key, new List<string>{ s });
            }
        }

        return cache.Select(x => x.Value).ToList();
    }
}
