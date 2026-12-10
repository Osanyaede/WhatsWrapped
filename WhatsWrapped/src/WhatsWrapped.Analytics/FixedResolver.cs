using WhatsWrapped.Core.Abstractions;
using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Analytics;

public class FixedResolver(string? answer) : IOwnerResolver
{
    public string? Resolve(IReadOnlyList<Conversation> conversations) => answer;
}