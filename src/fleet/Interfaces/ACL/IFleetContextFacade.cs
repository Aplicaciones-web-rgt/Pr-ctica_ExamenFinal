namespace DefaultNamespace;

public interface IFleetContextFacade
{
    Task<bool> ExistsAircraftByIdAsync(int aircraftId);

    Task<bool> IsAircraftAvailableForDispatchAsync(int aircraftId);
}