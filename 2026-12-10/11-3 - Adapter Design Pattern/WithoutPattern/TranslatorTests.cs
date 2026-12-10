namespace AdapterDemo.WithoutPattern;

// Foreign "APIs" from other civilisations that we cannot change.
public class AstromechDroid(string beeps)
{
    public string Beep() => beeps;
}

public class KlingonCommunicator(string words)
{
    public string Bellow() => words;
}

// The viewscreen talks to each foreign API directly and knows each one's phrasebook.
public class Viewscreen(object caller)
{
    public string Message => caller switch
    {
        AstromechDroid droid => droid.Beep() switch
        {
            "bweep" => "Yes",
            "bwoop" => "No",
            "bweep-bwoop-whistle" => "Help me, Obi-Wan Kenobi. You're my only hope.",
            _ => "[untranslatable beeping]",
        },
        _ => "[unknown signal]",
    };
}

public class TranslatorTests
{
    [Theory]
    [InlineData("bweep", "Yes")]
    [InlineData("bweep-bwoop-whistle", "Help me, Obi-Wan Kenobi. You're my only hope.")]
    [InlineData("bwoop", "No")]
    [InlineData("vrrrt-zzzt", "[untranslatable beeping]")]
    public void Viewscreen_shows_federation_standard(string beeps, string expected) =>
        Assert.Equal(expected, new Viewscreen(new AstromechDroid(beeps)).Message);

    [Theory]
    [InlineData("nuqneH", "What do you want?")]
    [InlineData("Qapla'!", "Success!")]
    public void Klingon_hail_shows_federation_standard(string words, string expected)
    {
        var viewscreen = new Viewscreen(new KlingonCommunicator(words));

        // RED: the bridge UI has a branch and a phrasebook for every species it knows.
        // A Klingon hail means editing Viewscreen again, and so does every species after that.
        Assert.Equal(expected, viewscreen.Message);
    }
}
