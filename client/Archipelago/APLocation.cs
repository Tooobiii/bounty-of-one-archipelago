public static class APLocation
{
    public static string Sheriff(
        string character,
        string sheriff)
    {
        return $"{character} - Sheriff {sheriff}";
    }

    public static string Deputy(string deputy)
    {
        return $"Deputy {deputy} Kill";
    }

    public static string Level(
        string character,
        int level)
    {
        return $"{character} - Level {level}";
    }

    public static string Bounty(
        string character,
        string bounty)
    {
        return $"{character} - Bounty ${bounty}";
    }

    public static string Object(
        int infamy,
        int count)
    {
        return $"Infamy {infamy} - Object #{count}";
    }

    public static string Upgrade(
        int infamy,
        int count)
    {
        return $"Infamy {infamy} - Upgrade #{count}";
    }
}