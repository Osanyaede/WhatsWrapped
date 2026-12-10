using WhatsWrapped.Core.Abstractions;
using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Analytics;

public class CommonSenderOwnerResolver : IOwnerResolver
{
    public string? Resolve(IReadOnlyList<Conversation> conversations)  // Resolves the owner of an export from multiple export
    {
        if (conversations.Count == 0) return null;

        var common = conversations[0].DistinctSenders(); // returns the sender from the first export

        for (int j = 1; j < conversations.Count; j++) // iterate through the remaining senders and compare and add any common sender
        {
            common.IntersectWith(conversations[j].DistinctSenders());
        }

        if (common.Count == 1) return common.First();

        return null;
    }
}