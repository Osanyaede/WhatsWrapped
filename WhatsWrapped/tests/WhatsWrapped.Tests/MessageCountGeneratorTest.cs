using WhatsWrapped.Analytics;
using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Tests;

public class MessageCountGeneratorTest
{
    private static Conversation ConversationWith(params string[] senders)
    {
        var messages = senders
            .Select(s => new Message(new DateTime(2026, 11, 24), s, "hi"))
            .ToList();
        return new Conversation(messages);
    }

    [Fact]
    public void Counts_messages_per_sender()
    {
        var generator = new MessageCountGenerator();

        var conversation = ConversationWith("April", "April", "April", "Elijah", "Elijah");
        
        var counts = generator.Generate(conversation);
        
        Assert.Equal(3, counts["April"]);
        Assert.Equal(2, counts["Elijah"]);
        Assert.Equal(2, counts.Count);
    }

    [Fact]
    public void Empty_conversation_gives_empty_counts()
    {
        var generator = new MessageCountGenerator();

        var conversation = ConversationWith();

        var counts = generator.Generate(conversation);
        
        Assert.Empty(counts);
    }
}