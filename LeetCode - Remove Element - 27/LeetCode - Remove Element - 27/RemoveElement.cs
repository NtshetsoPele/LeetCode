namespace LeetCode___Remove_Element___27;

public static class RemoveElement
{
    public static int RemoveElementAttempt1(int[] nums, int val)
    {
        for (var i = 0; i < nums.Length - 1; i++)
        {
            if (nums[i] != val)
            {
                continue;
            }

            for (var j = i + 1; j < nums.Length; j++)
            {
                if (nums[j] == val)
                {
                    continue;
                }

                (nums[j], nums[i]) = (nums[i], nums[j]);

                break;
            }
        }

        return nums.Count((int element) => element != val);
    }

    public static int RemoveElementAttempt2(int[] nums, int val)
    {
        if (nums.Length is 1)
        {
            return nums[0] != val ? 1 : 0;
        }

        for (int i = 0, j = nums.Length - 1; i < j; i++)
        {
            if (nums[i] != val)
            {
                continue;
            }

            for (; j > i; j--)
            {
                if (nums[j] == val)
                {
                    continue;
                }

                (nums[i], nums[j]) = (nums[j], nums[i]);

                break;
            }

        }

        return nums.Count((int element) => element != val);
    }

    public static int RemoveElementAttempt3(int[] nums, int val)
    {
        if (nums.Length is 1)
        {
            return nums[0] != val ? 1 : 0;
        }

        for (int i = 0, j = nums.Length - 1; i < j; i++)
        {
            if (nums[i] != val)
            {
                continue;
            }

            for (; j > i; j--)
            {
                if (nums[j] == val)
                {
                    continue;
                }

                (nums[i], nums[j]) = (nums[j], nums[i]);

                break;
            }

        }

        var firstCountNotEqualToval = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == val)
            {
                return firstCountNotEqualToval;
            }

            firstCountNotEqualToval++;
        }

        return firstCountNotEqualToval;
    }

    public static int RemoveElementAttempt4(int[] nums, int val)
    {
        if (nums.Length is 1)
        {
            return nums[0] != val ? 1 : 0;
        }

        for (int i = 0, j = nums.Length - 1; i < j; i++)
        {
            if (nums[i] != val)
            {
                continue;
            }

            for (; j > i; j--)
            {
                if (nums[j] == val)
                {
                    continue;
                }

                (nums[i], nums[j]) = (nums[j], nums[i]);

                break;
            }

        }

        var firstCountNotEqualToval = 0;

        foreach (var num in nums)
        {
            if (num == val)
            {
                return firstCountNotEqualToval;
            }

            firstCountNotEqualToval++;
        }

        return firstCountNotEqualToval;
    }
}