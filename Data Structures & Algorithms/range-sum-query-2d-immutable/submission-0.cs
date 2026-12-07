public class NumMatrix {

    private int[][] prefix;
    public NumMatrix(int[][] matrix) {
        prefix = new int[matrix.Length][];

        for (var r = 0; r < matrix.Length; r++) {
            prefix[r] = new int[matrix[0].Length];
            for (var c = 0; c < matrix[0].Length; c++) {
                var left = c == 0 ? 0 : prefix[r][c - 1];
                var up = r == 0 ? 0 : prefix[r - 1][c];
                var diagonal = c == 0 || r == 0 ? 0 : prefix[r - 1][c - 1];

                prefix[r][c] = matrix[r][c] + left + up - diagonal;
            }
        }
    }
    
    public int SumRegion(int row1, int col1, int row2, int col2) {
        var total = prefix[row2][col2];
        var above = row1 == 0 ? 0 : prefix[row1 - 1][col2];
        var left = col1 == 0 ? 0 : prefix[row2][col1 - 1];
        var corner = row1 == 0 || col1 == 0 ? 0 : prefix[row1 - 1][col1 - 1];

        return total - above - left + corner;
    }
}

/**
 * Your NumMatrix object will be instantiated and called as such:
 * NumMatrix obj = new NumMatrix(matrix);
 * int param_1 = obj.SumRegion(row1,col1,row2,col2);
 */