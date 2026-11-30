/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> neighbors;

    public Node() {
        val = 0;
        neighbors = new List<Node>();
    }

    public Node(int _val) {
        val = _val;
        neighbors = new List<Node>();
    }

    public Node(int _val, List<Node> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
}
*/

public class Solution {
    private Dictionary<Node, Node> _clones = new Dictionary<Node, Node>();
    public Node CloneGraph(Node node) {
        if (node == null) {
            return node;
        }

        if (_clones.ContainsKey(node)) {
            return _clones[node];
        }

        var copy = new Node(node.val);

        _clones[node] = copy;

        foreach (var neighbor in node.neighbors) {
            copy.neighbors.Add(CloneGraph(neighbor));
        }

        return copy;
    }
}
