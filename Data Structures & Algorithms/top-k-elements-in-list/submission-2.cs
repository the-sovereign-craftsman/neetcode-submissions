public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var bucket = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++) {
            if (bucket.ContainsKey(nums[i])) {
                bucket[nums[i]]++;
            }
            else {
                bucket.Add(nums[i], 1);
            }
        }

        var heap = new PriorityQueue<int, int>();
        foreach (var item in bucket) {
            if (heap.Count < k) {
                heap.Enqueue(item.Key, item.Value);
            }
            else {
                heap.EnqueueDequeue(item.Key, item.Value);
            }
        }

        return heap.UnorderedItems.Select(x => x.Element).ToArray();
    }
}
