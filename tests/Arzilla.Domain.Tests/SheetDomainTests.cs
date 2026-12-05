using Arzilla.Domain;

namespace Arzilla.Tests;

public sealed class SheetDomainTests
{
    [Fact]
    public void MembershipIsProtectedAndFailedChangesLeaveItUnchanged()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var source = new[] { first };
        var sheet = SeasonalSheet.Restore(Guid.NewGuid(), Guid.NewGuid(), source, first);
        source[0] = second;
        Assert.Equal(first, Assert.Single(sheet.ClientIds));
        Assert.Throws<RuleException>(() => sheet.AssociateClient(Guid.Empty, false));
        Assert.Throws<RuleException>(() => sheet.AssociateClient(first, false));
        Assert.Throws<RuleException>(() => sheet.ChangeMainClient(second));
        Assert.Equal(first, sheet.MainClientId);
        Assert.Equal(first, Assert.Single(sheet.ClientIds));
        Assert.Throws<NotSupportedException>(() => ((IList<Guid>)sheet.ClientIds)[0] = second);
    }

    [Fact]
    public void AnonymousFirstClientMainReplacementAndLastRemoval()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var sheet = SeasonalSheet.Restore(Guid.NewGuid(), Guid.NewGuid(), [], null);
        sheet.AssociateClient(first, false);
        Assert.Equal(first, sheet.MainClientId);
        sheet.AssociateClient(second, false);
        Assert.Equal(first, sheet.MainClientId);
        Assert.Throws<RuleException>(() => sheet.RemoveClient(first, null, [], []));
        Assert.Equal(2, sheet.ClientIds.Count);
        sheet.RemoveClient(first, second, [], []);
        Assert.Equal(second, sheet.MainClientId);
        sheet.RemoveClient(second, null, [], []);
        Assert.Empty(sheet.ClientIds);
        Assert.Null(sheet.MainClientId);
    }

    [Fact]
    public void ReferencesBlockRemovalEvenOutsideTheVisiblePeriod()
    {
        var client = Guid.NewGuid();
        var sheet = SeasonalSheet.Restore(Guid.NewGuid(), Guid.NewGuid(), [client], client);
        var bed = ShoreBed.Create(sheet.Id, client, ShoreBedKind.Maxi, 1, new(2026, 9, 1), new(2026, 9, 30), 100);
        var payment = SheetPayment.Create(sheet.Id, new(2026, 10, 10), 50, client, null, [client]);
        var error = Assert.Throws<RuleException>(() => sheet.RemoveClient(client, null, [bed], [payment]));
        Assert.Equal("cliente_referenziato", error.Code);
        Assert.Contains("LettiniRiva", error.Message);
        Assert.Contains("pagante", error.Message);
        Assert.Equal(client, Assert.Single(sheet.ClientIds));
        Assert.Equal(50, payment.Amount);
        Assert.Throws<RuleException>(() => sheet.RemoveClient(client, null, [], [payment]));
        Assert.Throws<RuleException>(() => sheet.RemoveClient(client, null, [bed], []));
    }

    [Fact]
    public void NonPrincipalRemovalCannotSilentlyReplaceMain()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var sheet = SeasonalSheet.Restore(Guid.NewGuid(), Guid.NewGuid(), [first, second], first);
        Assert.Throws<RuleException>(() => sheet.RemoveClient(second, first, [], []));
        Assert.Equal(2, sheet.ClientIds.Count);
        sheet.RemoveClient(second, null, [], []);
        Assert.Equal(first, sheet.MainClientId);
    }

    [Fact]
    public void CalendarDoesNotCloseSeasonAndExplicitClosurePreservesFirstInstant()
    {
        var season = Season.Restore(Guid.NewGuid(), 2020, new(2020, 5, 1), new(2020, 9, 30), null);
        Assert.Null(season.ClosedAt);
        var instant = new DateTimeOffset(2026, 10, 10, 10, 0, 0, TimeSpan.Zero);
        Assert.True(season.Close(instant));
        Assert.False(season.Close(instant.AddDays(1)));
        Assert.Equal(instant, season.ClosedAt);
        var restored = Season.Restore(season.Id, season.Year, season.Start, season.End, season.ClosedAt);
        Assert.False(restored.Close(instant.AddDays(2)));
        Assert.Equal(instant, restored.ClosedAt);
    }
}
