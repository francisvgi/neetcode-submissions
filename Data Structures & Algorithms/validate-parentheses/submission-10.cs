public class Solution {
    public bool IsValid(string s) {
        var stack = new Stack<char>();

        var brackets = new Dictionary<char, char>
        {
            { ')', '(' },
            { '}', '{' },
            { ']', '[' }
        };

        foreach (char c in s)
        {
            if (brackets.ContainsValue(c)) 
            {
                stack.Push(c);
            }
            else if (stack.Count > 0 && brackets.ContainsKey(c) && stack.Peek() == brackets[c]) {
                stack.Pop();
            }
            else if (brackets.ContainsKey(c)) 
            {
                if (stack.Count == 0 || stack.Peek() != brackets[c])
                return false;
            } 
        }

        return stack.Count == 0;
    }
}
