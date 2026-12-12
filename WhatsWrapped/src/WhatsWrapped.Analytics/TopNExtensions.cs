namespace WhatsWrapped.Analytics;

public static class TopNExtensions
{
    public static List<T> TopN<T>(this IEnumerable<T> source, int n, Func<T, int> score)
    {
        var heap = new PriorityQueue<T, int>(); // the lowest priority is dequeued first

        foreach (var item in source)
        {
            heap.Enqueue(item, score(item)); // each item is enqueued in priority order of score(item) usually in descending order or best first
            if (heap.Count > n) heap.Dequeue(); // it stops and dequeues the last item if the heap size is now greater than the requested n
        }

        var result = new List<T>(); // a storage pocket
        while (heap.Count > 0) result.Add(heap.Dequeue()); //dequeue each item and add it to list, this now reverses the order
        result.Reverse(); // the order is now restored using .Reverse()
        return result;
    }
}