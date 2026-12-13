namespace Safarni.Core.Algorithms;

public static class MergeSort
{
    /// <summary>Stable top-down merge sort, returns a new list. Time O(n log n), space O(n).</summary>
    public static List<T> Sort<T>(IReadOnlyList<T> items, Comparison<T> compare)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));
        if (compare == null) throw new ArgumentNullException(nameof(compare));
        var arr = items.ToArray();
        if (arr.Length < 2) return arr.ToList();
        var tmp = new T[arr.Length];
        Sort(arr, tmp, 0, arr.Length - 1, compare);
        return arr.ToList();
    }

    private static void Sort<T>(T[] a, T[] tmp, int lo, int hi, Comparison<T> cmp)
    {
        if (lo >= hi) return;
        int mid = lo + (hi - lo) / 2;
        Sort(a, tmp, lo, mid, cmp);
        Sort(a, tmp, mid + 1, hi, cmp);
        int i = lo, j = mid + 1, k = lo;
        while (i <= mid && j <= hi)
            tmp[k++] = cmp(a[i], a[j]) <= 0 ? a[i++] : a[j++];   // <= keeps it stable
        while (i <= mid) tmp[k++] = a[i++];
        while (j <= hi) tmp[k++] = a[j++];
        for (k = lo; k <= hi; k++) a[k] = tmp[k];
    }
}
