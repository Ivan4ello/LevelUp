using Xunit;
public class XpRechnerTests
{
    [Fact]
    public void ZehnMinutenGeben100Xp()
    {
        int ergebnis = XpRechner.BerechneXp(10);
        Assert.Equal(100, ergebnis);
    }

    [Fact]
    public void NullMinutenGeben0Xp()
    {
       Assert.Equal(0, XpRechner.BerechneXp(0));
    }

    [Fact]
    public void SechzigMinutenGeben600Xp()
    {
        Assert.Equal(600, XpRechner.BerechneXp(60));
    }

    [Fact]
    public void Bei500XpBeginntLevel2()
    {
        Assert.Equal(2, XpRechner.BerechneLevel(500));
    }

    [Fact]
    public void Bei499XpBeginntLevel1()
    {
        Assert.Equal(1, XpRechner.BerechneLevel(499));
    }

    [Fact]
    public void Bei1000XpBeginntLevel3()
    {
        Assert.Equal(3, XpRechner.BerechneLevel(1000));
    }
}