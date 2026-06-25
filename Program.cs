void Print(Transaction tx, string action)
{
    Console.WriteLine(
        $"{action,-20} | State={tx.State} | Rail={tx.Rail} | FX={tx.LockedFxRate}");
}

Console.WriteLine("===== CASE 1 =====");

var tx1 = new Transaction(
    new Corridor("US", "US", "USD"),
    500m);

tx1.MarkValidated();
Print(tx1, "Validated");

var rail1 = RoutingService.SelectRail(tx1.Corridor, tx1.Amount);

tx1.MarkRouted(rail1, null);
Print(tx1, "Routed");

tx1.MarkProcessing();
Print(tx1, "Processing");

tx1.MarkCompleted();
Print(tx1, "Completed");

Console.WriteLine();
Console.WriteLine("===== CASE 2 =====");

var tx2 = new Transaction(
    new Corridor("US", "GB", "USD"),
    25000m);

tx2.MarkValidated();
Print(tx2, "Validated");

var rail2 = RoutingService.SelectRail(tx2.Corridor, tx2.Amount);

var fx = FxRateProvider.GetRate("USD", "GBP");

tx2.MarkRouted(rail2, fx);
Print(tx2, "Routed");

tx2.MarkProcessing();
Print(tx2, "Processing");

tx2.MarkCompleted();
Print(tx2, "Completed");

tx2.MarkReturned();
Print(tx2, "Returned");

Console.WriteLine();
Console.WriteLine("===== CASE 3 =====");

string badBic = "BAD123";

if (!SwiftFieldValidator.IsValidBicFormat(badBic))
{
    Console.WriteLine(
        $"Rejected before routing. Invalid BIC: {badBic}");
}