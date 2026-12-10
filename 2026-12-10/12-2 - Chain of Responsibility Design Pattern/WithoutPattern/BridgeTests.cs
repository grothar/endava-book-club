namespace ChainDemo.WithoutPattern;

public class BridgeComputer
{
    // Who has beamed down. The ship tracks it, but Route() was written for a full crew.
    public HashSet<string> AwayTeam { get; } = [];

    public string Route(string report)
    {
        if (Mentions(report, "red alert"))
            return "Captain Picard";
        if (Mentions(report, "warp"))
            return "Engineering (Geordi)";
        if (Mentions(report, "intruder"))
            return "Security (Worf)";
        if (Mentions(report, "sensor"))
            return "Ops (Data)";
        return "Number One (Riker)";
    }

    private static bool Mentions(string report, string keyword) =>
        report.Contains(keyword, StringComparison.OrdinalIgnoreCase);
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
        Assert.Equal(expected, new BridgeComputer().Route(report));

    [Theory]
    [InlineData("Jawas stole a warp coil", "Ops (Data)")]
    [InlineData("Intruder alert: a Wookiee is in the galley", "Number One (Riker)")]
    public void Away_mission_reports_go_to_whoever_is_still_aboard(string report, string expected)
    {
        var bridge = new BridgeComputer();
        bridge.AwayTeam.UnionWith(["Geordi", "Worf"]); // beamed down to Endor

        // RED: the router still sends reports to officers who are on Endor.
        // Every absence needs another hand-written "&& !AwayTeam.Contains(...)" plus its own
        // fallback, and every new officer means editing Route() again.
        Assert.Equal(expected, bridge.Route(report));
    }
}
