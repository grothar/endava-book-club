namespace AdapterDemo.WithPattern;

// Foreign "APIs" from other civilisations that we cannot change.
public class AstromechDroid(string beeps)
{
    public string Beep() => beeps;
}

public class KlingonCommunicator(string words)
{
    public string Bellow() => words;
}

// Our contract. The viewscreen knows nothing else.
public interface IHailingFrequency
{
    string Receive();
}

public class AstromechAdapter(AstromechDroid droid) : IHailingFrequency
{
    private static readonly Dictionary<string, string> Phrasebook = new()
    {
        ["bweep"] = "Yes",
        ["bwoop"] = "No",
        ["bweep-bwoop-whistle"] = "Help me, Obi-Wan Kenobi. You're my only hope.",
    };

    public string Receive() =>
        Phrasebook.GetValueOrDefault(droid.Beep(), "[untranslatable beeping]");
}

// A new species is a new adapter class; Viewscreen is not touched.
public class KlingonAdapter(KlingonCommunicator communicator) : IHailingFrequency
{
    private static readonly Dictionary<string, string> Phrasebook = new()
    {
        ["nuqneH"] = "What do you want?",
        ["Qapla'!"] = "Success!",
    };

    public string Receive() =>
        Phrasebook.GetValueOrDefault(communicator.Bellow(), "[untranslatable bellowing]");
}

public class Viewscreen(IHailingFrequency channel)
{
    public string Message => channel.Receive();
}

public class TranslatorTests
{
    [Theory]
    [InlineData("bweep", "Yes")]
    [InlineData("bweep-bwoop-whistle", "Help me, Obi-Wan Kenobi. You're my only hope.")]
    [InlineData("bwoop", "No")]
    [InlineData("vrrrt-zzzt", "[untranslatable beeping]")]
    public void Viewscreen_shows_federation_standard(string beeps, string expected) =>
        Assert.Equal(expected, new Viewscreen(new AstromechAdapter(new AstromechDroid(beeps))).Message);

    [Theory]
    [InlineData("nuqneH", "What do you want?")]
    [InlineData("Qapla'!", "Success!")]
    public void Klingon_hail_shows_federation_standard(string words, string expected)
    {
        var viewscreen = new Viewscreen(new KlingonAdapter(new KlingonCommunicator(words)));

        Assert.Equal(expected, viewscreen.Message);
    }

    [Fact]
    public void Viewscreen_can_use_a_native_starfleet_channel_too() =>
        Assert.Equal("This is Captain Picard.", new Viewscreen(new StarfleetChannel()).Message);

    private class StarfleetChannel : IHailingFrequency
    {
        public string Receive() => "This is Captain Picard.";
    }
}
