public static class AbzeichenPruefer
{
    public static List<string> PruefeAbzeichen(List<Aktivitaet> aktivitaeten, int gesamtXp)
    {
        List<string> abzeichen = new List<string>();
        bool marathon = false;
        List<string> hobbys = new List<string>();

        foreach (Aktivitaet eintrag in aktivitaeten)
        {
            if (eintrag.Minuten >= 120)
            {
                marathon = true;
            }

            if (!hobbys.Contains(eintrag.Hobby))
            {
                hobbys.Add(eintrag.Hobby);
            }
        }

        if (marathon)
        {
            abzeichen.Add("Marathon");
        }

        if (hobbys.Count >= 3)
        {
            abzeichen.Add("Allrounder");
        }

        if (aktivitaeten.Count >= 5)
        {
            abzeichen.Add("Fleißig");
        }

        if (gesamtXp >= 1000)
        {
            abzeichen.Add("XP-Meister");
        }

        return abzeichen;
    }
}
