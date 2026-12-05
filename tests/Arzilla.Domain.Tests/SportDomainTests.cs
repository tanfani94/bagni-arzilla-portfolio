using Arzilla.Domain;

namespace Arzilla.Tests;

public sealed class SportDomainTests
{
    [Fact]
    public void DomainValidatesBookerGridSurfaceAndPriceReset()
    {
        var season = Guid.NewGuid();
        var start = new DateTime(2026, 6, 1, 10, 0, 0);
        Assert.Throws<RuleException>(() => SportBooking.Create(season, 1, start, 60,
            null, "Test booker", null, null, null, 12, true, null));
        Assert.Throws<RuleException>(() => SportBooking.Create(season, 1, start.AddMinutes(10), 60,
            null, "Test booker", "TEST-NUMBER", null, null, 12, true, null));
        Assert.Throws<RuleException>(() => SportBooking.Create(season, 1, start, 60,
            null, "Test booker", "TEST-NUMBER", "City Tennis", null, 12, true, null));

        var booking = SportBooking.Create(season, 6, start, 60,
            null, "Test booker", "TEST-NUMBER", "City Tennis", null, 12, true, null);
        Assert.True(booking.Paid);
        booking.Update(6, start, 60, null, "Test booker", "TEST-NUMBER", "City Tennis", null, 0, true);
        Assert.False(booking.Paid);
        Assert.Equal(0, booking.Price);
    }

    [Fact]
    public void AdjacentSportsBookingsCanShareABoundary()
    {
        var nine = new DateTime(2026, 6, 1, 9, 0, 0);
        Assert.False(SportRules.Overlap(nine, nine.AddHours(1), nine.AddHours(1), nine.AddHours(2)));
        Assert.True(SportRules.Overlap(nine, nine.AddHours(1), nine.AddMinutes(30), nine.AddMinutes(90)));
    }

    [Fact]
    public void BeachBookingsIncludeTheirLastDate()
    {
        var first = new DateOnly(2026, 6, 1);
        var last = new DateOnly(2026, 6, 10);
        Assert.True(BeachRules.Overlaps(first, last, last, last.AddDays(1)));
        Assert.False(BeachRules.Overlaps(first, last, last.AddDays(1), last.AddDays(2)));
    }
}
