//*****************************************************************************
//** 2784. Check if Array is Good                                   leetcode **
//*****************************************************************************

bool isGood(int* nums, int numsSize)
{
    int n = numsSize - 1;
    int frequency[201] = {0};
    int i;

    for (i = 0; i < numsSize; i++)
    {
        frequency[nums[i]]++;
    }

    if (frequency[n] != 2)
    {
        return false;
    }

    for (i = 1; i < n; i++)
    {
        if (frequency[i] != 1)
        {
            return false;
        }
    }

    return true;
}