public static class FxRateProvider
{
    private static readonly Dictionary<(string, string), decimal> Rates =
        new()
        {
            { ("USD", "GBP"), 0.74m },
            { ("USD", "AUD"), 1.52m },
            { ("AUD", "USD"), 0.66m }
        };

    public static decimal GetRate(string from, string to)
    {
        if (from == to)
            return 1m;

        return Rates[(from, to)];
    }
}