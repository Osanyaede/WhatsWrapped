using WhatsWrapped.Core.Abstractions;
using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Analytics;

public class FileNameOwnerResolver : IOwnerResolver // resolve the owner (name) of the export from the name not on the file but is included in chat
{
    public string? Resolve(IReadOnlyList<Conversation> conversations)
    {
        if (conversations.Count != 1) return null; // makes sure it is a lone export

        var conversation = conversations[0];
        if (conversation.Title is null) return null;

        var senders = conversation.DistinctSenders();
        if (senders.Count != 2) return null;
        
        var title = conversation.Title;

        var notSender = senders.Where(name => title.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        
        if (notSender.Count != 1) return null;

        if (notSender.Count == 1) return senders.Except(notSender).Single();
        
        else return null;
    }
}