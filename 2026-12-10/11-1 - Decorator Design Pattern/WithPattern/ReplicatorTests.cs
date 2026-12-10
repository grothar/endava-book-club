namespace DecoratorDemo.WithPattern;

public interface IReplicator
{
    string Make();
}

public class EarlGrey : IReplicator
{
    public string Make() => "Tea, Earl Grey";
}

// Each extra option wraps any IReplicator, so options combine at runtime.
public class Hot(IReplicator inner) : IReplicator
{
    public string Make() => inner.Make() + ", hot";
}

public class WithMilk(IReplicator inner) : IReplicator
{
    public string Make() => inner.Make() + ", with blue milk";
}

public class Shaken(IReplicator inner) : IReplicator
{
    public string Make() => inner.Make() + ", shaken";
}

public class ReplicatorTests
{
    [Fact]
    public void Plain_Earl_Grey_still_works() =>
        Assert.Equal("Tea, Earl Grey", new EarlGrey().Make());

    [Fact]
    public void Hot_tea_works() =>
        Assert.Equal("Tea, Earl Grey, hot", new Hot(new EarlGrey()).Make());

    [Fact]
    public void Tea_with_blue_milk_works() =>
        Assert.Equal("Tea, Earl Grey, with blue milk", new WithMilk(new EarlGrey()).Make());

    [Fact]
    public void Hot_tea_with_blue_milk()
    {
        IReplicator order = new WithMilk(new Hot(new EarlGrey()));

        Assert.Equal("Tea, Earl Grey, hot, with blue milk", order.Make());
    }

    [Fact]
    public void A_third_option_needs_no_combination_classes()
    {
        IReplicator order = new Shaken(new WithMilk(new Hot(new EarlGrey())));

        Assert.Equal("Tea, Earl Grey, hot, with blue milk, shaken", order.Make());
    }
}
