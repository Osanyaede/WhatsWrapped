using System.Text.RegularExpressions;

namespace WhatsWrapped.Parsing;

public sealed record ChatFormat(Regex LinePattern, // only a complete message has this: timestamp + sender + text
    Regex TimestampPrefix, // only the stary of a system message
    string TimestampFormat);