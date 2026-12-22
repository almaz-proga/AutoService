using System;
using System.Collections.Generic;
using System.Text;
using AutoService.Domain.Common;

namespace AutoService.Domain.Entities;

public class Car
{
    private Car() { }

    public Car(int clientId, string make, string model, int year, string vin, string licensePlate, int mileage)
    {
        if (clientId <= 0)
            throw new DomainException("Автомобиль должен принадлежать клиенту.");
        if (year < 1900 || year > DateTime.UtcNow.Year + 1)
            throw new DomainException("Неккоректный год выпуска.");
        if (mileage < 0)
            throw new DomainException("Пробег не может быть отрицательным.");

        vin = Guard.NotEmpty(vin, "VIN").ToUpperInvariant();
        if (vin.Length != 17)
            throw new DomainException("VIN должен состоять из 17 символов.");

        ClientId = clientId;
        Make = Guard.NotEmpty(make, "Марка");
        Model = Guard.NotEmpty(model, "Модель");
        Year = year;
        Vin = vin;
        LicensePlate = Guard.NotEmpty(licensePlate, "Госномер").ToUpperInvariant();
        Mileage = mileage;
        
    }
    
    public int Id { get; private set; }
    public int ClientId { get; private set; }
    public Client Client { get; private set; } = null!;
    public string Make { get; private set; } = null!;
    public string Model { get; private set; } = null!;
    public int Year { get; private set;  }
    public string Vin { get; private set; } = null!;
    public string LicensePlate { get; private set; } = null!;
    public int Mileage { get; private set; }

    public void UpdateMileage(int newMileage)
    {
        if (newMileage < Mileage)
            throw new DomainException("Пробег не может уменьшаться.");
        Mileage = newMileage;
    }

    public void UpdateDetails(string licensePlate)
    {
        LicensePlate = Guard.NotEmpty(licensePlate, "Госномер").ToUpperInvariant();
    }
}
