public class Solution {
    public int Search(int[] nums, int target) {
        int length = nums.Length;
        int left = 0;
        int right = length - 1;
        int index = -1;
        int mid = length / 2;
        while (left <= right)
        {
            if (nums[mid] == target)
                index = mid;
            if (nums[mid] < target)
                left = mid + 1;
            else
                right = mid - 1;
                
            mid = (left + right) / 2;
        }

        return index;
    }
}
