using WhatsWrapped.Analytics;
using WhatsWrapped.Core.Models;
using WhatsWrapped.Core.Abstractions;

namespace WhatsWrapped.Tests;

public class OwnerResolverTests
{
    private static Conversation ConversationWith(params string[] senders)
    {
        var messages = senders
            .Select(s => new Message(new DateTime(2026, 11, 24), s, "hi"))
            .ToList();
        return new Conversation(messages);
    }

    [Fact]
    public void Finds_the_sender_present_in_every_conversation()
    {
        var resolver = new CommonSenderOwnerResolver();
        var conversations = new[]
        {
            ConversationWith("April", "Elijah"),
            ConversationWith("April", "Philemon")
        };
        var owner = resolver.Resolve(conversations);
        Assert.Equal("April", owner);
    }

    [Fact]
    public void Returns_null_when_more_than_one_sender_is_common()
    {
        var resolver = new CommonSenderOwnerResolver();
        var conversations = new[]
        {
            ConversationWith("April", "Elijah"),
            ConversationWith("April", "Elijah", "Philemon"),
        };

        Assert.Null(resolver.Resolve(conversations));
    }

    [Fact]
    public void Picks_the_sender_not_in_the_title()
    {
        var resolver = new FileNameOwnerResolver();

        var conversation = ConversationWith("April", "Elijah")
            with
            {
                Title = "WhatsApp chat with Elijah"
            };

        var owner = resolver.Resolve(new[] { conversation });

        Assert.Equal("April", owner);
    }

    [Fact]
    public void Returns_null_when_both_names_are_in_the_title()
    {
        var resolver = new FileNameOwnerResolver();

        var conversation = ConversationWith("April", "Elijah")
            with
            {
                Title = "April and Elijah"
            };

        var owner = resolver.Resolve(new[] { conversation });

        Assert.Null(owner);
    }

    [Fact]
    public void Returns_null_when_there_are_no_senders_in_title()
    {
        var resolver = new FileNameOwnerResolver();

        var conversation = ConversationWith("April", "Elijah")
            with
            {
                Title = "Weekend plans"
            };
        
        var owner = resolver.Resolve(new[] { conversation });
        Assert.Null(owner);
    }

    [Fact]
    public void Chain_returns_the_first_answer_it_finds()
    {
        var chain = new ChainedOwnerResolver(new IOwnerResolver[]
        {
            new FixedResolver(null),
            new FixedResolver("April"),
            new FixedResolver("Elijah")
        });
        var owner = chain.Resolve(Array.Empty<Conversation>());
    
        Assert.Equal("April", owner);
    }

    [Fact]
    public void Every_fake_returns_null()
    {
        var chain = new ChainedOwnerResolver(Array.Empty<IOwnerResolver>());
        
        var conversation = ConversationWith("April", "Elijah")
            with
            {
                Title = "WhatsApp chat with Elijah"
            };
        
        var owner = chain.Resolve(new []{conversation});
        
        Assert.Null(owner);
    }

    [Fact]
    public void Chain_returns_owner()
    {
        var chain = new ChainedOwnerResolver(new IOwnerResolver[]
        {
            new CommonSenderOwnerResolver(),
            new FileNameOwnerResolver()
        });

        var conversation = ConversationWith("April", "Elijah")
            with
            {
                Title = "WhatsApp chat with Elijah"
            };
        
        var owner = chain.Resolve(new []{conversation});
        
        Assert.Equal("April", owner);
    }
}