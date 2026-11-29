public class Solution {
    public int OrangesRotting(int[][] grid) {
        
        var myQ = new Queue<(int x, int y)>();

        var rowLength = grid.Length;
        var colLength = grid[0].Length;

        var freshCount = 0;
        for (var r = 0; r < grid.Length; r++) {
            for (var c = 0; c < grid[r].Length; c++) {
                if (grid[r][c] == 1) {
                    freshCount++;
                }
                else if (grid[r][c] == 2) {
                    myQ.Enqueue((r, c));
                }
            }
        }

        var neighbors = new List<(int x, int y)> {
            new (1, 0), new (-1, 0), new (0, 1), new (0, -1)
        };

        var minutes = 0;
        while (myQ.Any() && freshCount > 0) {
            var count = myQ.Count();
            for (var i = 0; i < count; i++) {
                var (row, col) = myQ.Dequeue();

                foreach (var (dr, dc) in neighbors) {
                    var rdr = row + dr;
                    var cdc = col + dc;

                    if (Math.Min(rdr, cdc) < 0
                        || rdr >= rowLength
                        || cdc >= colLength
                        || grid[rdr][cdc] != 1)
                    {
                        continue;
                    }

                    myQ.Enqueue((rdr, cdc));
                    grid[rdr][cdc] = 2;
                    freshCount--;
                }
            }

            minutes++;
        }

        return freshCount > 0 ? -1 : minutes;
    }
}

//BFS matrix fill
//each minute look like it could be represented as a layer in the fill.
//fill branches out from first rotten?
