public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var rowHash = new HashSet<char>[board.Length];
        var colHash = new HashSet<char>[board[0].Length];
        var boxHash = new HashSet<char>[board.Length];

        for (var i = 0; i < 9; i++) {
            rowHash[i] = new HashSet<char>();
            colHash[i] = new HashSet<char>();
            boxHash[i] = new HashSet<char>();
        }

        for (var r = 0; r < board.Length; r++) {
            for (var c = 0; c < board[0].Length; c++) {
                if (board[r][c] == '.') {
                    continue;
                }

                var val = board[r][c];

                var box = (r / 3) * 3 + (c / 3);

                if (rowHash[r].Contains(val) || colHash[c].Contains(val) || boxHash[box].Contains(val))
                {
                    return false;
                }

                rowHash[r].Add(val);
                colHash[c].Add(val);
                boxHash[box].Add(val);
            }
        }

        return true;
    }
}
