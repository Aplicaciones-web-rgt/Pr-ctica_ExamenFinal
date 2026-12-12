namespace DefaultNamespace;

public static class AircraftResourceFromEntityAssembler
{
    public static AircraftResource ToResourceFromEntity(Aircraft entity)
    {
        return new AircraftResource(
            entity.Id,
            entity.TailNumber,
            entity.Model,
            entity.MaintenancePeriod.StartDate.ToString("yyyy-MM-dd"),
            entity.MaintenancePeriod.EndDate.ToString("yyyy-MM-dd"),
            entity.OperationalStatus.ToString(),
            entity.ActiveFlightId);
    }
}