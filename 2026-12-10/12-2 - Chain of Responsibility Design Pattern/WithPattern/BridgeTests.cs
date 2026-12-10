namespace ChainDemo.WithPattern;

public abstract class CrewHandler
{
    private CrewHandler? next;

    public CrewHandler SetNext(CrewHandler handler) => next = handler;

    public string Handle(string report) =>
        TryHandle(report) ?? next?.Handle(report)
        ?? throw new InvalidOperationException("No officer aboard accepted the report.");

    protected abstract string? TryHandle(string report);

    protected static bool Mentions(string report, string keyword) =>
        report.Contains(keyword, StringComparison.OrdinalIgnoreCase);
}

public class PicardHandler : CrewHandler
{
    protected override string? TryHandle(string report) =>
        Mentions(report, "red alert") ? "Captain Picard" : null;
}

public class GeordiHandler : CrewHandler
{
    protected override string? TryHandle(string report) =>
        Mentions(report, "warp") ? "Engineering (Geordi)" : null;
}

public class WorfHandler : CrewHandler
{
    protected override string? TryHandle(string report) =>
        Mentions(report, "intruder") ? "Security (Worf)" : null;
}

// Data can do engineering too, but Geordi gets warp reports first when he is aboard.
public class DataHandler : CrewHandler
{
    protected override string? TryHandle(string report) =>
        Mentions(report, "sensor") || Mentions(report, "warp") ? "Ops (Data)" : null;
}

public class RikerHandler : CrewHandler
{
    protected override string? TryHandle(string report) => "Number One (Riker)";
}

public static class Bridge
{
    // The chain is assembled at runtime from whoever is aboard, in order of priority.
    public static CrewHandler Assemble(params CrewHandler[] officersAboard)
    {
        for (var i = 0; i < officersAboard.Length - 1; i++)
            officersAboard[i].SetNext(officersAboard[i + 1]);
        return officersAboard[0];
    }

    public static CrewHandler FullCrew() => Assemble(
        new PicardHandler(), new GeordiHandler(), new WorfHandler(), new DataHandler(), new RikerHandler());
}

public class BridgeTests
{
    [Theory]
    [InlineData("RED ALERT: Star Destroyer ahead, warp core offline", "Captain Picard")]
    [InlineData("Jawas stole a warp coil", "Engineering (Geordi)")]
    [InlineData("Intruder alert: a Wookiee is in the galley", "Security (Worf)")]
    [InlineData("Sensors detect a small moon. That's no moon...", "Ops (Data)")]
    [InlineData("Ewoks request shore leave", "Number One (Riker)")]
    public void Report_goes_to_the_right_officer(string report, string expected) =>
        Assert.Equal(expected, Bridge.FullCrew().Handle(report));

    [Theory]
    [InlineData("Jawas stole a warp coil", "Ops (Data)")]
    [InlineData("Intruder alert: a Wookiee is in the galley", "Number One (Riker)")]
    public void Away_mission_reports_go_to_whoever_is_still_aboard(string report, string expected)
    {
        // Geordi and Worf beamed down to Endor, so they are simply not in the chain.
        var bridge = Bridge.Assemble(new PicardHandler(), new DataHandler(), new RikerHandler());

        Assert.Equal(expected, bridge.Handle(report));
    }

    [Fact]
    public void First_matching_handler_wins()
    {
        var geordiFirst = Bridge.Assemble(new GeordiHandler(), new WorfHandler(), new RikerHandler());
        var worfFirst = Bridge.Assemble(new WorfHandler(), new GeordiHandler(), new RikerHandler());

        Assert.Equal("Engineering (Geordi)", geordiFirst.Handle("Intruder in the warp core"));
        Assert.Equal("Security (Worf)", worfFirst.Handle("Intruder in the warp core"));
    }

    [Fact]
    public void Report_nobody_aboard_accepts_is_not_silently_dropped()
    {
        // Riker went to Risa, and only Geordi stayed behind.
        var skeletonCrew = Bridge.Assemble(new GeordiHandler());

        Assert.Throws<InvalidOperationException>(() => skeletonCrew.Handle("Tribbles in the grain"));
    }
}
