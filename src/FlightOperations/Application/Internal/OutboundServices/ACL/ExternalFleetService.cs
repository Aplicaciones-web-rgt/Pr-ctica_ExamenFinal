using AmericanAirlines.FleetManagement.u202310000.Fleet.Interfaces.ACL;

namespace AmericanAirlines.FleetManagement.u202310000.FlightOperations.Application.Internal.OutboundServices.ACL;

/// <summary>
/// Outbound ACL service allowing FlightOperations to validate aircraft availability against Fleet.
/// </summary>
/// <remarks>Rodrigo Fernando Gómez De La Torre Huertas</remarks>
public class ExternalFleetService(IFleetContextFacade fleetContextFacade)
{
    /// <summary>
    /// Validates that the target aircraft exists and is operationally ready for dispatch.
    /// </summary>
    /// <param name="aircraftId">The identifier of the aircraft to validate.</param>
    /// <exception cref="KeyNotFoundException">Thrown when the aircraft does not exist.</exception>
    /// <exception cref="ArgumentException">Thrown when the aircraft requires maintenance or is already in flight.</exception>
    public async Task ValidateAircraftForFlightAsync(int aircraftId)
    {
        if (!await fleetContextFacade.ExistsAircraftByIdAsync(aircraftId))
            throw new KeyNotFoundException($"Aircraft with ID {aircraftId} was not found.");

        if (!await fleetContextFacade.IsAircraftAvailableForDispatchAsync(aircraftId))
            throw new ArgumentException("Aircraft requires maintenance");
    }
}