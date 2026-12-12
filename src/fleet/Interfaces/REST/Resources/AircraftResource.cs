namespace DefaultNamespace;

public record AircraftResource(
    int Id,
    string TailNumber,
    string Model,
    string MaintenanceStartDate,
    string MaintenanceEndDate,
    string OperationalStatus,
    int? ActiveFlightId);