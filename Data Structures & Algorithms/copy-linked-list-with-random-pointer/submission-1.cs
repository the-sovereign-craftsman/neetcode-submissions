/*
// Definition for a Node.
public class Node {
    public int val;
    public Node next;
    public Node random;
    
    public Node(int _val) {
        val = _val;
        next = null;
        random = null;
    }
}
*/

using System.Runtime.CompilerServices;

public class Solution {
    public Node copyRandomList(Node head) {
        //we need a dictionary of original to copy for every node
        //then we take the copy and assign its next and randoms to the copy by looking up the original in the dictionary

        if (head == null) {
            return null;
        }

        var cache = new Dictionary<Node, Node>();
        var curr = head;

        while (curr != null) {
            var node = new Node(curr.val);
            cache.Add(curr, node);

            curr = curr.next;
        }

        foreach (var item in cache) {
            var currNode = item.Value;
            if (item.Key.next != null) {
                var next = cache.GetValueOrDefault(item.Key.next);
                currNode.next = next;
            }

            if (item.Key.random != null) {
                var random = cache.GetValueOrDefault(item.Key.random);
                currNode.random = random;
            }
            
        }

        return cache[head];
    }
}
