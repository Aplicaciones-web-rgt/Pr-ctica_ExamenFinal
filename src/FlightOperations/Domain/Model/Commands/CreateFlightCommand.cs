namespace DefaultNamespace;

public record CreateFlightCommand(
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    FlightStatus FlightStatus,
    DateTime DepartureTime);