public class Solution {
    public int[] MaxSlidingWindow(int[] nums, int k) {
        
        var maxHeap = new PriorityQueue<int, int>();
        var maxList = new List<int>();

        for (var i = 0; i < nums.Length; i++) {
            maxHeap.Enqueue(i, -nums[i]);

            if (i >= k - 1) {
                while (maxHeap.Peek() <= i - k) {
                    maxHeap.Dequeue();
                }

                maxList.Add(nums[maxHeap.Peek()]);
            }
        }

        return maxList.ToArray();
    }
}

//create a max heap that records both the element value and its index.
