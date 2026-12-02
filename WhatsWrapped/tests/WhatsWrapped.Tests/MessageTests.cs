using WhatsWrapped.Core.Models;

namespace WhatsWrapped.Tests;

public class MessageTests
{
    [Fact]
    public void Messages_with_the_same_values_are_equal()
    {
        var a = new Message(new DateTime(2026, 1, 1, 9, 30, 0), "April", "hi");
        var b = new Message(new DateTime(2026, 1, 1, 9, 30, 0), "April", "hi");

        Assert.Equal(a, b);
    }
}