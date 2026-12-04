using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Core.Abstractions;

public interface IOwnerResolver
{
    string? Resolve(IReadOnlyList<Conversation> conversations);
}