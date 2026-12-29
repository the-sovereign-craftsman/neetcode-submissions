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
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        
        ListNode dummy = new ListNode();
        var curr = dummy;
        var carry = 0;
        while (l1 != null || l2 != null || carry != 0) {

            var d1 = l1 == null ? 0 : l1.val;
            var d2 = l2 == null ? 0 : l2.val;

            var sum = d1 + d2 + carry;

            ListNode newNode;
            if (sum > 9) {
                carry = 1;
                var rem = sum % 10;
                newNode = new ListNode(rem);
            }
            else {
                carry = 0;
                newNode = new ListNode(sum);
            }

            curr.next = newNode;
            curr = curr.next;

            l1 = l1 == null ? null : l1.next;
            l2 = l2 == null ? null : l2.next;
        }

        return dummy.next;
    }
}
