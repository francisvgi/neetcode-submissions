public class Solution {
    public bool IsAnagram(string s, string t) {
        Dictionary<char, int> dictionaryS = s.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        Dictionary<char, int> dictionaryT = t.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());

        if (dictionaryS.Count != dictionaryT.Count)
            return false;

        foreach (var comparer in dictionaryS)
        {
            if (!dictionaryT.ContainsKey(comparer.Key) || comparer.Value != dictionaryT[comparer.Key])
                return false;
        }
        return true;
    }
}
