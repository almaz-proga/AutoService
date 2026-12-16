using System;
using System.Collections.Generic;
using System.Text;
using AutoService.Domain.Common;

namespace AutoService.Domain.Entities;

public class Client
{
    private readonly List<Car> _cars = new();
    private Client() { }

    public Client(string fullname, string phone, string? email = null)
    {
        FullName = Guard.NotEmpty(fullname, "ФИО");
        Phone = Guard.NotEmpty(phone, "Телефон");
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string FullName { get; private set; } = null!;
    public string Phone { get; private set; } = null!;
    public string? Email { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public IReadOnlyCollection<Car> Cars => _cars;

    public void UpdateContacts(string fullName, string phone, string? email)
    {
        FullName = Guard.NotEmpty(fullName, "ФИО");
        Phone = Guard.NotEmpty(phone, "Телефон");
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
    }
}
