using System.Globalization;

namespace Arzilla.Domain;

public sealed class SeasonalSheet
{
    private Guid[] clients;

    private SeasonalSheet(Guid id, Guid seasonId, IEnumerable<Guid> clients, Guid? mainClientId)
    {
        this.clients = clients.ToArray();
        BeachRules.CheckClients(this.clients, mainClientId);
        Id = id;
        SeasonId = seasonId;
        MainClientId = mainClientId;
    }

    public Guid Id
    { get; }
    public Guid SeasonId
    { get; }
    public IReadOnlyCollection<Guid> ClientIds => Array.AsReadOnly(clients);
    public Guid? MainClientId { get; private set; }

    public static SeasonalSheet Restore(Guid id, Guid seasonId, IEnumerable<Guid> clients, Guid? mainClientId)
        => new(id, seasonId, clients, mainClientId);

    public void AssociateClient(Guid clientId, bool makeMain)
    {
        if (clients.Contains(clientId))
            throw new RuleException("cliente_associato", "Questo cliente è già associato alla scheda.");
        var next = clients.Append(clientId).ToArray();
        var main = makeMain || clients.Length == 0 ? clientId : MainClientId;
        BeachRules.CheckClients(next, main);
        clients = next;
        MainClientId = main;
    }

    public void ChangeMainClient(Guid clientId)
    {
        BeachRules.CheckClients(clients, clientId);
        MainClientId = clientId;
    }

    public void RemoveClient(Guid clientId, Guid? newMainClientId,
        IReadOnlyCollection<ShoreBed> shoreBeds, IReadOnlyCollection<SheetPayment> payments)
    {
        if (!clients.Contains(clientId))
            throw new RuleException("cliente_associato", "Il cliente non è associato a questa scheda.");
        var beds = shoreBeds.Where(b => b.SheetId == Id && b.ClientId == clientId).ToArray();
        var paid = payments.Where(p => p.SheetId == Id && p.PayerClientId == clientId).ToArray();
        var blockers = new List<string>();
        if (beds.Length > 0)
            blockers.Add("Prima rimuovi i LettiniRiva assegnati al cliente: " + string.Join("; ", beds.Select(b =>
                $"{b.Quantity} {(b.Kind == ShoreBedKind.Normale ? "normali" : "maxi")} dal {b.Start:dd/MM/yyyy} al {b.End:dd/MM/yyyy}")) + ".");
        if (paid.Length > 0)
            blockers.Add("Prima modifica il pagante nei pagamenti interessati: " + string.Join("; ", paid.Select(p =>
                $"{p.Date:dd/MM/yyyy}, {p.Amount.ToString("C", CultureInfo.GetCultureInfo("it-IT"))}")) + ". Gli importi versati vanno conservati.");
        if (blockers.Count > 0)
            throw new RuleException("cliente_referenziato", string.Join(" ", blockers));

        var wasMain = MainClientId == clientId;
        if (!wasMain && newMainClientId.HasValue)
            throw new RuleException("principale", "La rimozione di un cliente non principale non cambia il nominativo principale.");
        var remaining = clients.Where(id => id != clientId).ToArray();
        var main = wasMain ? newMainClientId : MainClientId;
        BeachRules.CheckClients(remaining, main);
        clients = remaining;
        MainClientId = main;
    }
}
