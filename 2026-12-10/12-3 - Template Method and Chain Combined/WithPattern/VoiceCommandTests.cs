namespace CombinedDemo.WithPattern;

public abstract class VoiceCommandHandler(VoiceCommandHandler? next)
{
    // Template Method owns the protocol; subclasses only supply TryExecute.
    public string Handle(string command)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(command);
        var normalized = command.Trim().ToLowerInvariant();
        return TryExecute(normalized) ?? next?.Handle(normalized)
            ?? throw new NotSupportedException($"Unknown command '{normalized}'.");
    }

    protected abstract string? TryExecute(string command);
}

public class WarpHandler(VoiceCommandHandler? next = null) : VoiceCommandHandler(next)
{
    protected override string? TryExecute(string command) =>
        command == "engage" ? "Engaging warp drive." : null;
}

public class HyperdriveHandler(VoiceCommandHandler? next = null) : VoiceCommandHandler(next)
{
    protected override string? TryExecute(string command) =>
        command == "punch it" ? "Jumping to hyperspace!" : null;
}

public class VoiceCommandTests
{
    [Theory]
    [InlineData(" ENGAGE ", "Engaging warp drive.")]
    [InlineData(" PUNCH IT ", "Jumping to hyperspace!")]
    public void All_handlers_accept_normalized_commands(string command, string expected)
    {
        var chain = new WarpHandler(new HyperdriveHandler());
        Assert.Equal(expected, chain.Handle(command));
    }

    [Fact]
    public void A_handler_used_alone_still_gets_the_shared_protocol() =>
        Assert.Equal("Jumping to hyperspace!", new HyperdriveHandler().Handle(" PUNCH IT "));

    [Fact]
    public void Unknown_command_is_reported_explicitly() =>
        Assert.Throws<NotSupportedException>(() => new WarpHandler(new HyperdriveHandler()).Handle("do a barrel roll"));

    [Fact]
    public void Empty_command_is_rejected_at_the_entrance() =>
        Assert.Throws<ArgumentException>(() => new WarpHandler(new HyperdriveHandler()).Handle(" "));
}
