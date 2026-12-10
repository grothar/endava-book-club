namespace CompositeDemo.WithPattern;

public interface IFleetUnit
{
    int TotalFirepower();
}

public record Starship(string Name, int Firepower) : IFleetUnit
{
    public int TotalFirepower() => Firepower;
}

public class Fleet(params IFleetUnit[] units) : IFleetUnit
{
    public int TotalFirepower() => units.Sum(unit => unit.TotalFirepower());
}

public class FleetTests
{
    [Fact]
    public void Flat_fleet_firepower_is_correct() =>
        Assert.Equal(10, new Fleet(new Starship("X-wing", 10)).TotalFirepower());

    [Fact]
    public void Nested_fleets_count_too()
    {
        IFleetUnit alliedArmada = new Fleet(
            new Starship("X-wing", 10),
            new Fleet(new Starship("USS Enterprise", 20)));

        Assert.Equal(30, alliedArmada.TotalFirepower());
    }

    [Fact]
    public void Same_operation_works_for_a_single_ship_or_a_whole_armada()
    {
        IFleetUnit falcon = new Starship("Millennium Falcon", 7);
        IFleetUnit armada = new Fleet(new Fleet(new Fleet(falcon)), new Fleet());

        Assert.Equal(falcon.TotalFirepower(), armada.TotalFirepower());
    }
}
