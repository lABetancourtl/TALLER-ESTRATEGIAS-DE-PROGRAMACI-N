using System;

namespace DivideYVenceras
{
    // Algoritmo Majority Element usando divide y venceras.
    // Devuelve el elemento mayoritario (apariciones > n/2) o -1 si no existe.
    public static class MajorityElement
    {
        public static int FindMajority(int[] arr)
        {
            if (arr == null || arr.Length == 0) return -1;
            return MajorityRec(arr, 0, arr.Length - 1);
        }

        private static int MajorityRec(int[] arr, int lo, int hi)
        {
            // Caso base: si el subarreglo tiene un solo elemento, ese es el "mayoritario".
            if (lo == hi) return arr[lo];

            int mid = (lo + hi) / 2;
            int left = MajorityRec(arr, lo, mid);
            int right = MajorityRec(arr, mid + 1, hi);

            if (left == right) return left;

            int leftCount = (left == -1) ? 0 : CountInRange(arr, left, lo, hi);
            int rightCount = (right == -1) ? 0 : CountInRange(arr, right, lo, hi);
            int len = hi - lo + 1;

            if (leftCount > len / 2) return left;
            if (rightCount > len / 2) return right;
            return -1;
        }

        private static int CountInRange(int[] arr, int candidate, int lo, int hi)
        {
            int count = 0;
            for (int i = lo; i <= hi; i++)
                if (arr[i] == candidate) count++;
            return count;
        }
    }

}