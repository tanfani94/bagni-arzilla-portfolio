using System.Globalization;
using Arzilla.Domain;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var seasonStart = new DateOnly(2026, 5, 1);
var seasonEnd = new DateOnly(2026, 9, 30);
var first = new DateOnly(2026, 6, 1);
var last = new DateOnly(2026, 6, 10);
var price = new Rate(35, 180, 360, 500, 840).Calculate(first, last, seasonStart, seasonEnd);

Console.WriteLine("Bagni Arzilla - domain example (illustrative data)");
Console.WriteLine($"Beach assignment: {BeachRules.Days(first, last)} inclusive days, reference price EUR {price:F2}");
Console.WriteLine($"Another assignment starting on the last date overlaps: {BeachRules.Overlaps(first, last, last, last.AddDays(1))}");

var nine = first.ToDateTime(new TimeOnly(9, 0));
Console.WriteLine($"Sports bookings 09:00-10:00 and 10:00-11:00 overlap: {SportRules.Overlap(nine, nine.AddHours(1), nine.AddHours(1), nine.AddHours(2))}");

var main = Guid.NewGuid();
var second = Guid.NewGuid();
var sheet = SeasonalSheet.Restore(Guid.NewGuid(), Guid.NewGuid(), [main, second], main);
try
{
    sheet.RemoveClient(main, null, [], []);
}
catch (RuleException error)
{
    Console.WriteLine($"Removing the main contact without a replacement is rejected: {error.Code}");
}
Console.WriteLine($"Membership after the rejected change: {sheet.ClientIds.Count} customers");
sheet.RemoveClient(main, second, [], []);
Console.WriteLine($"Membership after choosing the replacement: {sheet.ClientIds.Count} customer");
