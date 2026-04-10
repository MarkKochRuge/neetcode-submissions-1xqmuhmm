public class Solution {
    public bool hasDuplicate(int[] nums) {
        return nums.Count()>nums.ToHashSet().Count();
    }
}