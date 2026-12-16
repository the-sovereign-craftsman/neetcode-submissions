public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        var highestStack = new Stack<(int temp, int i)>();
        var results = new int[temperatures.Length];

        for (var i = temperatures.Length - 1; i >= 0; i--) {
            while (highestStack.Count > 0 && highestStack.Peek().temp <= temperatures[i]) {
                highestStack.Pop();
            }

            results[i] = highestStack.Count == 0 ? 0 : highestStack.Peek().i - i;

            highestStack.Push((temperatures[i], i));
        }

        return results;
    }
}
