namespace Arzilla.Domain;

public static class SportRules
{
    public static readonly string[] Disciplines = ["Beach Volley", "Foot Volley", "Beach Tennis", "Calcio Tennis", "City Tennis"];
    public static string CourtName(int court) => court is >= 1 and <= 5 ? $"Campo {court}" : court == 6 ? "Campo cemento" : throw new RuleException("campo", "Campo non disponibile.");
    public static bool Compatible(int court, string? discipline) => discipline is null || (court <= 5 ? Disciplines[..3] : Disciplines[3..]).Contains(discipline);
    public static void Interval(DateTime start, int duration)
    {
        if (duration is not (60 or 90 or 120) || start.Second != 0 || start.Millisecond != 0 || start.Ticks % TimeSpan.TicksPerMinute != 0 || start.Minute % 30 != 0)
            throw new RuleException("intervallo", "Durata 60, 90 o 120 minuti e inizio ogni mezz’ora.");
    }
    public static bool Overlap(DateTime start, DateTime end, DateTime otherStart, DateTime otherEnd) => start < otherEnd && end > otherStart;
}

public sealed class SportBooking
{
    private SportBooking() { }
    public Guid Id { get; private set; }
    public Guid SeasonId { get; private set; }
    public int Court { get; private set; }
    public DateTime Start { get; private set; }
    public int Duration { get; private set; }
    public Guid? ClientId { get; private set; }
    public string? OccasionalName { get; private set; }
    public string? OccasionalPhone { get; private set; }
    public string? Discipline { get; private set; }
    public string? Notes { get; private set; }
    public decimal Price { get; private set; }
    public bool Paid { get; private set; }
    public Guid? SeriesId { get; private set; }
    public static SportBooking Create(Guid season, int court, DateTime start, int duration, Guid? client,
        string? name, string? phone, string? discipline, string? notes, decimal price, bool paid, Guid? series)
    {
        if (season == Guid.Empty)
            throw new RuleException("stagione", "Stagione obbligatoria.");
        var item = new SportBooking { Id = Guid.NewGuid(), SeasonId = season, SeriesId = series };
        item.Update(court, start, duration, client, name, phone, discipline, notes, price, paid);
        return item;
    }
    public void Update(int court, DateTime start, int duration, Guid? client, string? name, string? phone,
        string? discipline, string? notes, decimal price, bool paid)
    {
        SportRules.CourtName(court);
        SportRules.Interval(start, duration);
        name = Clean(name, 201);
        phone = Clean(phone, 50);
        discipline = Clean(discipline, 50);
        notes = Clean(notes, 2000);
        if (client == Guid.Empty || (client.HasValue ? name is not null || phone is not null : name is null || phone is null))
            throw new RuleException("prenotante", "Scegli un cliente oppure indica nominativo e telefono, entrambi obbligatori.");
        if (!SportRules.Compatible(court, discipline))
            throw new RuleException("disciplina", "Disciplina non compatibile con il campo.");
        BeachRules.ValidPrice(price);
        Paid = Id != Guid.Empty && Price != price && Start != default ? false : paid;
        Court = court;
        Start = DateTime.SpecifyKind(start, DateTimeKind.Unspecified);
        Duration = duration;
        ClientId = client;
        OccasionalName = name;
        OccasionalPhone = phone;
        Discipline = discipline;
        Notes = notes;
        Price = price;
    }
    private static string? Clean(string? value, int max)
    {
        value = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (value?.Length > max)
            throw new RuleException("dati", $"Usa al massimo {max} caratteri.");
        return value;
    }
}
