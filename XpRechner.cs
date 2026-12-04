public static class XpRechner
{
    public static int BerechneXp(int minuten)
    {
        return minuten * 11;
    }

    public static int BerechneLevel(int xp)
    {
        return xp / 500 + 1;
    }
}