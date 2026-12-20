public class Solution {
    public int MaxArea(int[] heights) {

        var l = 0;
        var r = heights.Length - 1;
        var maxArea = 0;
        while (l < r) {
            var minHeight = Math.Min(heights[l], heights[r]);
            var area = minHeight * (r - l);
            maxArea = Math.Max(maxArea, area);

            if (heights[r] >= heights[l]) {
                l++;
            }
            else {
                r--;
            }
        }

        return maxArea;
    }
}
