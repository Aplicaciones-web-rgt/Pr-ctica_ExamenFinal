namespace DefaultNamespace;

public record FlightResource(
    int Id,
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    string FlightStatus,
    string DepartureTime);