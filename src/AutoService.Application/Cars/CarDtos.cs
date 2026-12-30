using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using AutoService.Domain.Entities;
using System.ComponentModel;

namespace AutoService.Application.Cars;

public record CreateCarRequest(
    [property: Required, StringLength(50)] string Make,
    [property: Required, StringLength(50)] string Model,
    [property: Range(1900, 2100)] int Year,
    [property: Required,
               RegularExpression("^[A-HJ-NPR-Z0-9]{17}$", ErrorMessage = "Неккоректный формат VIN")] string Vin,
    [property: Required, StringLength(6, MinimumLength = 6, ErrorMessage = "Госномер должен содержать 6 символов")]
                [RegularExpression("^[A-Z][0-9]{3}[A-Z]{2}$", ErrorMessage = "Некорректный формат госномера")]
                string LicensePlate,
    [property: Range(0,1_000_000)] int Mileage
    );

public record UpdateCarRequest(
    [property: Required, StringLength(9, MinimumLength = 9)] string LicensePlate);

public record UpdateMileageRequest(
    [property: Range(0, 1_000_000)] int Mileage);
public record CarResponse(int Id, int ClientId, string Make, string Model, int Year, string Vin, string LicensePlate, int Mileage)
{
    public static CarResponse From(Car c) =>
        new(c.Id, c.ClientId, c.Make, c.Model, c.Year, c.Vin, c.LicensePlate, c.Mileage);
}