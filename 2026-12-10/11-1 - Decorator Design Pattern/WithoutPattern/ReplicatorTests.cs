namespace DecoratorDemo.WithoutPattern;

public class EarlGrey
{
    public virtual string Make() => "Tea, Earl Grey";
}

// Each extra option is a subclass, so each combination is fixed at compile time.
public class HotTea : EarlGrey
{
    public override string Make() => base.Make() + ", hot";
}

public class TeaWithBlueMilk : EarlGrey
{
    public override string Make() => base.Make() + ", with blue milk";
}

public class ReplicatorTests
{
    [Fact]
    public void Plain_Earl_Grey_still_works() =>
        Assert.Equal("Tea, Earl Grey", new EarlGrey().Make());

    [Fact]
    public void Hot_tea_works() =>
        Assert.Equal("Tea, Earl Grey, hot", new HotTea().Make());

    [Fact]
    public void Tea_with_blue_milk_works() =>
        Assert.Equal("Tea, Earl Grey, with blue milk", new TeaWithBlueMilk().Make());

    [Fact]
    public void Hot_tea_with_blue_milk()
    {
        // The new order must be hot AND include blue milk.
        EarlGrey order = new HotTea();

        // RED: a class has one base class, so we can pick hot OR blue milk.
        // Combining them needs a new HotTeaWithBlueMilk, and so on for every combination.
        Assert.Equal("Tea, Earl Grey, hot, with blue milk", order.Make());
    }
}
