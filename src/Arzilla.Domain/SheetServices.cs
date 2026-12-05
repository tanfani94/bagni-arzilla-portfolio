namespace Arzilla.Domain;

public enum ShoreBedKind
{
    Normale, Maxi
}

public sealed class ShoreBed
{
    public void Update(ShoreBedKind kind, int quantity, DateOnly start, DateOnly end, decimal price)
    {
        var validated = Create(SheetId, ClientId, kind, quantity, start, end, price);
        Kind = validated.Kind;
        Quantity = validated.Quantity;
        Start = validated.Start;
        End = validated.End;
        Price = validated.Price;
    }
    public void ChangePrice(decimal price) => Price = BeachRules.ValidPrice(price);
    private ShoreBed()
    {
    }
    public Guid Id { get; private set; }
    public Guid SheetId { get; private set; }
    public Guid ClientId { get; private set; }
    public ShoreBedKind Kind { get; private set; }
    public int Quantity { get; private set; }
    public DateOnly Start { get; private set; }
    public DateOnly End { get; private set; }
    public decimal Price { get; private set; }
    public static ShoreBed Create(Guid sheet, Guid client, ShoreBedKind kind, int quantity,
        DateOnly start, DateOnly end, decimal price)
    {
        BeachRules.Days(start, end);
        BeachRules.ValidPrice(price);
        if (sheet == Guid.Empty || client == Guid.Empty)
            throw new RuleException("cliente", "Seleziona un cliente per i lettini a riva.");
        if (!Enum.IsDefined(kind) || quantity < 1)
            throw new RuleException("lettini", "Indica tipo e quantità positiva di lettini.");
        return new()
        {
            Id = Guid.NewGuid(),
            SheetId = sheet,
            ClientId = client,
            Kind = kind,
            Quantity = quantity,
            Start = start,
            End = end,
            Price = price
        };
    }
}

public sealed class SheetPayment
{
    public Guid? ParkingAccessId { get; private set; }
    public Guid? PoolAdmissionId { get; private set; }
    public bool IsAutomatic => ParkingAccessId.HasValue || PoolAdmissionId.HasValue;
    public static SheetPayment Automatic(ParkingAccess access)
    {
        if (access.Seasonal)
            throw new RuleException("incasso", "Lo stagionale non genera un incasso automatico.");
        var payment = Create(access.SheetId, access.Date!.Value, access.Price, null, null, []);
        payment.ParkingAccessId = access.Id;
        return payment;
    }
    public static SheetPayment Automatic(PoolAdmission access)
    {
        if (access.Seasonal)
            throw new RuleException("incasso", "Lo stagionale non genera un incasso automatico.");
        var payment = Create(access.SheetId, access.Date!.Value, access.Price, null, null, []);
        payment.PoolAdmissionId = access.Id;
        return payment;
    }
    public void Synchronize(ParkingAccess access)
    {
        if (ParkingAccessId != access.Id || SheetId != access.SheetId || access.Seasonal)
            throw new RuleException("incasso", "Incasso non collegato a questo accesso giornaliero.");
        Date = access.Date!.Value;
        Amount = access.Price;
    }
    public void Synchronize(PoolAdmission access)
    {
        if (PoolAdmissionId != access.Id || SheetId != access.SheetId || access.Seasonal)
            throw new RuleException("incasso", "Incasso non collegato a questo ingresso giornaliero.");
        Date = access.Date!.Value;
        Amount = access.Price;
    }
    public void Update(DateOnly date, decimal amount, Guid? payerClient, string? payerName, IReadOnlyCollection<Guid> sheetClients)
    {
        if (IsAutomatic)
            throw new RuleException("incasso_automatico", "Modifica la voce Parcheggio o Piscina che ha generato questo incasso.");
        var validated = Create(SheetId, date, amount, payerClient, payerName, sheetClients);
        Date = validated.Date;
        Amount = validated.Amount;
        PayerClientId = validated.PayerClientId;
        PayerName = validated.PayerName;
    }
    private SheetPayment()
    {
    }
    public Guid Id { get; private set; }
    public Guid SheetId { get; private set; }
    public DateOnly Date { get; private set; }
    public decimal Amount { get; private set; }
    public Guid? PayerClientId { get; private set; }
    public string? PayerName { get; private set; }
    public static SheetPayment Create(Guid sheet, DateOnly date, decimal amount, Guid? payerClient, string? payerName,
        IReadOnlyCollection<Guid> sheetClients)
    {
        BeachRules.ValidPrice(amount);
        var name = string.IsNullOrWhiteSpace(payerName) ? null : payerName.Trim();
        if (sheet == Guid.Empty)
            throw new RuleException("scheda", "Scheda obbligatoria.");
        if (payerClient.HasValue && (name is not null || !sheetClients.Contains(payerClient.Value)))
            throw new RuleException("pagante", "Il pagante deve essere un cliente della scheda oppure un nome non censito.");
        if (name?.Length > 200)
            throw new RuleException("pagante", "Usa al massimo 200 caratteri per il nome del pagante.");
        return new()
        {
            Id = Guid.NewGuid(),
            SheetId = sheet,
            Date = date,
            Amount = amount,
            PayerClientId = payerClient,
            PayerName = name
        };
    }
}
