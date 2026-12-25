public class Solution {
    public double FindMedianSortedArrays(int[] nums1, int[] nums2) {
        if (nums1.Length > nums2.Length) {
            return FindMedianSortedArrays(nums2, nums1);
        }
        
        var totalLength = nums1.Length + nums2.Length;
        var l = 0;
        var r = nums1.Length;
        while (l <= r) {
            var i = l + (r - l) / 2;
            var half = (totalLength + 1) / 2;
            var j = half - i;

            var aLeftMax = i == 0 ? int.MinValue : nums1[i - 1];
            var bLeftMax = j == 0 ? int.MinValue : nums2[j - 1];
            var aRightMin = i == nums1.Length ? int.MaxValue : nums1[i];
            var bRightMin = j == nums2.Length ? int.MaxValue : nums2[j];

            if (aLeftMax > bRightMin) {
                r = i - 1;
            }
            else if (bLeftMax > aRightMin){
                l = i + 1;
            }
            else {
                var leftMax = Math.Max(aLeftMax, bLeftMax);
                if (totalLength % 2 != 0) {
                    return leftMax;
                }
                
                var rightMin = Math.Min(aRightMin, bRightMin);

                return (leftMax + rightMin) / 2.0;
            }
        }

        return -1;
    }
}
