namespace Arzilla.Domain;

public sealed class ParkingAccess
{
    private ParkingAccess() { }
    public Guid Id { get; private set; }
    public Guid SheetId { get; private set; }
    public bool Seasonal { get; private set; }
    public DateOnly? Date { get; private set; }
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }
    public static ParkingAccess Create(Guid sheet, bool seasonal, DateOnly? date, int quantity, decimal price)
    {
        AccessRules.Validate(sheet, seasonal, date, quantity, price);
        return new() { Id = Guid.NewGuid(), SheetId = sheet, Seasonal = seasonal, Date = date, Quantity = quantity, Price = price };
    }
    public void Update(bool seasonal, DateOnly? date, int quantity, decimal price)
    {
        AccessRules.Validate(SheetId, seasonal, date, quantity, price);
        Seasonal = seasonal;
        Date = date;
        Quantity = quantity;
        Price = price;
    }
    public void ChangePrice(decimal price) => Price = BeachRules.ValidPrice(price);
}

public sealed class PoolAdmission
{
    private PoolAdmission() { }
    public Guid Id { get; private set; }
    public Guid SheetId { get; private set; }
    public bool Seasonal { get; private set; }
    public DateOnly? Date { get; private set; }
    public int Quantity { get; private set; }
    public string? ChildFirstName { get; private set; }
    public string? ChildLastName { get; private set; }
    public decimal Price { get; private set; }
    public static PoolAdmission Create(Guid sheet, bool seasonal, DateOnly? date, int quantity, decimal price, string? first, string? last)
    {
        var value = new PoolAdmission { Id = Guid.NewGuid(), SheetId = sheet };
        value.Update(seasonal, date, quantity, price, first, last);
        return value;
    }
    public void Update(bool seasonal, DateOnly? date, int quantity, decimal price, string? first, string? last)
    {
        AccessRules.Validate(SheetId, seasonal, date, quantity, price);
        var childFirst = string.IsNullOrWhiteSpace(first) ? null : first.Trim();
        var childLast = string.IsNullOrWhiteSpace(last) ? null : last.Trim();
        if (seasonal && (quantity != 1 || childFirst is null || childLast is null || childFirst.Length > 100 || childLast.Length > 100))
            throw new RuleException("bambino", "La piscina stagionale richiede nome e cognome di un solo bambino.");
        if (!seasonal && (childFirst is not null || childLast is not null))
            throw new RuleException("bambino", "L’ingresso giornaliero non richiede un beneficiario nominativo.");
        Seasonal = seasonal;
        Date = date;
        Quantity = quantity;
        Price = price;
        ChildFirstName = childFirst;
        ChildLastName = childLast;
    }
    public void ChangePrice(decimal price) => Price = BeachRules.ValidPrice(price);
}

internal static class AccessRules
{
    public static void Validate(Guid sheet, bool seasonal, DateOnly? date, int quantity, decimal price)
    {
        BeachRules.ValidPrice(price);
        if (sheet == Guid.Empty || quantity < 1 || seasonal == date.HasValue)
            throw new RuleException("servizio", "Indica scheda, quantità positiva e data per il giornaliero; lo stagionale non ha una data singola.");
    }
}
