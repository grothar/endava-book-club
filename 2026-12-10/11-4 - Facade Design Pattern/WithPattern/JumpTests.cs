namespace FacadeDemo.WithPattern;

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

public class FasterThanLightFacade(Shields shields, Navigation navigation, Engines engines)
{
    public void Jump()
    {
        shields.Raise();
        navigation.PlotCourse();
        engines.Jump();
    }
}

public class EnterpriseBridge(FasterThanLightFacade ftl)
{
    public void Engage() => ftl.Jump();
}

public class FalconCockpit(FasterThanLightFacade ftl)
{
    public void PunchIt() => ftl.Jump();
}

public class JumpTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Every_ship_raises_shields_then_plots_course_then_jumps(bool falcon)
    {
        var events = new List<string>();
        var ftl = new FasterThanLightFacade(new Shields(events), new Navigation(events), new Engines(events));

        if (falcon)
            new FalconCockpit(ftl).PunchIt();
        else
            new EnterpriseBridge(ftl).Engage();

        Assert.Equal(new[] { "raise shields", "plot course", "jump" }, events);
    }
}
