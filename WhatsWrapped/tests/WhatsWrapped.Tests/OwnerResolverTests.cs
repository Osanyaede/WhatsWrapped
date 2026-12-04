using WhatsWrapped.Analytics;
using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Tests;

public class OwnerResolverTests
{
    private static Conversation ConversationWith(params string[] senders)
    {
        var messages = senders
            .Select(s => new Message(new DateTime(2026, 11, 24), s, "hi"))
            .ToList();
        return new Conversation(messages);
    }

    [Fact]
    public void Finds_the_sender_present_in_every_conversation()
    {
        var resolver = new CommonSenderOwnerResolver();
        var conversations = new[]
        {
            ConversationWith("April", "Elijah"),
            ConversationWith("April", "Philemon")
        };
        var owner = resolver.Resolve(conversations);
    }
}