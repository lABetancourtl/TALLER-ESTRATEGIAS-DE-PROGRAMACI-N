using System;

class SmallerElementsCount
{
    // es el número de elementos a la derecha  que son menores 
    public static int[] CountSmallerElements(int[] nums)
    {
        if (nums == null) return null;
        int n = nums.Length;
        int[] counts = new int[n];
        int[] indices = new int[n];
        for (int i = 0; i < n; i++) indices[i] = i;

        MergeSort(nums, indices, 0, n - 1, counts);
        return counts;
    }

    private static void MergeSort(int[] nums, int[] indices, int left, int right, int[] counts)
    {
        if (left >= right) return;

        int mid = (left + right) / 2;
        MergeSort(nums, indices, left, mid, counts);
        MergeSort(nums, indices, mid + 1, right, counts);
        Merge(nums, indices, left, mid, right, counts);
    }


    private static void Merge(int[] nums, int[] indices, int left, int mid, int right, int[] counts)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;
        int[] leftIdx = new int[n1];
        int[] rightIdx = new int[n2];

        for (int i = 0; i < n1; i++) leftIdx[i] = indices[left + i];
        for (int j = 0; j < n2; j++) rightIdx[j] = indices[mid + 1 + j];

        int i1 = 0, j1 = 0, k = left;
        int rightCount = 0; 

        while (i1 < n1 && j1 < n2)
        {
            if (nums[leftIdx[i1]] <= nums[rightIdx[j1]])
            {
                // Los elementos del subarreglo derecho que ya se colocaron son menores que leftIdx[i1]
                counts[leftIdx[i1]] += rightCount;
                indices[k++] = leftIdx[i1++];
            }
            else
            {
                // rightIdx[j1] es menor que leftIdx[i1], se coloca primero y aumenta rightCount
                rightCount++;
                indices[k++] = rightIdx[j1++];
            }
        }

        while (i1 < n1)
        {
            counts[leftIdx[i1]] += rightCount;
            indices[k++] = leftIdx[i1++];
        }

        while (j1 < n2)
        {
            indices[k++] = rightIdx[j1++];
        }
    }

}
         

