public class Solution {
    public bool CheckInclusion(string s1, string s2) {
        if (s1.Length > s2.Length) {
            return false;
        }

        var s1Freq = new int[26];
        var s2Freq = new int[26];

        for (var i = 0; i < s1.Length; i++) {
            s1Freq[s1[i] - 'a']++;
        }

        var l = 0;
        for (var r = 0; r < s2.Length; r++) {
            s2Freq[s2[r] - 'a']++;

            if (r - l + 1 == s1.Length) {
                var freqMatch = true;
                for (var j = 0; j < 26; j++) {
                    if (s1Freq[j] != s2Freq[j]) {
                        freqMatch = false;
                    }
                }

                if (freqMatch) {
                    return true;
                }

                s2Freq[s2[l] - 'a']--;
                l++;
            }
        }

        return false;
    }
}
