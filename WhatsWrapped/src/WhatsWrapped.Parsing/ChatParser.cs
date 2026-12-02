using System.Globalization;
using System.Text;
using WhatsWrapped.Core.Models;
using WhatsWrapped.Core.Abstractions;

namespace WhatsWrapped.Parsing;

public class ChatParser : IChatParser
{
    private readonly ChatFormat _format; // allows the class constructor to access the chat formats - also applies the rule of composition
    
    public ChatParser(ChatFormat format) // allows us to pass and pick between iOS and Android chat formatting when calling this constructor
    {
        _format = format;
    }
    
    public IEnumerable<Message> Parse(IEnumerable<string> lines)
    {
        bool hasCurrent = false; // boolean checker for whether there is a message in progress
        DateTime currentTime = default;
        var currentSender = "";
        StringBuilder currentText = new();

        foreach (var line in lines)
        {
            var match = _format.LinePattern.Match(line);

            if (match.Success) // if there is a line of message
            {
                if (hasCurrent) yield return new Message(currentTime, currentSender, currentText.ToString());

                currentTime = DateTime.ParseExact(match.Groups["timestamp"].Value, _format.TimestampFormat,
                    CultureInfo.InvariantCulture);
                currentSender = match.Groups["sender"].Value;
                currentText.Clear();
                currentText.Append(match.Groups["text"].Value);
                hasCurrent = true;
            }
            else if (_format.TimestampPrefix.IsMatch(line)) // chacks for a regex match on a system message
            {
                if (hasCurrent) yield return new Message(currentTime, currentSender, currentText.ToString());
                hasCurrent = false;
            }
            else if (hasCurrent)
            {
                currentText.Append('\n');
                currentText.Append(line);
            }
        }

        if (hasCurrent) yield return new Message(currentTime, currentSender, currentText.ToString());
    }
}
