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
    public ListNode ReverseKGroup(ListNode head, int k) {
        var dummy = new ListNode(0, head);
        var groupPrev = dummy;

        while (true) {
            var groupEnd = groupPrev;
            for (var i = 0; i < k && groupEnd != null; i++) {
                groupEnd = groupEnd.next;
            }
            if (groupEnd == null) {
                break;
            }

            var groupStart = groupPrev.next;
            var nextGroup = groupEnd.next;

            var prev = nextGroup;
            var curr = groupStart;
            while (curr != nextGroup) {
                var next = curr.next;
                curr.next = prev;
                prev = curr;
                curr = next;
            }

            groupPrev.next = groupEnd;

            groupPrev = groupStart;
        }

        return dummy.next;
    }
}
