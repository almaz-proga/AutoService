using System;
using System.Collections.Generic;
using System.Text;

using AutoService.Domain.Common;
using AutoService.Domain.Entities;

namespace AutoService.Tests.Domain;

public class CarTests
{
    private static Car CreateCar(int mileage = 100_000)
    {
        return new Car(
            clientId: 1,
            make: "Volkswagen",
            model: "Passat",
            year: 2002,
            vin: "WVWZZZ3CZLE123456",
            licensePlate: "A123BC",
            mileage: mileage);
    }

    [Fact]
    public void UpdateMileage_WhenMileageIncreases_UpdateMileage()
    {
        // Arrange
        var car = CreateCar();

        // Act
        car.UpdateMileage(105_000);

        // Assert
        Assert.Equal(105_000, car.Mileage);
    }

    [Fact]
    public void UpdateMileage_WhenMileageDoesNotChange_KeepsCurrentMileage()
    {
        // Arrange
        var car = CreateCar();

        // Act
        car.UpdateMileage(100_000);

        // Assert
        Assert.Equal(100_000, car.Mileage);
    }

    [Fact]
    public void UpdateMileage_WhenMileageDecreases_ThrowsDomainException()
    {
        // Arrange
        var car = CreateCar();

        // Act
        var exception = Assert.Throws<DomainException>(
            () => car.UpdateMileage(99_000));

        //Assert
        Assert.Equal("Пробег не может уменьшаться.", exception.Message);
    }

    [Fact]
    public void Constructor_WhenMileageIsNegative_ThrowsDomainException()
    {
        // Arrange & Act
        var exception = Assert.Throws<DomainException>(
            () => CreateCar(-1));

        //Assert
        Assert.Equal("Пробег не может быть отрицательным.", exception.Message);
    }
}
