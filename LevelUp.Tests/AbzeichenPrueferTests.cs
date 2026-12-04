public class AbzeichenPrueferTests
{
    [Fact]
    public void AktivitaetAb120MinutenVergibtMarathon()
    {
        List<Aktivitaet> aktivitaeten = new List<Aktivitaet>
        {
            new Aktivitaet { Hobby = "Laufen", Minuten = 120 }
        };

        List<string> abzeichen = AbzeichenPruefer.PruefeAbzeichen(aktivitaeten, 0);

        Assert.Contains("Marathon", abzeichen);
    }

    [Fact]
    public void DreiVerschiedeneHobbysVergibtAllrounder()
    {
        List<Aktivitaet> aktivitaeten = new List<Aktivitaet>
        {
            new Aktivitaet { Hobby = "Laufen" },
            new Aktivitaet { Hobby = "Lesen" },
            new Aktivitaet { Hobby = "Malen" }
        };

        List<string> abzeichen = AbzeichenPruefer.PruefeAbzeichen(aktivitaeten, 0);

        Assert.Contains("Allrounder", abzeichen);
    }

    [Fact]
    public void FuenfAktivitaetenVergibtFleissig()
    {
        List<Aktivitaet> aktivitaeten = new List<Aktivitaet>
        {
            new Aktivitaet(),
            new Aktivitaet(),
            new Aktivitaet(),
            new Aktivitaet(),
            new Aktivitaet()
        };

        List<string> abzeichen = AbzeichenPruefer.PruefeAbzeichen(aktivitaeten, 0);

        Assert.Contains("Fleißig", abzeichen);
    }

    [Fact]
    public void TausendXpVergibtXpMeister()
    {
        List<string> abzeichen = AbzeichenPruefer.PruefeAbzeichen(new List<Aktivitaet>(), 1000);

        Assert.Contains("XP-Meister", abzeichen);
    }
}
