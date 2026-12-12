namespace DefaultNamespace;

public record CreateFlightResource(
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    string FlightStatus,
    string DepartureTime);