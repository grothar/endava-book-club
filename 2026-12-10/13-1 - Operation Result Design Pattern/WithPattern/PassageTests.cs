namespace OperationResultDemo.WithPattern;

public enum BookingError
{
    NotEnoughSeats
}

public sealed class BookingResult
{
    private BookingResult(string? confirmation, BookingError? error)
    {
        Confirmation = confirmation;
        Error = error;
    }

    public bool Succeeded => Error is null;
    public string? Confirmation { get; }
    public BookingError? Error { get; }

    public static BookingResult Success(string confirmation)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(confirmation);
        return new BookingResult(confirmation, null);
    }

    public static BookingResult ShipIsFull() => new(null, BookingError.NotEnoughSeats);
}

public class FalconPassage(int freeSeats)
{
    private int _freeSeats = freeSeats;

    public BookingResult Book(int passengers)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(passengers);
        if (passengers > _freeSeats)
            return BookingResult.ShipIsFull();

        _freeSeats -= passengers;
        return BookingResult.Success($"Booked {passengers} seats on the Millennium Falcon");
    }
}

public class CantinaTerminal(FalconPassage passage)
{
    public string Book(int passengers)
    {
        var result = passage.Book(passengers);
        if (result.Succeeded)
            return result.Confirmation!;

        return result.Error switch
        {
            BookingError.NotEnoughSeats => "The Falcon is full. It's not my fault!",
            _ => throw new InvalidOperationException("Unknown booking error.")
        };
    }
}

public class PassageTests
{
    [Fact]
    public void Kirk_and_Spock_get_their_seats() =>
        Assert.Equal("Booked 2 seats on the Millennium Falcon", new CantinaTerminal(new FalconPassage(3)).Book(2));

    [Fact]
    public void Full_ship_is_a_normal_customer_message() =>
        Assert.Equal("The Falcon is full. It's not my fault!", new CantinaTerminal(new FalconPassage(0)).Book(1));

    [Fact]
    public void Failure_has_a_code_and_no_success_value()
    {
        var result = new FalconPassage(0).Book(1);
        Assert.False(result.Succeeded);
        Assert.Equal(BookingError.NotEnoughSeats, result.Error);
        Assert.Null(result.Confirmation);
    }

    [Fact]
    public void Success_has_a_value_and_no_error()
    {
        var result = new FalconPassage(2).Book(2);
        Assert.True(result.Succeeded);
        Assert.Equal("Booked 2 seats on the Millennium Falcon", result.Confirmation);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failed_booking_does_not_consume_seats()
    {
        var passage = new FalconPassage(2);
        Assert.False(passage.Book(3).Succeeded);
        Assert.True(passage.Book(2).Succeeded);
        Assert.False(passage.Book(1).Succeeded);
    }

    [Fact]
    public void Programmer_errors_still_throw() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new FalconPassage(2).Book(0));
}
