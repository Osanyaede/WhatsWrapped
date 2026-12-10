using WhatsWrapped.Core.Abstractions;
using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Analytics;

public class ChainedOwnerResolver : IOwnerResolver
{
    private readonly IEnumerable<IOwnerResolver> _resolvers;
    public ChainedOwnerResolver(IEnumerable<IOwnerResolver> resolvers)
    {
        _resolvers = resolvers;
    }

    public string? Resolve(IReadOnlyList<Conversation> conversations)
    {
        foreach (var resolver in _resolvers)
        {
            var owner = resolver.Resolve(conversations);

            if (owner != null) return owner;
        }

        return null;
    }
}