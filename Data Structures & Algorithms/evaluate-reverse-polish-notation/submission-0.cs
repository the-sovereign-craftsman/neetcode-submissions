public class Solution {
    public int EvalRPN(string[] tokens) {
        var myStack = new Stack<int>();

        foreach (var token in tokens) {
            int top = 0;
            int second = 0;
            switch (token) {
                case "+":
                    top = myStack.Pop();
                    second = myStack.Pop();
                    myStack.Push(second + top);
                    break;
                case "-":
                    top = myStack.Pop();
                    second = myStack.Pop();
                    myStack.Push(second - top);
                    break;
                case "*":
                    top = myStack.Pop();
                    second = myStack.Pop();
                    myStack.Push(second * top);
                    break;
                case "/":
                    top = myStack.Pop();
                    second = myStack.Pop();
                    myStack.Push(second / top);
                    break;
                default:
                    myStack.Push(int.Parse(token));
                    break;
            }
        }

        return myStack.Peek();
    }
}
