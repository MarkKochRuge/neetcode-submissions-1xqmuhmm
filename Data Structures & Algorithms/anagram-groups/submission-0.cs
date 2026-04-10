public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var result = new Dictionary<string, List<string>>();
        foreach (var s in strs) 
        {
            char[] chararray = s.ToCharArray();
            Array.Sort(chararray);
            string sorted = new string(chararray);
            if (!result.ContainsKey(sorted)) {
                result[sorted] = new List<string>();
            }
            result[sorted].Add(s);
        }
        return result.Values.ToList<List<string>>();
    }
}
