namespace WhatsWrapped.Core.Models;

public sealed record Message(DateTime Timestamp, string Sender, string Text);