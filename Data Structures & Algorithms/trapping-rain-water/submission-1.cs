public class Solution {
    public int Trap(int[] height) {
        
        var prefixMax = new int[height.Length];
        var suffixMax = new int[height.Length];

        prefixMax[0] = height[0];
        for (var i = 1; i < height.Length; i++) {
            prefixMax[i] = Math.Max(prefixMax[i-1], height[i]);            
        }

        suffixMax[height.Length - 1] = height[height.Length - 1];
        for (var j = height.Length - 2; j >= 0; j--) {
            suffixMax[j] = Math.Max(suffixMax[j + 1], height[j]);
        }

        var totalArea = 0;
        for (var k = 1; k < height.Length - 1; k++) {
            var minBoundary = Math.Min(prefixMax[k - 1], suffixMax[k + 1]);

            var area = minBoundary - height[k];

            if (area > 0) {
                totalArea += area;
            }
        }

        return totalArea;
    }
}
