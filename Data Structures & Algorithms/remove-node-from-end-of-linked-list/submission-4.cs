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
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        var first = head;

        while (n > 0) {
            first = first.next;
            n--;
        }

        var dummy = new ListNode();
        var curr = dummy;
        curr.next = head;

        while (first != null) {
            first = first.next;
            curr = curr.next;
        }

        curr.next = curr.next.next;

        return dummy.next;
    }
}
