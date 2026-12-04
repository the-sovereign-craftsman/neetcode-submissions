public class Solution {
    public int UniquePaths(int m, int n) {
        var prevRow = new int[n];

        for (var r = m - 1; r >= 0; r--) {
            var currRow = new int[n];

            currRow[n-1] = 1;

            for (var c = n - 2; c >= 0; c--) {
                currRow[c] = currRow[c + 1] + prevRow[c];
            }

            prevRow = currRow;
        }

        return prevRow[0];
    }
}
