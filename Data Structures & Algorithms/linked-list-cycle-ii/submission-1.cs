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
    public ListNode DetectCycle(ListNode head) {
        var fast = head;
        var slow = head;

        do {
            if (fast == null || fast.next == null) {
                return null;
            }
            
            fast = fast.next.next;
            slow = slow.next;
        }
        while (slow != fast);

        var slow2 = head;
        while (slow != slow2) {
            slow = slow.next;
            slow2 = slow2.next;
        }

        return slow;
    }
}
