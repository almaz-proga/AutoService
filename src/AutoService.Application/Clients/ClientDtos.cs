using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using AutoService.Domain.Entities;

namespace AutoService.Application.Clients;

public record CreateClientRequest(
    [property: Required, StringLength(200)] string FullName,
    [property: Required, StringLength(20)] string Phone,
    [property: EmailAddress, StringLength(200)] string? Email);

public record UpdateClientRequest(
    [property: Required, StringLength(200)] string FullName,
    [property: Required, StringLength(20)] string Phone,
    [property: EmailAddress, StringLength(200)] string? Email);

public record ClientResponse(int Id, string FullName, string Phone, string? Email, DateTime CreatedAt)
{
    public static ClientResponse From(Client c) =>
        new(c.Id, c.FullName, c.Phone, c.Email, c.CreatedAt);
}