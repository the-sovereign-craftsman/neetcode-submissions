public class Solution {
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        var adj = new List<int>[numCourses];
        for (var i = 0; i < numCourses; i++) {
            adj[i] = new List<int>();
        }

        foreach (var p in prerequisites) {
            var course = p[0];
            var pre = p[1];
            adj[course].Add(pre);
        }

        var state = new int[numCourses];

        for (var i = 0; i < numCourses; i++) {
            if (!Dfs(i, adj, state)) {
                return false;
            }
        }

        return true;
    }

    private bool Dfs(int course, List<int>[] adj, int[] state) {
        if (state[course] == 1) {
            return false;
        }

        if (state[course] == 2) {
            return true;
        }

        state[course] = 1;

        foreach (var pre in adj[course]) {
            if (!Dfs(pre, adj, state)) {
                return false;
            }
        }

        state[course] = 2;
        return true;
    }
}
