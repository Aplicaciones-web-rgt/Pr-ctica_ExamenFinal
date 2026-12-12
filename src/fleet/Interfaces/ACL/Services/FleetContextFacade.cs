namespace DefaultNamespace;

public class FleetContextFacade(IAircraftRepository aircraftRepository) : IFleetContextFacade
{
    /// <inheritdoc />
    public async Task<bool> ExistsAircraftByIdAsync(int aircraftId)
    {
        var aircraft = await aircraftRepository.FindByIdAsync(aircraftId);
        return aircraft is not null;
    }

    /// <inheritdoc />
    public async Task<bool> IsAircraftAvailableForDispatchAsync(int aircraftId)
    {
        var aircraft = await aircraftRepository.FindByIdAsync(aircraftId);
        if (aircraft is null) return false;

        // Regla 1 (Available) + Regla 2 (IsReadyForFlight)
        return aircraft.OperationalStatus == EOperationalStatus.Available && aircraft.IsReadyForFlight();
    }
}