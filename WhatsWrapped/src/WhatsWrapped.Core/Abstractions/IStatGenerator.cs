using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Core.Abstractions;

public interface IStatGenerator<TResult> // this is a contract that works on one conversation at a time, and generates stats
{
    TResult Generate(Conversation conversation);
}