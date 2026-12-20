public class Solution {
    public int LargestRectangleArea(int[] heights) {
        var maxHeight = 0;
        var maxArea = 0;

        var myStack = new Stack<(int height, int start)>();
        for (var i = 0; i < heights.Length; i++) {
            var start = i;
            while (myStack.Count > 0 && myStack.Peek().height > heights[i]) {
                var (poppedHeight, poppedStart) = myStack.Pop();
                var area = poppedHeight * (i - poppedStart);
                maxArea = Math.Max(maxArea, area);
                start = poppedStart;
            }

            myStack.Push((heights[i], start));
        }

        while (myStack.Count > 0) {
            var (poppedHeight, poppedStart) = myStack.Pop();
            var area = poppedHeight * (heights.Length - poppedStart);
            maxArea = Math.Max(maxArea, area);
        }

        return maxArea;
    }
}

//max of heights[i];
//heights.Length;
//max of contiguous rows of the same height;
