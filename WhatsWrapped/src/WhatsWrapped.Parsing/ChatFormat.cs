using System.Text.RegularExpressions;

namespace WhatsWrapped.Parsing;

public sealed record ChatFormat(Regex LinePattern, string TimestampFormat);