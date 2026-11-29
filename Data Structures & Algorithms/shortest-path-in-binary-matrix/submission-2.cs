public class Solution {
    public int ShortestPathBinaryMatrix(int[][] grid) {
        if (grid[0][0] == 1) {
            return -1;
        }

        var myQ = new Queue<(int x, int y)>();
        var visited = new HashSet<(int x, int y)>();

        var rowLength = grid.Length;
        var colLength = grid[0].Length;

        var neighbors = new List<(int x, int y)> {
            new (1, 0), new (-1, 0), new (0, 1), new (0, -1),
            new (1, 1), new (1, -1), new (-1, 1), new (-1, -1)
        };

        myQ.Enqueue((0, 0));
        int length = 1;

        while (myQ.Any()) {
            var count = myQ.Count();
            for (var i = 0; i < count; i++) {
                var (row, col) = myQ.Dequeue();

                if ((row == rowLength - 1) && (col == colLength - 1)) {
                    return length;
                }

                foreach (var (dr, dc) in neighbors) {
                    var rdr = row + dr;
                    var cdc = col + dc;

                    if (Math.Min(rdr, cdc) < 0
                        || rdr >= rowLength
                        || cdc >= colLength
                        || grid[rdr][cdc] == 1
                        || visited.Contains((rdr, cdc)))
                    {
                        continue;
                    }

                    myQ.Enqueue((rdr, cdc));
                    visited.Add((rdr, cdc));
                }

            }

            length++;
        }

        return -1;
    }
}