using System;
using System.Collections.Generic;
using System.Text;

using AutoService.Domain.Common;
using AutoService.Domain.Entities;

namespace AutoService.Tests.Domain;

public class ClientTests
{
    private static Client CreateClient(string name = "Bill")
    {
        return new Client(
            fullname: name,
            phone: "+799123456",
            email: "billington@gmail.ru");
    }

    [Fact]
    public void UpdateContacts_WhenContactsIsValid_UpdatesContacts()
    {
        // Arrange
        var client = CreateClient();

        //Act
        client.UpdateContacts(
            fullName: "Milly",
            phone: "+799912345",
            email: "millysam@gmail.ru");

        //Assert
        Assert.Equal("Milly", client.FullName);
        Assert.Equal("+799912345", client.Phone);
        Assert.Equal("millysam@gmail.ru", client.Email);
    }

    [Fact]
    public void UpdateContacts_WhenFullNameIsEmpty_ThrowsDomainException()
    {
        // Arrange
        var client = CreateClient();

        //Act
        var exception = Assert.Throws<DomainException>(
            () => client.UpdateContacts(
            fullName: "",
            phone: "+799912345",
            email: "millysam@gmail.ru"
            ));

        //Assert
        Assert.Equal("Поле «ФИО» обязательно для заполнения.", exception.Message);
    }
}
