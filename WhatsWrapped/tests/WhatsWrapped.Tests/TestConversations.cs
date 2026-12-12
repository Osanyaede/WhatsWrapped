using WhatsWrapped.Core.Models;
namespace WhatsWrapped.Tests;

internal static class TestConversations
{
    internal static Conversation ConversationWith(params string[] senders)
    {
        var messages = senders
            .Select(s => new Message(new DateTime(2026, 11, 24), s, "hi"))
            .ToList();
        return new Conversation(messages);
    }

    public static Conversation ConversationAt(params DateTime[] times)
    {
        var messages = times
            .Select(t => new Message(t, "April", "hi"))
            .ToList();
        return new Conversation(messages);
    }
}