namespace SkyRouteLogistics.Dtos;

public record FlightDto(int Id, string FlightNumber, string Departure, string Destination, int ContainerCount, double TotalWeight);

public record ContainerDto(int Id, string ContainerCode, double Weight, string ContentDescription);

public record FlightDetailDto(int Id, string FlightNumber, string Departure, string Destination, IReadOnlyList<ContainerDto> Containers);
