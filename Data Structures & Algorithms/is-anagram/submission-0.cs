public class Solution {
    public bool IsAnagram(string s, string t) {
        char[] chars = s.ToCharArray();
        char[] chart = t.ToCharArray();

        Array.Sort(chars);
        Array.Sort(chart);

        s = new string(chars);
        t = new string(chart);

        return s == t;
    }
}
