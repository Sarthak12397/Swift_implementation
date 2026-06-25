public static class RoutingService
{
    public static PaymentRail SelectRail(
        Corridor corridor,
        decimal amount)
    {
        bool domestic =
            corridor.SourceCountry == corridor.DestCountry;

        if (!domestic)
            return PaymentRail.SwiftWire;

        return amount < 10_000
            ? PaymentRail.DomesticAch
            : PaymentRail.DomesticWire;
    }
}