namespace DefaultNamespace;

public class FlightDispatchedEventHandler(
    IAircraftRepository aircraftRepository,
    IUnitOfWork unitOfWork) : IEventHandler<FlightDispatchedEvent>
{
    /// <summary>
    /// Updates the aircraft's ActiveFlightId in an idempotent manner when a flight is dispatched.
    /// </summary>
    /// <param name="notification">The event containing AircraftId, FlightId, and DepartureTime.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task Handle(FlightDispatchedEvent notification, CancellationToken cancellationToken)
    {
        var aircraft = await aircraftRepository.FindByIdAsync(notification.AircraftId);
        if (aircraft is null) return;

        // Idempotencia (Regla 5): si el avión ya tiene asignado este vuelo, no hace nada
        if (aircraft.ActiveFlightId == notification.FlightId) return;

        aircraft.AssignActiveFlight(notification.FlightId);
        aircraftRepository.Update(aircraft);
        await unitOfWork.CompleteAsync();
    }
}