using Arzilla.Domain;
namespace Arzilla.Tests;

public sealed class DomainTests
{
    [Theory]
    [InlineData(42.49, 42.00)]
    [InlineData(42.50, 42.50)]
    [InlineData(42.74, 42.50)]
    [InlineData(42.99, 42.50)]
    [InlineData(43, 43)]
    public void V33_Rounding(decimal value, decimal expected) => Assert.Equal(expected, BeachRules.FloorHalf(value));
    [Theory]
    [InlineData(6, 30, 500)]
    [InlineData(8, 30, 491.50)]
    [InlineData(8, 31, 500)]
    public void V34_MonthAnchor(int month, int days, decimal expected)
    {
        var start = new DateOnly(2026, month, 1);
        Assert.Equal(expected, new Rate(35, 180, 360, 500, 840).Calculate(start, start.AddDays(days - 1), new(2026, 5, 1), new(2026, 9, 30)));
    }
    [Theory]
    [InlineData(10, 12, true)]
    [InlineData(11, 12, false)]
    [InlineData(6, 7, true)]
    [InlineData(1, 12, true)]
    [InlineData(5, 10, true)]
    [InlineData(1, 4, false)]
    public void V04_V05_InclusiveOverlap(int start, int end, bool expected)
        => Assert.Equal(expected, BeachRules.Overlaps(new(2026, 6, start), new(2026, 6, end), new(2026, 6, 5), new(2026, 6, 10)));
    [Fact] public void V01_OneDay() => Assert.Equal(1, BeachRules.Days(new(2026, 6, 5), new(2026, 6, 5)));
    [Fact]
    public void V30_InvalidObjectsRejected()
    {
        var sheet = Guid.NewGuid();
        var resource = Guid.NewGuid();
        Assert.Throws<RuleException>(() => BeachBooking.Create(sheet, resource, new(2026, 6, 6), new(2026, 6, 5), 10));
        Assert.Throws<RuleException>(() => BeachBooking.Create(sheet, resource, new(2026, 6, 5), new(2026, 6, 5), -1));
        Assert.Equal(0, BeachBooking.Create(sheet, resource, new(2026, 6, 5), new(2026, 6, 5), 0).Price);
        Assert.Equal(42.49m, BeachBooking.Create(sheet, resource, new(2026, 6, 5), new(2026, 6, 5), 42.49m).Price);
    }
    [Fact]
    public void V13_PrincipalAndDuplicates()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        Assert.Throws<RuleException>(() => BeachRules.CheckClients([a], null));
        Assert.Throws<RuleException>(() => BeachRules.CheckClients([a], b));
        Assert.Throws<RuleException>(() => BeachRules.CheckClients([a, a], a));
        BeachRules.CheckClients([], null);
        BeachRules.CheckClients([a, b], a);
    }
    [Fact]
    public void AmbiguousAnchorsAreExplicitError()
        => Assert.Equal("tariffario", Assert.Throws<RuleException>(() => new Rate(35, 180, 360, 500, 840).Calculate(new(2026, 6, 1), new(2026, 6, 5), new(2026, 6, 1), new(2026, 6, 30))).Code);
}
