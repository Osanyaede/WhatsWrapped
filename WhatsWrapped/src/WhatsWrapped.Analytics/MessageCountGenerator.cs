using WhatsWrapped.Core.Abstractions;
using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Analytics;

public class MessageCountGenerator : IStatGenerator<IReadOnlyDictionary<string, int>>
{
    public IReadOnlyDictionary<string, int> Generate(Conversation conversation)
    {
        var counts = new Dictionary<string, int>();

        foreach (var message in conversation.Messages)
        {
            counts[message.Sender] = counts.GetValueOrDefault(message.Sender) + 1;
        }

        return counts;
    }
}