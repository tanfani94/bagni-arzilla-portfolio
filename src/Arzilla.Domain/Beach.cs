namespace Arzilla.Domain;

public sealed class RuleException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

public enum ResourceKind
{
    Ombrellone, Gazebo, Cabina
}

public static class BeachRules
{
    public static int Days(DateOnly start, DateOnly end)
    {
        if (end < start)
            throw new RuleException("periodo", "La data finale deve essere uguale o successiva a quella iniziale.");
        return end.DayNumber - start.DayNumber + 1;
    }

    public static bool Overlaps(DateOnly start, DateOnly end, DateOnly otherStart, DateOnly otherEnd)
        => start <= otherEnd && end >= otherStart;

    public static void CheckPeriod(DateOnly start, DateOnly end, DateOnly seasonStart, DateOnly seasonEnd, bool closed)
    {
        Days(start, end);
        if (closed)
            throw new RuleException("stagione_chiusa", "La stagione è stata chiusa dalla Dirigenza ed è di sola lettura.");
        if (start < seasonStart || end > seasonEnd)
            throw new RuleException("fuori_stagione", "Il periodo deve essere interamente compreso nella stagione selezionata.");
    }

    public static void CheckClients(IReadOnlyCollection<Guid> clients, Guid? main)
    {
        if (clients.Count != clients.Distinct().Count() || clients.Contains(Guid.Empty))
            throw new RuleException("clienti", "Selezionare ciascun cliente una sola volta.");
        if ((clients.Count == 0 && main.HasValue) || (clients.Count > 0 && (!main.HasValue || !clients.Contains(main.Value))))
            throw new RuleException("principale", "Il nominativo principale deve essere uno dei clienti associati.");
    }

    public static decimal ValidPrice(decimal price)
    {
        if (price < 0)
            throw new RuleException("prezzo", "Il prezzo può essere zero, ma non negativo.");
        // Euro: reject excess precision instead of silently rounding manual input.
        if (decimal.Round(price, 2) != price || price > 999999999.99m)
            throw new RuleException("prezzo", "Inserire un importo in euro con al massimo due decimali, entro 999.999.999,99 €.");
        return price;
    }

    public static decimal FloorHalf(decimal price) => decimal.Floor(price * 2m) / 2m;
}

public sealed record Rate(decimal Day, decimal Week, decimal Fortnight, decimal Month, decimal Season)
{
    public decimal Calculate(DateOnly start, DateOnly end, DateOnly seasonStart, DateOnly seasonEnd)
    {
        BeachRules.CheckPeriod(start, end, seasonStart, seasonEnd, false);
        var days = BeachRules.Days(start, end);
        var anchors = new[] { (1, Day), (7, Week), (14, Fortnight),
            (DateTime.DaysInMonth(start.Year, start.Month), Month), (BeachRules.Days(seasonStart, seasonEnd), Season) };
        if (anchors.Any(a => a.Item2 < 0) || anchors.Select(a => a.Item1).Distinct().Count() != 5 ||
            anchors.Zip(anchors.Skip(1)).Any(p => p.First.Item1 >= p.Second.Item1))
            throw new RuleException("tariffario", "Riferimenti tariffari ambigui per questa stagione: occorre verificare la configurazione.");
        foreach (var (duration, price) in anchors)
            if (days == duration)
                return price;
        for (var i = 1; i < anchors.Length; i++)
            if (days < anchors[i].Item1)
            {
                var (d0, p0) = anchors[i - 1];
                var (d1, p1) = anchors[i];
                return BeachRules.FloorHalf(p0 + (p1 - p0) * (days - d0) / (d1 - d0));
            }
        throw new RuleException("tariffario", "Nessun riferimento tariffario applicabile.");
    }
}

public sealed class BeachBooking
{
    public void ChangePrice(decimal price) => Price = BeachRules.ValidPrice(price);
    public void Reschedule(Guid resource, DateOnly start, DateOnly end, decimal price)
    {
        if (resource == Guid.Empty)
            throw new RuleException("risorsa", "Seleziona una risorsa.");
        BeachRules.Days(start, end);
        BeachRules.ValidPrice(price);
        ResourceId = resource;
        Start = start;
        End = end;
        Price = price;
    }
    private BeachBooking()
    {
    }
    public Guid Id { get; private set; }
    public Guid SheetId { get; private set; }
    public Guid ResourceId { get; private set; }
    public DateOnly Start { get; private set; }
    public DateOnly End { get; private set; }
    public decimal Price { get; private set; }
    public static BeachBooking Create(Guid sheet, Guid resource, DateOnly start, DateOnly end, decimal price)
    {
        BeachRules.Days(start, end);
        BeachRules.ValidPrice(price);
        if (sheet == Guid.Empty || resource == Guid.Empty)
            throw new RuleException("riferimenti", "Scheda e risorsa sono obbligatorie.");
        return new()
        {
            Id = Guid.NewGuid(),
            SheetId = sheet,
            ResourceId = resource,
            Start = start,
            End = end,
            Price = price
        };
    }
}
