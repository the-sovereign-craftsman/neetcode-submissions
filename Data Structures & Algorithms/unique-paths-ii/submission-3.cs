public class Solution {
    public int UniquePathsWithObstacles(int[][] obstacleGrid) {
        var prevRow = new int[obstacleGrid[0].Length];

        prevRow[obstacleGrid[0].Length - 1] = 1;

        for (var r = obstacleGrid.Length - 1; r >= 0; r--) {
            var currRow = new int[obstacleGrid[0].Length];
            
            for (var c = obstacleGrid[0].Length - 1; c >= 0; c--) {
                if (obstacleGrid[r][c] == 1) {
                    currRow[c] = 0;
                }
                else {
                    var right = c + 1 < obstacleGrid[0]. Length ? currRow[c + 1] : 0;
                    currRow[c] = right + prevRow[c];
                }
            }

            prevRow = currRow;
        }

        return prevRow[0];
    }
}