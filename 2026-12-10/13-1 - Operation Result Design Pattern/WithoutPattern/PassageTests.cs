namespace OperationResultDemo.WithoutPattern;

public class FalconPassage(int freeSeats)
{
    private int _freeSeats = freeSeats;

    public string Book(int passengers)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(passengers);
        if (passengers > _freeSeats)
            throw new InvalidOperationException("The Falcon is full. It's not my fault!");

        _freeSeats -= passengers;
        return $"Booked {passengers} seats on the Millennium Falcon";
    }
}

public class CantinaTerminal(FalconPassage passage)
{
    public string Book(int passengers) => passage.Book(passengers);
}

public class PassageTests
{
    [Fact]
    public void Kirk_and_Spock_get_their_seats() =>
        Assert.Equal("Booked 2 seats on the Millennium Falcon", new CantinaTerminal(new FalconPassage(3)).Book(2));

    [Fact]
    public void Full_ship_is_a_normal_customer_message()
    {
        var terminal = new CantinaTerminal(new FalconPassage(0));
        // RED: an expected business outcome becomes an unhandled exception.
        Assert.Equal("The Falcon is full. It's not my fault!", terminal.Book(1));
    }
}
