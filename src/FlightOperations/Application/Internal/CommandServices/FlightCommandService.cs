namespace DefaultNamespace;

public class FlightCommandService(
    IFlightRepository flightRepository,
    ExternalFleetService externalFleetService,
    IUnitOfWork unitOfWork,
    IMediator domainEventPublisher) : IFlightCommandService
{
    /// <summary>
    /// Creates a new flight, validates aircraft availability via ACL, persists it atomically, and publishes FlightDispatchedEvent.
    /// </summary>
    /// <param name="command">The command containing flight creation details.</param>
    /// <returns>The newly created <see cref="Flight"/> entity.</returns>
    public async Task<Flight?> Handle(CreateFlightCommand command)
    {
        // Idempotencia: si ya existe un vuelo con ese número de vuelo, lo retornamos sin duplicar
        var existingFlight = await flightRepository.FindByFlightNumberAsync(command.FlightNumber);
        if (existingFlight is not null)
            return existingFlight;

        // Regla 3: validar disponibilidad del avión mediante ACL
        await externalFleetService.ValidateAircraftForFlightAsync(command.AircraftId);

        var flight = new Flight(command);

        await flightRepository.AddAsync(flight);
        await unitOfWork.CompleteAsync();

        // Regla 4: emitir evento de dominio tras persistir y obtener el Id autogenerado
        await domainEventPublisher.PublishAsync(
            new FlightDispatchedEvent(flight.AircraftId, flight.Id, flight.DepartureTime));

        return flight;
    }
}