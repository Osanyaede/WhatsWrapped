using WhatsWrapped.Core.Abstractions;
using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Analytics;

public class CommonSenderOwnerResolver : IOwnerResolver
{
    public string? Resolve(IReadOnlyList<Conversation> conversations)
    {
        if (conversations.Count == 0) return null;

        var common = DistinctSenders(conversations[0]);
        
        for (int j = 1; j < conversations.Count; j++)
        {
            common.IntersectWith(DistinctSenders(conversations[j]));
        }

        if (common.Count == 1) return common.First();

        return null;
    }

    private static HashSet<string> DistinctSenders(Conversation conversation)
    {
        var senders = new HashSet<string>();
        foreach (var message in conversation.Messages)
        {
            senders.Add(message.Sender); // adds senders and ignores duplicates
        }

        return senders;
    }
}