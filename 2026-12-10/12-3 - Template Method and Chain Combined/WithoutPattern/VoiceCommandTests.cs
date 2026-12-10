namespace CombinedDemo.WithoutPattern;

public class WarpHandler
{
    public string Handle(string command)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(command);
        var normalized = command.Trim().ToLowerInvariant();
        if (normalized == "engage")
            return "Engaging warp drive.";
        return new HyperdriveHandler().Handle(command);
    }
}

public class HyperdriveHandler
{
    public string Handle(string command)
    {
        // The second handler copied the protocol but forgot normalization.
        if (command == "punch it")
            return "Jumping to hyperspace!";
        throw new NotSupportedException($"Unknown command '{command}'.");
    }
}

public class VoiceCommandTests
{
    [Theory]
    [InlineData(" ENGAGE ", "Engaging warp drive.")]
    [InlineData(" PUNCH IT ", "Jumping to hyperspace!")]
    public void All_handlers_accept_normalized_commands(string command, string expected) =>
        // RED for PUNCH IT: every handler implements its own version of the common workflow.
        Assert.Equal(expected, new WarpHandler().Handle(command));
}
