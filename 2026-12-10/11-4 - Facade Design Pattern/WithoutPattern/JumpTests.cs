namespace FacadeDemo.WithoutPattern;

public class Shields(List<string> events)
{
    public void Raise() => events.Add("raise shields");
}

public class Navigation(List<string> events)
{
    public void PlotCourse() => events.Add("plot course");
}

public class Engines(List<string> events)
{
    public void Jump() => events.Add("jump");
}

public class EnterpriseBridge(Shields shields, Navigation navigation, Engines engines)
{
    public void Engage()
    {
        shields.Raise();
        navigation.PlotCourse();
        engines.Jump();
    }
}

public class FalconCockpit(Shields shields, Engines engines)
{
    // The copied cockpit protocol accidentally left out navigation.
    public void PunchIt()
    {
        shields.Raise();
        engines.Jump();
    }
}

public class JumpTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Every_ship_raises_shields_then_plots_course_then_jumps(bool falcon)
    {
        var events = new List<string>();
        var shields = new Shields(events);
        var navigation = new Navigation(events);
        var engines = new Engines(events);

        if (falcon)
            new FalconCockpit(shields, engines).PunchIt();
        else
            new EnterpriseBridge(shields, navigation, engines).Engage();

        // RED for the Falcon: each cockpit must remember the entire protocol.
        Assert.Equal(new[] { "raise shields", "plot course", "jump" }, events);
    }
}
