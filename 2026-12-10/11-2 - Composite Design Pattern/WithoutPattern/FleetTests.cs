namespace CompositeDemo.WithoutPattern;

public record Starship(string Name, int Firepower);

public class Fleet
{
    public List<Starship> Ships { get; } = [];
    public List<Fleet> Fleets { get; } = [];

    public int TotalFirepower() => Ships.Sum(ship => ship.Firepower);
}

public class FleetTests
{
    [Fact]
    public void Flat_fleet_firepower_is_correct()
    {
        var rogueSquadron = new Fleet();
        rogueSquadron.Ships.Add(new Starship("X-wing", 10));
        Assert.Equal(10, rogueSquadron.TotalFirepower());
    }

    [Fact]
    public void Nested_fleets_count_too()
    {
        var starfleet = new Fleet();
        starfleet.Ships.Add(new Starship("USS Enterprise", 20));
        var alliedArmada = new Fleet();
        alliedArmada.Ships.Add(new Starship("X-wing", 10));
        alliedArmada.Fleets.Add(starfleet);

        // RED: a separate collection was added, but the firepower code forgets it.
        Assert.Equal(30, alliedArmada.TotalFirepower());
    }
}
