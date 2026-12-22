/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public bool HasCycle(ListNode head) {
        var cache = new Dictionary<ListNode, int>();

        var curr = head;
        var i = 0;
        while (curr != null) {
            if (cache.TryGetValue(curr, out int index)) {
                return true;
            }

            cache.Add(curr, i);
            i++;

            curr = curr.next;
        }

        return false;
    }
}
