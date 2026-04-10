public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false; 
    
    var sa = s.ToCharArray();
    var ta = t.ToCharArray();

    Array.Sort(sa);
    Array.Sort(ta);

    return sa.SequenceEqual(ta);
}
}