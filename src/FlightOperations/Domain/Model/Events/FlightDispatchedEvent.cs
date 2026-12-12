namespace DefaultNamespace;

public record FlightDispatchedEvent(int AircraftId, int FlightId, DateTime DepartureTime) : IEvent;