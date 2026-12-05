namespace Arzilla.Domain;

public enum ExtraKind
{
    LettinoExtra, LettinoWeekend, Sdraio, SediaRegista
}
public sealed class Extra
{
    private Extra()
    {
    }
    public Guid Id { get; private set; }
    public Guid BookingId { get; private set; }
    public ExtraKind Kind { get; private set; }
    public int Quantity { get; private set; }
    public DateOnly Start { get; private set; }
    public DateOnly End { get; private set; }
    public decimal Price { get; private set; }
    public static void Validate(ExtraKind kind, int quantity, DateOnly start, DateOnly end,
        BeachBooking booking, DateOnly seasonStart, DateOnly seasonEnd)
    {
        BeachRules.Days(start, end);
        if (!Enum.IsDefined(kind) || quantity < 1)
            throw new RuleException("dotazione", "Scegli una dotazione e una quantità positiva.");
        if (start < booking.Start || end > booking.End)
            throw new RuleException("dotazione_periodo", "Il periodo della dotazione deve essere contenuto nella prenotazione della risorsa.");
        if (kind == ExtraKind.LettinoWeekend && (booking.Start != seasonStart || booking.End != seasonEnd || start != seasonStart || end != seasonEnd))
            throw new RuleException("lettino_weekend", "Il lettino weekend copre l’intera stagione e richiede una prenotazione stagionale.");
    }
    public static Extra Create(ExtraKind kind, int quantity, DateOnly start, DateOnly end, decimal price,
        BeachBooking booking, DateOnly seasonStart, DateOnly seasonEnd)
    {
        var extra = new Extra { Id = Guid.NewGuid(), BookingId = booking.Id };
        extra.Update(kind, quantity, start, end, price, booking, seasonStart, seasonEnd);
        return extra;
    }
    public void Update(ExtraKind kind, int quantity, DateOnly start, DateOnly end, decimal price,
        BeachBooking booking, DateOnly seasonStart, DateOnly seasonEnd)
    {
        if (BookingId != booking.Id)
            throw new RuleException("dotazione", "La dotazione non appartiene alla prenotazione.");
        Validate(kind, quantity, start, end, booking, seasonStart, seasonEnd);
        BeachRules.ValidPrice(price);
        Kind = kind;
        Quantity = quantity;
        Start = start;
        End = end;
        Price = price;
    }
    public void ChangePrice(decimal price) => Price = BeachRules.ValidPrice(price);
    public (DateOnly Start, DateOnly End)? PeriodWithin(DateOnly start, DateOnly end, DateOnly seasonStart, DateOnly seasonEnd)
    {
        BeachRules.Days(start, end);
        if (Kind == ExtraKind.LettinoWeekend && (start != seasonStart || end != seasonEnd))
            return null;
        var first = Start > start ? Start : start;
        var last = End < end ? End : end;
        return first <= last ? (first, last) : null;
    }
}
