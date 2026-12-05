using Arzilla.Domain;

namespace Arzilla.Tests;

public sealed class SheetServiceDomainTests
{
    [Theory]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 0, 0)]
    [InlineData(0, 1, 2)]
    public void InvalidShoreValuesAreRejected(decimal price, int quantity, int kind)
        => Assert.Throws<RuleException>(() => ShoreBed.Create(Guid.NewGuid(), Guid.NewGuid(), (ShoreBedKind)kind, quantity, new(2026, 6, 1), new(2026, 6, 1), price));
    [Fact]
    public void PaymentPayerIsOptionalButMustBelongToSheetAndBeAlternativeToFreeName()
    {
        var sheet = Guid.NewGuid();
        var client = Guid.NewGuid();
        Assert.Null(SheetPayment.Create(sheet, new(2026, 6, 1), 0, null, " ", []).PayerName);
        Assert.Equal("Mario", SheetPayment.Create(sheet, new(2026, 6, 1), 20, null, " Mario ", []).PayerName);
        Assert.Throws<RuleException>(() => SheetPayment.Create(sheet, new(2026, 6, 1), 20, client, null, []));
        Assert.Throws<RuleException>(() => SheetPayment.Create(sheet, new(2026, 6, 1), 20, client, "Mario", [client]));
        Assert.Throws<RuleException>(() => SheetPayment.Create(sheet, new(2026, 6, 1), 20.001m, null, null, []));
    }
}
