public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false;

        Dictionary<char, int> characterCount = new Dictionary<char, int>();

        foreach (char c in s)
        {
            if (characterCount.ContainsKey(c))
            {
                characterCount[c]++;
            }
            else
            {
                characterCount[c] = 1;
            }
        }

        foreach (char c in t)
        {
            if (characterCount.ContainsKey(c))
            {
                characterCount[c] -= 1;
                if (characterCount[c] < 0)
                    return false;
            }
            else
            {
                return false;
            }
        }

        return true;
    }
}
