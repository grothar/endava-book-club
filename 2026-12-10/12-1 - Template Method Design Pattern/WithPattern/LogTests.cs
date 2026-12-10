namespace TemplateMethodDemo.WithPattern;

public abstract class LogWriter
{
    public string Write(string entry)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entry);
        return Format(entry.Trim());
    }

    protected abstract string Format(string entry);
}

public class PicardLog : LogWriter
{
    protected override string Format(string entry) => $"Captain's log: {entry}";
}

public class YodaHolocron : LogWriter
{
    // There is no try.
    protected override string Format(string entry) => $"Holocron: {entry.Replace("try", "do")}. Hmmm.";
}

public class LogTests
{
    [Fact]
    public void Picard_log_trims_the_entry() =>
        Assert.Equal("Captain's log: Tea, Earl Grey, hot.", new PicardLog().Write(" Tea, Earl Grey, hot. "));

    [Fact]
    public void Yoda_holocron_trims_the_entry() =>
        Assert.Equal("Holocron: Do or do not. Hmmm.", new YodaHolocron().Write(" Do or do not "));

    [Fact]
    public void Every_log_gets_the_same_validation()
    {
        LogWriter[] logs = [new PicardLog(), new YodaHolocron()];
        foreach (var log in logs)
            Assert.Throws<ArgumentException>(() => log.Write(" "));
    }

    [Fact]
    public void Log_specific_behavior_is_preserved() =>
        Assert.Equal("Holocron: Luke will do. Hmmm.", new YodaHolocron().Write("Luke will try"));
}
