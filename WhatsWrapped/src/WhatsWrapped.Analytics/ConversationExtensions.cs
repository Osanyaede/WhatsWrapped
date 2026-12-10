using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Analytics;

public static class ConversationExtensions
{
    public static HashSet<string> DistinctSenders(this Conversation conversation) // now callable as though it were a method on Conversation: conversation.DistinctSenders();
    {
        var senders = new HashSet<string>();
        foreach (var message in conversation.Messages)
        {
            senders.Add(message.Sender); // adds senders and ignores duplicates
        }

        return senders;
    }
}
