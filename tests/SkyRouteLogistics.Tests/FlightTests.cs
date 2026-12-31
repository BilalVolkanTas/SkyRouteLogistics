using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyRouteLogistics.Controllers;
using SkyRouteLogistics.Models;
using Xunit;

namespace SkyRouteLogistics.Tests;

public class FlightTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static Flight NewFlight(string number) => new()
    {
        FlightNumber = number,
        Departure = "İstanbul",
        Destination = "Londra",
        CargoContainers = []
    };

    private static CargoContainer NewContainer(string code, double weight) => new()
    {
        ContainerCode = code,
        Weight = weight,
        ContentDescription = "Tekstil"
    };

    [Fact]
    public async Task GetFlights_ReturnsFlightsInOrderWithCargoTotals()
    {
        await using var context = CreateContext();
        var loaded = NewFlight("TK1920");
        loaded.CargoContainers.AddRange([NewContainer("CNT-1", 100), NewContainer("CNT-2", 250)]);
        context.Flights.AddRange(loaded, NewFlight("PC101"));
        await context.SaveChangesAsync();

        var result = await new FlightsApiController(context).GetFlights();

        Assert.Equal(["PC101", "TK1920"], result.Value.Select(f => f.FlightNumber));
        Assert.Equal(2, result.Value[1].ContainerCount);
        Assert.Equal(350, result.Value[1].TotalWeight);
    }

    [Fact]
    public async Task GetFlight_ReturnsNotFound_WhenIdDoesNotExist()
    {
        await using var context = CreateContext();

        var result = await new FlightsApiController(context).GetFlight(42);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateContainer_IsRejected_WhenFlightDoesNotExist()
    {
        await using var context = CreateContext();
        var controller = new CargoContainersController(context);
        var container = NewContainer("CNT-1", 100);
        container.FlightId = 42;

        var result = await controller.Create(container);

        Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
        Assert.Empty(context.CargoContainers);
    }

    [Theory]
    [InlineData("TK1920", true)]
    [InlineData("TK-1920", true)]
    [InlineData("1920", false)]
    [InlineData("uçuş", false)]
    public void FlightNumber_IsValidated(string number, bool expected)
    {
        var flight = NewFlight(number);

        var valid = Validator.TryValidateObject(flight, new ValidationContext(flight), null, validateAllProperties: true);

        Assert.Equal(expected, valid);
    }
}
