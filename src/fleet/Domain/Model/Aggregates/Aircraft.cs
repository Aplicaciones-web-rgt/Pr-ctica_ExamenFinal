using System.ComponentModel.DataAnnotations.Schema;
using fleet.Domain.Model.ValueObjects;

namespace DefaultNamespace;

public partial class Aircraft : IEntityWithCreatedUpdatedDate
{
    public int Id { get; private set; }
    public string TailNumber { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public Period MaintenancePeriod { get; private set; } = new();
    public int? ActiveFlightId { get; private set; }

    [NotMapped]
    public OperationalStatus OperationalStatus =>
        MaintenancePeriod.Contains(DateOnly.FromDateTime(DateTime.UtcNow))
            ? OperationalStatus.Available
            : OperationalStatus.MaintenanceRequired;

    public DateTimeOffset? CreatedDate { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }

    protected Aircraft() { }

    public Aircraft(string tailNumber, string model, Period maintenancePeriod)
    {
        if (string.IsNullOrWhiteSpace(tailNumber))
            throw new ArgumentException("TailNumber cannot be empty.");
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model cannot be empty.");

        TailNumber = tailNumber;
        Model = model;
        MaintenancePeriod = maintenancePeriod;
    }

    public bool IsReadyForFlight() => ActiveFlightId is null;

    public void AssignActiveFlight(int flightId)
    {
        if (!IsReadyForFlight())
            throw new InvalidOperationException("Aircraft is already assigned to an active flight.");

        ActiveFlightId = flightId;
    }
}