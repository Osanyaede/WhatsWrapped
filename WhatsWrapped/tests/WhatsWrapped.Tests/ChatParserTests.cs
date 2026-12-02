using WhatsWrapped.Parsing;

namespace WhatsWrapped.Tests;

public class ChatParserTests
{
    public static TheoryData<ChatFormat, string, DateTime> SingleLineCases => new()
    {
        {ChatFormats.Android, "24/11/2026, 00:50 - April: Hello there", new DateTime(2026, 11, 24, 0, 50, 0) },
        {ChatFormats.IOS, "[24/11/2026, 00:50:33] April: Hello there", new DateTime(2026, 11, 24, 0, 50, 33)}
    };

    public static TheoryData<ChatFormat, string[]> MultiLineCases => new()
    {
        {ChatFormats.Android, 
            new []{"24/11/2026, 00:50 - April: First line",
            "still the same message",
            "24/11/2026, 00:51 - Elijah: A separate message"} },
        
        {ChatFormats.IOS, 
            new []{"[24/11/2026, 00:50:33] April: First line",
            "still the same message",
            "[24/11/2026, 00:51:33] Elijah: A separate message"}}
    };

    public static TheoryData<ChatFormat, string[]> SystemLineCases => new()
    {
        {ChatFormats.Android, 
            new []{
                "24/11/2026, 00:50 - April: First line",
                "24/11/2026, 00:51 - Elijah joined the chat",
                "24/11/2026, 00:51 - Elijah: Hi everyone"
            }
        },
        
        {ChatFormats.IOS, 
            new []{
                "[24/11/2026, 00:50:33] April: First line",
                "[24/11/2026, 00:51:33] Elijah joined the chat",
                "[24/11/2026, 00:51:33] Elijah: Hi everyone"
            }
        }

    };

    [Theory]
    [MemberData(nameof(SingleLineCases))]
    public void Parse_a_single_line(ChatFormat format, string line, DateTime expectedTimestamp)
    {
        var parser = new ChatParser(format); // arrange
        
        // act
        var message = parser.Parse(new[] { line }).ToList();
        
        // assert
        var m = Assert.Single(message);
        Assert.Equal(expectedTimestamp, m.Timestamp);
        Assert.Equal("Hello there", m.Text);
        Assert.Equal("April", m.Sender);
    }

    [Theory]
    [MemberData(nameof(MultiLineCases))]
    public void Joins_continuation_lines(ChatFormat format, string[] lines)
    {
        var parser = new ChatParser(format); // arrange

        var messages = parser.Parse(lines).ToList(); // act
        
        // we are expecting two messages since the middle one is a continuation of the first
        Assert.Equal(2, messages.Count);
        
        Assert.Equal("First line\nstill the same message", messages[0].Text);
        Assert.Equal("A separate message", messages[1].Text);
    }
    
    [Theory]
    [MemberData(nameof(SystemLineCases))]
    public void Ignore_system_lines(ChatFormat format, string[] lines)
    {
        var parser = new ChatParser(format);

        var messages = parser.Parse(lines).ToList();
        
        Assert.Equal(2, messages.Count);
        Assert.Equal("First line", messages[0].Text);
        Assert.Equal("Hi everyone", messages[1].Text);
    }
}
