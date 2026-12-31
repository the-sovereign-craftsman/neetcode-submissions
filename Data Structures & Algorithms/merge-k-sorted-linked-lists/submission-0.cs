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
    public ListNode MergeKLists(ListNode[] lists) {
        if (lists.Length == 0) {
            return null;
        }

        while (lists.Length > 1) {
            var mergedLists = new List<ListNode>();
            var i = 0;
            while (i < lists.Length) {
                var mergedList = new ListNode();

                if (i + 1 >= lists.Length) {
                    mergedList = lists[i];
                }
                else {
                    mergedList = MergeLists(lists[i], lists[i + 1]);
                }

                mergedLists.Add(mergedList);
                i += 2;
            }

            lists = mergedLists.ToArray();
        }

        return lists[0];
    }

    private ListNode MergeLists(ListNode list1, ListNode list2) {

        var dummy = new ListNode();
        var tail = dummy;

        while (list1 != null && list2 != null) {
            if (list1.val <= list2.val) {
                tail.next = list1;
                list1 = list1.next;
                tail = tail.next;
            }
            else {
                tail.next = list2;
                list2 = list2.next;
                tail = tail.next;
            }
        }

        tail.next = list1 ?? list2;

        return dummy.next;
    }
}
