namespace TemplateMethodDemo.WithoutPattern;

public class PicardLog
{
    public string Write(string entry)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entry);
        entry = entry.Trim();
        return $"Captain's log: {entry}";
    }
}

public class YodaHolocron
{
    public string Write(string entry)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entry);
        // There is no try.
        return $"Holocron: {entry.Replace("try", "do")}. Hmmm.";
    }
}

public class LogTests
{
    [Fact]
    public void Picard_log_trims_the_entry() =>
        Assert.Equal("Captain's log: Tea, Earl Grey, hot.", new PicardLog().Write(" Tea, Earl Grey, hot. "));

    [Fact]
    public void Yoda_holocron_trims_the_entry() =>
        // RED: the copied workflow forgot the shared trimming step.
        Assert.Equal("Holocron: Do or do not. Hmmm.", new YodaHolocron().Write(" Do or do not "));
}
