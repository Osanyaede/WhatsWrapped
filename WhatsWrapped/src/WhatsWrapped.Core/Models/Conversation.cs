namespace WhatsWrapped.Core.Models;

// this is per exported chat, with its messages in order
// why IReadOnlyList<T>? a list the receiver can read but cannot manipulate
public sealed record Conversation(IReadOnlyList<Message> Messages, string? Title = null);