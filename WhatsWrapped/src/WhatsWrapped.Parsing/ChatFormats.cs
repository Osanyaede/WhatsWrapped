using System.Text.RegularExpressions;

namespace WhatsWrapped.Parsing;

public static class ChatFormats
{
    public static readonly ChatFormat Android =
        new(new Regex(@"^(?<timestamp>\d{2}/\d{2}/\d{4}, \d{2}:\d{2}) - (?<sender>[^:]+): (?<text>.*)$"), new Regex(@"^\d{2}/\d{2}/\d{4}, \d{2}:\d{2}"), "dd/MM/yyyy, HH:mm");

    public static readonly ChatFormat IOS =
        new(new Regex(@"^\[(?<timestamp>\d{2}/\d{2}/\d{4}, \d{2}:\d{2}:\d{2})\] (?<sender>[^:]+): (?<text>.*)$"), new Regex(@"^\[\d{2}/\d{2}/\d{4}, \d{2}:\d{2}:\d{2}\]"), "dd/MM/yyyy, HH:mm:ss");
}