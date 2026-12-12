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

    [Fact]
    public void TopN_returns_highest_scores_first()
    {
        var counts = new Dictionary<string, int>{
            ["April"] = 3, ["Elijah"] = 2, ["Ada"] = 9, ["Tunde"] = 1};
        var top = counts.TopN(2, pair => pair.Value);
        
        Assert.Equal(new[] {"Ada", "April"}, top.Select(pair => pair.Key));
    }

    [Fact]
    public void Returns_everything_best_first_when_n_exceeds_the_count()
    {
        var counts = new Dictionary<string, int>
        {
            ["April"] = 3, ["Elijah"] = 2, ["Ada"] = 9, ["Tunde"] = 1
        };

        var top = counts.TopN(10, pair => pair.Value);

        Assert.Equal(new[] { "Ada", "April", "Elijah", "Tunde" }, top.Select(pair => pair.Key));

    }
    
    [Fact]
    public void Returns_empty_list_when_n_is_zero()
    {
        var counts = new Dictionary<string, int>
        {
            ["April"] = 3, ["Elijah"] = 2, ["Ada"] = 9, ["Tunde"] = 1
        }; 
        
        var top = counts.TopN(0, pair => pair.Value);
        
        Assert.Empty(top.Select(pair => pair.Key));
    }
}