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
    public int PairSum(ListNode head) {
        var fast = head.next;
        var slow = head;

        while (fast != null && fast.next != null) {
            fast = fast.next.next;
            slow = slow.next;
        }

        var curr = slow.next;
        ListNode prev = null;

        while (curr != null) {
            var next = curr.next;
            curr.next = prev;
            prev = curr;
            curr = next;
        }

        var list1 = head;
        var list2 = prev;

        var maxTwin = 0;
        while (list1 != null && list2 != null) {
            var sum = list1.val + list2.val;
            maxTwin = Math.Max(maxTwin, sum);
            list1 = list1.next;
            list2 = list2.next;
        }

        return maxTwin;
    }
}