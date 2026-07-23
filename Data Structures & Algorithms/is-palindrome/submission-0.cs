public class Solution {
    public bool IsPalindrome(string s) {
        var sanitizedString = s.Where(c => char.IsLetterOrDigit(c)).Select(c => char.ToLower(c)).ToArray();
        int length = sanitizedString.Length;
        int counter = length / 2;
        for (int i = 0; i < counter; i++)
        {
            if (sanitizedString[i] != sanitizedString[length - 1 - i])
            return false;
        }

        return true;
    }
}
