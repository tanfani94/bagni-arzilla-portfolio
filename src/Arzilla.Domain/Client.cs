using System.Net.Mail;

namespace Arzilla.Domain;

// Shared personal details; no season, booking or payment information belongs here.
public sealed class Client
{
    public Guid Id
    { get; }
    public string FirstName
    { get; }
    public string LastName
    { get; }
    public string? Phone
    { get; }
    public string? Email
    { get; }
    public string? Notes
    { get; }
    public string DisplayName => $"{FirstName} {LastName}";
    private Client(string firstName, string lastName, string? phone, string? email, string? notes)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Email = email;
        Notes = notes;
    }
    public static Client Create(string? firstName, string? lastName, string? phone = null, string? email = null, string? notes = null)
    {
        firstName = Clean(firstName, 100, "Nome");
        lastName = Clean(lastName, 100, "Cognome");
        if (firstName is null || lastName is null)
            throw new RuleException("cliente", "Nome e cognome del nuovo cliente sono obbligatori.");
        phone = Clean(phone, 50, "Telefono");
        email = Clean(email, 254, "E-mail");
        notes = Clean(notes, 2000, "Note");
        if (email is not null && (!MailAddress.TryCreate(email, out var address) || address.Address != email))
            throw new RuleException("cliente", "Controlla l’indirizzo e-mail del cliente.");
        return new(firstName, lastName, phone, email, notes);
    }
    private static string? Clean(string? value, int max, string label)
    {
        value = value?.Trim();
        if (string.IsNullOrEmpty(value))
            return null;
        if (value.Length > max || value.Contains('\0'))
            throw new RuleException("cliente", $"{label}: massimo {max} caratteri, senza caratteri nulli.");
        return value;
    }
}
