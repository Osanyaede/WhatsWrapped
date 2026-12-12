namespace WhatsWrapped.Analytics;

public static class TopNExtensions
{
    public static List<T> TopN<T>(this IEnumerable<T> source, int n, Func<T, int> score)
    {
        var heap = new PriorityQueue<T, int>(); // the lowest priority is dequeued first

        foreach (var item in source)
        {
            heap.Enqueue(item, score(item));
            if (heap.Count > n) heap.Dequeue();
        }

        var result = new List<T>();
        while (heap.Count > 0) result.Add(heap.Dequeue());
        result.Reverse();
        return result;
    }
}