using WhatsWrapped.Analytics;
using static WhatsWrapped.Tests.TestConversations;

namespace WhatsWrapped.Tests;

public class HourlyActivityGeneratorTests
{
    [Fact]
    public void Counts_messages_into_hour_buckets()
    {
        var generator = new HourlyActivityGenerator();

        var conversation = ConversationAt(
            new DateTime(2026, 11, 24, 0, 10, 0),
            new DateTime(2026, 11, 24, 0, 50, 0),
            new DateTime(2026, 11, 24, 13, 5, 0),
            new DateTime(2026, 11, 25, 23, 59, 0));

        var hours = generator.Generate(conversation);
        
        Assert.Equal(24, hours.Count);
        Assert.Equal(2, hours[0]);
        Assert.Equal(1, hours[13]);
        Assert.Equal(1, hours[23]);
        Assert.Equal(4, hours.Sum());
    }

    [Fact]
    public void Empty_conversations_give_24_zero_buckets()
    {
        var generator = new HourlyActivityGenerator();

        var conversation = ConversationAt();
        
        var hours = generator.Generate(conversation);
        
        Assert.Equal(24, hours.Count);
        Assert.All(hours, count => Assert.Equal(0, count));
    }
    
    [Fact]
    public void Busiest_hour_is_the_peak()
    {
        var generator = new HourlyActivityGenerator();
        var conversation = ConversationAt(
            new DateTime(2026, 11, 24, 22, 5, 0),
            new DateTime(2026, 11, 24, 22, 30, 0),
            new DateTime(2026, 11, 24, 22, 45, 0),
            new DateTime(2026, 11, 24, 9, 0, 0));
        var hours = generator.Generate(conversation);

        var busiest = Enumerable.Range(0, 24).TopN(1, hour => hours[hour]);

        Assert.Equal(new[] {22},  busiest);
    }
}