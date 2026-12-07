public class NumArray {

    private int[] prefix;
    public NumArray(int[] nums) {
        prefix = new int[nums.Length];
        var total = 0;
        for (var i = 0; i < nums.Length; i++) {
            total += nums[i];
            prefix[i] = total;
        }
    }
    
    public int SumRange(int left, int right) {
        var sumLeft = left > 0 ? prefix[left - 1] : 0;
        var sumRight = prefix[right];

        return sumRight - sumLeft;
    }
}

/**
 * Your NumArray object will be instantiated and called as such:
 * NumArray obj = new NumArray(nums);
 * int param_1 = obj.SumRange(left,right);
 */