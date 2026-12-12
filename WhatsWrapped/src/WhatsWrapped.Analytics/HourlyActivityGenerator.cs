using WhatsWrapped.Core.Abstractions;
using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Analytics;

public class HourlyActivityGenerator : IStatGenerator<IReadOnlyList<int>>
{
    public IReadOnlyList<int> Generate(Conversation conversation)
    {
        var buckets = new int[24]; // 24 counters, starting at 0

        foreach (var message in conversation.Messages)
        {
            int bucket = message.Timestamp.Hour;
            buckets[bucket]++;
        }

        return buckets;
    }
}