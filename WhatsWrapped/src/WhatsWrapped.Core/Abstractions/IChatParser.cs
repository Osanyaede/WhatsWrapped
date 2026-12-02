using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Core.Abstractions;

public interface IChatParser
{
    IEnumerable<Message> Parse(IEnumerable<string> lines);
}